using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Windows.Forms;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DTO;

namespace PathoSoft
{
    public class FormMainScanner
    {
        private const string FunctionTypeCategory = "Category";
        private const string FunctionTypePage = "Page";
        private const string FunctionTypeGroup = "Group";
        private const string FunctionTypeMenuItem = "MenuItem";

        private static readonly OpCode[] SingleByteOpCodes = new OpCode[0x100];
        private static readonly OpCode[] MultiByteOpCodes = new OpCode[0x100];

        private Type _mainFormType;

        static FormMainScanner()
        {
            foreach (FieldInfo fi in typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                if (fi.FieldType != typeof(OpCode))
                {
                    continue;
                }

                OpCode op = (OpCode)fi.GetValue(null);
                ushort value = (ushort)op.Value;
                if (value < 0x100)
                {
                    SingleByteOpCodes[value] = op;
                }
                else if ((value & 0xFF00) == 0xFE00)
                {
                    MultiByteOpCodes[value & 0xFF] = op;
                }
            }
        }

        public List<SoftwareFunctionDto> ScanFromMainForm(Form mainForm)
        {
            if (mainForm == null)
            {
                return new List<SoftwareFunctionDto>();
            }

            _mainFormType = mainForm.GetType();
            RibbonControl ribbon = ResolveRibbonFromForm(mainForm);
            return ScanFromRibbon(ribbon);
        }

        public List<SoftwareFunctionDto> ScanFromRibbon(RibbonControl ribbon)
        {
            if (ribbon == null)
            {
                return new List<SoftwareFunctionDto>();
            }

            List<SoftwareFunctionDto> result = new List<SoftwareFunctionDto>();
            HashSet<string> uniqueKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            ScanRibbonCategories(ribbon.PageCategories, result, uniqueKeys);
            ScanRibbonPages(ribbon.Pages, string.Empty, result, uniqueKeys);

            return result;
        }

        public void ScanRibbonCategories(RibbonPageCategoryCollection categories,
            List<SoftwareFunctionDto> result,
            HashSet<string> uniqueKeys)
        {
            if (categories == null)
            {
                return;
            }

            int sortOrder = 0;
            foreach (RibbonPageCategory category in categories)
            {
                string categoryName = category.Text ?? category.Name;
                string categoryCode = category.Name ?? categoryName;
                string categoryKey = BuildNodeKey(FunctionTypeCategory, categoryCode, string.Empty);
                if (TryAddFunction(result, uniqueKeys, new SoftwareFunctionDto
                {
                    FunctionName = categoryName,
                    FunctionType = FunctionTypeCategory,
                    CategoryName = categoryName,
                    ControlName = categoryCode,
                    DevExpressControlType = category.GetType().Name,
                    SortOrder = sortOrder++,
                    NodeKey = categoryKey,
                    ParentNodeKey = string.Empty,
                    FunctionCode = NormalizeCodePart(categoryCode)
                }))
                {
                    ScanRibbonPages(category.Pages, categoryKey, result, uniqueKeys);
                }
            }
        }

        public void ScanRibbonPages(RibbonPageCollection pages,
            string parentKey,
            List<SoftwareFunctionDto> result,
            HashSet<string> uniqueKeys)
        {
            if (pages == null)
            {
                return;
            }

            int sortOrder = 0;
            foreach (RibbonPage page in pages)
            {
                if (!string.IsNullOrEmpty(parentKey) && page.Category == null)
                {
                    continue;
                }

                if (string.IsNullOrEmpty(parentKey) && page.Category != null)
                {
                    continue;
                }

                string pageName = page.Text ?? page.Name;
                string pageCode = page.Name ?? pageName;
                string pageKey = BuildNodeKey(FunctionTypePage, pageCode, parentKey);
                if (TryAddFunction(result, uniqueKeys, new SoftwareFunctionDto
                {
                    FunctionName = pageName,
                    FunctionType = FunctionTypePage,
                    PageName = pageName,
                    ControlName = pageCode,
                    DevExpressControlType = page.GetType().Name,
                    SortOrder = sortOrder++,
                    NodeKey = pageKey,
                    ParentNodeKey = parentKey,
                    FunctionCode = NormalizeCodePart(pageCode)
                }))
                {
                    ScanRibbonGroups(page.Groups, pageKey, result, uniqueKeys);
                }
            }
        }

        public void ScanRibbonGroups(RibbonPageGroupCollection groups,
            string parentKey,
            List<SoftwareFunctionDto> result,
            HashSet<string> uniqueKeys)
        {
            if (groups == null)
            {
                return;
            }

            int sortOrder = 0;
            foreach (RibbonPageGroup group in groups)
            {
                string groupName = group.Text ?? group.Name;
                string groupCode = group.Name ?? groupName;
                string groupKey = BuildNodeKey(FunctionTypeGroup, groupCode, parentKey);
                if (TryAddFunction(result, uniqueKeys, new SoftwareFunctionDto
                {
                    FunctionName = groupName,
                    FunctionType = FunctionTypeGroup,
                    GroupName = groupName,
                    ControlName = groupCode,
                    DevExpressControlType = group.GetType().Name,
                    SortOrder = sortOrder++,
                    NodeKey = groupKey,
                    ParentNodeKey = parentKey,
                    FunctionCode = NormalizeCodePart(groupCode)
                }))
                {
                    ScanBarButtonItems(group.ItemLinks, groupKey, result, uniqueKeys);
                }
            }
        }

