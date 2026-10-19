// File: PathoSoft/09.0.Phan_Quyen/FormCommandMetadata.cs
// Version: v2026.10.18.11
// Updated: 2026-10-18
// Changes: Read field captions, event bindings and target form types from IL without creating business forms.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace PathoSoft
{
    internal sealed class FormCommandMetadata
    {
        internal readonly Dictionary<string, string> Captions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        internal readonly Dictionary<string, MethodInfo> Handlers = new Dictionary<string, MethodInfo>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<short, OpCode> Codes = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(OpCode)).Select(f => (OpCode)f.GetValue(null)).ToDictionary(op => op.Value);

        private static readonly Dictionary<Type, FormCommandMetadata> Cache = new Dictionary<Type, FormCommandMetadata>();
        internal static FormCommandMetadata Read(Type type)
        {
            lock (Cache)
            {
                FormCommandMetadata cached;
                if (Cache.TryGetValue(type, out cached)) return cached;
                var result = ReadCore(type);
                Cache.Add(type, result);
                return result;
            }
        }

        private static FormCommandMetadata ReadCore(Type type)
        {
            var result = new FormCommandMetadata();
            for (Type current = type; current != null && current != typeof(Form)
                && current.Assembly == type.Assembly; current = current.BaseType)
            {
                var methods = new List<MethodBase>(current.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
                methods.AddRange(current.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
                    .Where(m => m.Name == "InitializeComponent" || m.Name.StartsWith("InitializeLayout", StringComparison.Ordinal)));
                foreach (var method in methods)
                {
                    var stack = new List<object>();
                    foreach (var instruction in ReadInstructions(method))
                    {
                        OpCode op = instruction.Code;
                        if (op == OpCodes.Ldfld || op == OpCodes.Ldsfld)
                        {
                            if (op == OpCodes.Ldfld) Pop(stack);
                            var field = instruction.Operand as FieldInfo;
                            stack.Add(field != null && field.DeclaringType != null
                                && field.DeclaringType.IsAssignableFrom(type) ? field : null);
                        }
                        else if (op == OpCodes.Ldstr) stack.Add(instruction.Operand);
                        else if (op == OpCodes.Ldftn || op == OpCodes.Ldvirtftn)
                        {
                            if (op == OpCodes.Ldvirtftn) Pop(stack);
                            stack.Add(instruction.Operand as MethodInfo);
                        }
                        else if (op == OpCodes.Dup) stack.Add(stack.Count == 0 ? null : stack[stack.Count - 1]);
                        else if (op == OpCodes.Call || op == OpCodes.Callvirt || op == OpCodes.Newobj)
                        {
                            var called = instruction.Operand as MethodBase;
                            if (called == null) { stack.Clear(); continue; }
                            object[] arguments = new object[called.GetParameters().Length];
                            for (int i = arguments.Length - 1; i >= 0; i--) arguments[i] = Pop(stack);
                            object receiver = op != OpCodes.Newobj && !called.IsStatic ? Pop(stack) : null;
                            if (op == OpCodes.Newobj)
                            {
                                stack.Add(typeof(Delegate).IsAssignableFrom(called.DeclaringType)
                                    ? arguments.OfType<MethodInfo>().LastOrDefault() : null);
                                continue;
                            }
                            var field = receiver as FieldInfo;
                            if (field != null && arguments.Length == 1)
                            {
                                string text = arguments[0] as string;
                                var handler = arguments[0] as MethodInfo;
                                if ((called.Name == "set_Text" || called.Name == "set_Caption") && text != null)
                                    result.Captions[field.Name] = text;
                                if (called.Name.StartsWith("add_", StringComparison.Ordinal) && handler != null)
                                    result.Handlers[field.Name + "." + called.Name.Substring(4)] = handler;
                            }
                            var info = called as MethodInfo;
                            if (info != null && info.ReturnType != typeof(void)) stack.Add(null);
                        }
                        else
                        {
                            for (int i = 0; i < StackCount(op.StackBehaviourPop, "Pop"); i++) Pop(stack);
                            for (int i = 0; i < StackCount(op.StackBehaviourPush, "Push"); i++) stack.Add(null);
                            if (op.FlowControl == FlowControl.Return || op.FlowControl == FlowControl.Throw) stack.Clear();
                        }
                    }
                }
            }
            return result;
        }

        private static object Pop(List<object> stack)
        {
            if (stack.Count == 0) return null;
            object value = stack[stack.Count - 1];
            stack.RemoveAt(stack.Count - 1);
            return value;
        }

        private static int StackCount(StackBehaviour behavior, string prefix)
        {
            string value = behavior.ToString();
            return value == prefix + "0" || !value.StartsWith(prefix, StringComparison.Ordinal) ? 0 : value.Split('_').Length;
        }

        internal static Type ResolveTargetForm(Type mainType, string controlName)
        {
            var metadata = Read(mainType);
            MethodInfo handler;
            if (!metadata.Handlers.TryGetValue(controlName + ".ItemClick", out handler))
                handler = mainType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                    .FirstOrDefault(m => string.Equals(m.Name, controlName + "_ItemClick", StringComparison.OrdinalIgnoreCase));
            if (handler == null) return null;
            var targets = new HashSet<Type>();
            foreach (var instruction in ReadInstructions(handler))
            {
                var called = instruction.Operand as MethodBase;
                if (called == null) continue;
                if (instruction.Code == OpCodes.Newobj && typeof(Form).IsAssignableFrom(called.DeclaringType))
                    targets.Add(called.DeclaringType);
                var generic = called as MethodInfo;
                if (generic != null && generic.IsGenericMethod)
                    foreach (var argument in generic.GetGenericArguments())
                        if (typeof(Form).IsAssignableFrom(argument)) targets.Add(argument);
            }
            // Ambiguous handlers are shown for manual mapping, rather than silently choosing the first form.
            return targets.Count == 1 ? targets.Single() : null;
        }

        private sealed class Instruction
        {
            internal OpCode Code;
            internal object Operand;
        }

        private static List<Instruction> ReadInstructions(MethodBase method)
        {
            var result = new List<Instruction>();
            var body = method.GetMethodBody();
            if (body == null) return result;
            byte[] bytes = body.GetILAsByteArray();
            int offset = 0;
            while (bytes != null && offset < bytes.Length)
            {
                short value = bytes[offset++];
                if (value == 0xFE)
                {
                    if (offset >= bytes.Length) throw new InvalidOperationException("IL thiếu mã lệnh: " + method.Name);
                    value = unchecked((short)(0xFE00 | bytes[offset++]));
                }
                OpCode code;
                if (!Codes.TryGetValue(value, out code)) throw new InvalidOperationException("Không đọc được IL: " + method.Name);
                int size;
                switch (code.OperandType)
                {
                    case OperandType.InlineNone: size = 0; break;
                    case OperandType.ShortInlineBrTarget:
                    case OperandType.ShortInlineI:
                    case OperandType.ShortInlineVar: size = 1; break;
                    case OperandType.InlineVar: size = 2; break;
                    case OperandType.InlineI8:
                    case OperandType.InlineR: size = 8; break;
                    case OperandType.InlineSwitch:
                        if (offset + 4 > bytes.Length) throw new InvalidOperationException("IL switch không hợp lệ.");
                        size = checked(4 + 4 * BitConverter.ToInt32(bytes, offset)); break;
                    default: size = 4; break;
                }
                if (size < 0 || offset + size > bytes.Length) throw new InvalidOperationException("IL không đầy đủ: " + method.Name);
                object operand = null;
                if (code.OperandType == OperandType.InlineString)
                    operand = method.Module.ResolveString(BitConverter.ToInt32(bytes, offset));
                else if (code.OperandType == OperandType.InlineField || code.OperandType == OperandType.InlineMethod
                    || code.OperandType == OperandType.InlineTok || code.OperandType == OperandType.InlineType)
                {
                    Type[] typeArguments = method.DeclaringType == null ? null : method.DeclaringType.GetGenericArguments();
                    Type[] methodArguments = method.IsGenericMethod ? method.GetGenericArguments() : null;
                    operand = method.Module.ResolveMember(BitConverter.ToInt32(bytes, offset), typeArguments, methodArguments);
                }
                result.Add(new Instruction { Code = code, Operand = operand });
                offset += size;
            }
            return result;
        }
    }
}
