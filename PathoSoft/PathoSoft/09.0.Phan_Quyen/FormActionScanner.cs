// File: PathoSoft/09.0.Phan_Quyen/FormActionScanner.cs
// Version: v2026.10.18.11
// Updated: 2026-10-18
// Changes: Scan command fields and actual event bindings without executing form constructors; support toolbar and double-click commands.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DTO;

namespace PathoSoft
{
    public class FormActionScanner
    {
        public List<FunctionActionDto> ScanActions(Form formInstance)
        {
            if (formInstance == null) return new List<FunctionActionDto>();
            var actions = ScanActions(formInstance.GetType());
            foreach (var action in actions)
            {
                var controls = formInstance.Controls.Find(action.ControlName, true);
                if (controls.Length > 0 && !string.IsNullOrWhiteSpace(controls[0].Text))
                    action.ActionName = controls[0].Text;
            }
            return actions;
        }

        public List<FunctionActionDto> ScanActions(Type formType)
        {
            if (formType == null || !typeof(Form).IsAssignableFrom(formType)) return new List<FunctionActionDto>();
            var metadata = FormCommandMetadata.Read(formType);
            var result = new List<FunctionActionDto>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (Type current = formType; current != null && current != typeof(Form)
                && current.Assembly == formType.Assembly; current = current.BaseType)
            {
                foreach (var field in current.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                {
                    string eventName = null;
                    if (typeof(SimpleButton).IsAssignableFrom(field.FieldType) || typeof(Button).IsAssignableFrom(field.FieldType)
                        || typeof(ToolStripItem).IsAssignableFrom(field.FieldType)) eventName = "Click";
                    else if (typeof(BarButtonItem).IsAssignableFrom(field.FieldType)
                        || typeof(BarSubItem).IsAssignableFrom(field.FieldType)) eventName = "ItemClick";
                    else if (typeof(Control).IsAssignableFrom(field.FieldType))
                        eventName = new[] { "DoubleClick", "Click", "LinkClicked", "ButtonClick" }
                            .FirstOrDefault(e => metadata.Handlers.ContainsKey(field.Name + "." + e));
                    if (eventName == null || !seen.Add(field.Name)) continue;
                    string caption;
                    MethodInfo handler;
                    metadata.Captions.TryGetValue(field.Name, out caption);
                    metadata.Handlers.TryGetValue(field.Name + "." + eventName, out handler);
                    result.Add(new FunctionActionDto
                    {
                        ActionCode = ResolveActionCode(formType, field.Name, eventName),
                        ActionName = ResolveActionName(caption, field.Name, eventName),
                        ControlName = field.Name, EventName = eventName,
                        HandlerMethodName = handler == null ? ResolveHandlerMethodName(formType, field.Name, eventName) : handler.Name,
                        IsActive = true
                    });
                }
            }
            return result.OrderBy(a => a.ControlName).ThenBy(a => a.EventName).ToList();
        }

        public string ResolveActionCode(Type formType, string controlName, string eventName)
        {
            return formType == null ? string.Empty : formType.FullName + "." + controlName + "." + eventName;
        }

        public string ResolveActionName(string caption, string controlName, string eventName)
        {
            return string.IsNullOrWhiteSpace(caption) ? controlName + " - " + eventName : caption;
        }

        public string ResolveHandlerMethodName(Type formType, string controlName, string eventName)
        {
            return formType == null ? string.Empty : formType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(m => m.Name == controlName + "_" + eventName || m.Name == controlName + eventName)
                .Select(m => m.Name).FirstOrDefault() ?? string.Empty;
        }
    }
}