        public void ScanBarButtonItems(BarItemLinkCollection itemLinks,
            string parentKey,
            List<SoftwareFunctionDto> result,
            HashSet<string> uniqueKeys)
        {
            if (itemLinks == null)
            {
                return;
            }

            int sortOrder = 0;
            foreach (BarItemLink link in itemLinks)
            {
                ScanBarItemRecursive(link.Item, parentKey, result, uniqueKeys, ref sortOrder);
            }
        }

        private void ScanBarItemRecursive(BarItem item,
            string parentKey,
            List<SoftwareFunctionDto> result,
            HashSet<string> uniqueKeys,
            ref int sortOrder)
        {
            if (item == null)
            {
                return;
            }

            BarButtonItem buttonItem = item as BarButtonItem;
            if (buttonItem != null)
            {
                string itemName = item.Caption ?? item.Name;
                string itemCode = item.Name ?? itemName;
                string itemKey = BuildNodeKey(FunctionTypeMenuItem, itemCode, parentKey);
                SoftwareFunctionDto dto = new SoftwareFunctionDto
                {
                    FunctionName = itemName,
                    FunctionType = FunctionTypeMenuItem,
                    ControlName = itemCode,
                    DevExpressControlType = item.GetType().Name,
                    FormName = ResolveTargetFormName(item),
                    AssemblyName = ResolveAssemblyName(item),
                    SortOrder = sortOrder++,
                    NodeKey = itemKey,
                    ParentNodeKey = parentKey,
                    FunctionCode = NormalizeCodePart(itemCode),
                    IsActive = true
                };

                TryAddFunction(result, uniqueKeys, dto);
            }

            BarSubItem subItem = item as BarSubItem;
            if (subItem != null)
            {
                foreach (BarItemLink child in subItem.ItemLinks)
                {
                    ScanBarItemRecursive(child.Item, parentKey, result, uniqueKeys, ref sortOrder);
                }
            }
        }

        public string ResolveTargetFormName(BarItem item)
        {
            if (item == null)
            {
                return string.Empty;
            }

            if (item.Tag is Type type)
            {
                return type.Name;
            }

            if (item.Tag is string tagValue && !string.IsNullOrWhiteSpace(tagValue))
            {
                return tagValue.Trim();
            }

            // Fallback: tìm method theo convention `btnName_ItemClick` và ??c form type ???c new trong method.
            string inferred = ResolveFormNameByItemClickHandler(item.Name);
            return inferred ?? string.Empty;
        }

        public string ResolveAssemblyName(BarItem item)
        {
            if (item == null || item.Tag == null)
            {
                return string.Empty;
            }

            if (item.Tag is Type type)
            {
                return type.Assembly.GetName().Name;
            }

            if (item.Tag is string)
            {
                return "PhanQuyen";
            }

            return string.Empty;
        }

        private string ResolveFormNameByItemClickHandler(string controlName)
        {
            if (_mainFormType == null || string.IsNullOrWhiteSpace(controlName))
            {
                return null;
            }

            MethodInfo handler = FindItemClickHandler(controlName);
            if (handler == null)
            {
                return null;
            }

            Type formType = ResolveInstantiatedFormType(handler);
            return formType != null ? formType.Name : null;
        }

        private MethodInfo FindItemClickHandler(string controlName)
        {
            BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

            HashSet<string> candidates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                controlName + "_ItemClick",
                controlName.Replace("_HC_", "_") + "_ItemClick",
                controlName.Replace("HC_", string.Empty) + "_ItemClick",
                controlName.Replace("_", string.Empty) + "_ItemClick",
                controlName.Replace("_HC_", string.Empty).Replace("_", string.Empty) + "_ItemClick"
            };

            foreach (string candidate in candidates)
            {
                MethodInfo method = _mainFormType.GetMethod(candidate, flags);
                if (method != null)
                {
                    return method;
                }
            }

            string controlKey = NormalizeHandlerKey(controlName);
            MethodInfo[] methods = _mainFormType.GetMethods(flags)
                .Where(x => x.Name.EndsWith("_ItemClick", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            foreach (MethodInfo method in methods)
            {
                string methodKey = NormalizeHandlerKey(method.Name.Substring(0, method.Name.Length - "_ItemClick".Length));
                if (string.Equals(methodKey, controlKey, StringComparison.OrdinalIgnoreCase))
                {
                    return method;
                }
            }

            return null;
        }

        private string NormalizeHandlerKey(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return value
                .Replace("_", string.Empty)
                .Replace("HC", string.Empty)
                .Replace("hc", string.Empty)
                .Trim()
                .ToLowerInvariant();
        }

        private Type ResolveInstantiatedFormType(MethodInfo method)
        {
            MethodBody body = method.GetMethodBody();
            if (body == null)
            {
                return null;
            }

            Type localFormType = body.LocalVariables
                .Select(x => x.LocalType)
                .FirstOrDefault(t => t != null && typeof(Form).IsAssignableFrom(t));
            if (localFormType != null)
            {
                return localFormType;
            }

            byte[] il = body.GetILAsByteArray();
            if (il == null || il.Length == 0)
            {
                return null;
            }

            int i = 0;
            while (i < il.Length)
            {
                OpCode op;
                byte code = il[i++];
                if (code != 0xFE)
                {
                    op = SingleByteOpCodes[code];
                }
                else
                {
                    if (i >= il.Length)
                    {
                        break;
                    }

                    op = MultiByteOpCodes[il[i++]];
                }

                if (op.Equals(OpCodes.Newobj))
                {
                    if (i + 4 > il.Length)
                    {
                        break;
                    }

                    int token = BitConverter.ToInt32(il, i);
                    i += 4;

                    MemberInfo member;
                    try
                    {
                        member = method.Module.ResolveMember(token);
                    }
                    catch
                    {
                        member = null;
                    }

                    if (member == null)
                    {
                        try
                        {
                            MethodBase resolvedMethod = method.Module.ResolveMethod(token);
                            member = resolvedMethod as MemberInfo;
                        }
                        catch
                        {
                        }
                    }

                    if (member == null)
                    {
                        try
                        {
                            Type resolvedType = method.Module.ResolveType(token);
                            member = resolvedType;
                        }
                        catch
                        {
                        }
                    }

                    ConstructorInfo ctor = member as ConstructorInfo;
                    Type createdType = ctor != null ? ctor.DeclaringType : null;
                    if (createdType == null)
                    {
                        MethodBase methodBase = member as MethodBase;
                        if (methodBase != null)
                        {
                            createdType = methodBase.DeclaringType;
                        }
                    }

                    if (createdType == null)
                    {
                        createdType = member as Type;
                    }

                    if (createdType != null && typeof(Form).IsAssignableFrom(createdType))
                    {
                        return createdType;
                    }

                    continue;
                }

                i += GetOperandSize(op.OperandType, il, i);
            }

            return null;
        }

        private int GetOperandSize(OperandType operandType, byte[] il, int index)
        {
            switch (operandType)
            {
                case OperandType.InlineNone:
                    return 0;
                case OperandType.ShortInlineBrTarget:
                case OperandType.ShortInlineI:
                case OperandType.ShortInlineVar:
                    return 1;
                case OperandType.InlineVar:
                    return 2;
                case OperandType.InlineI:
                case OperandType.InlineBrTarget:
                case OperandType.InlineField:
                case OperandType.InlineMethod:
                case OperandType.InlineSig:
                case OperandType.InlineString:
                case OperandType.InlineTok:
                case OperandType.InlineType:
                case OperandType.ShortInlineR:
                    return 4;
                case OperandType.InlineI8:
                case OperandType.InlineR:
                    return 8;
                case OperandType.InlineSwitch:
                    if (index + 4 > il.Length)
                    {
                        return 0;
                    }

                    int count = BitConverter.ToInt32(il, index);
                    return 4 + (count * 4);
                default:
                    return 0;
            }
        }

        public string BuildFunctionCode(string functionType, string name, string parentKey)
        {
            string normalizedName = NormalizeCodePart(name);
            string normalizedParent = NormalizeCodePart(parentKey);
            return string.Join(".", new[] { functionType, normalizedParent, normalizedName }
                .Where(x => !string.IsNullOrWhiteSpace(x)));
        }

        private RibbonControl ResolveRibbonFromForm(Form form)
        {
            RibbonControl ribbon = form.Controls.OfType<RibbonControl>().FirstOrDefault();
            if (ribbon != null)
            {
                return ribbon;
            }

            return form.Controls
                .OfType<Control>()
                .SelectMany(c => c.Controls.OfType<RibbonControl>())
                .FirstOrDefault();
        }

        private bool TryAddFunction(List<SoftwareFunctionDto> result, HashSet<string> uniqueKeys, SoftwareFunctionDto dto)
        {
            if (dto == null)
            {
                return false;
            }

            string key = dto.NodeKey ?? dto.FunctionCode ?? dto.FunctionName;
            if (string.IsNullOrWhiteSpace(key) || !uniqueKeys.Add(key))
            {
                return false;
            }

            result.Add(dto);
            return true;
        }

        private string BuildNodeKey(string functionType, string name, string parentKey)
        {
            return string.Format("{0}:{1}:{2}", functionType, NormalizeCodePart(parentKey), NormalizeCodePart(name));
        }

        private string NormalizeCodePart(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return value.Trim().Replace(" ", "").Replace("|", "");
        }
    }
}
