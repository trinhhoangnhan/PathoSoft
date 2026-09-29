using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DTO;

namespace PathoSoft
{
    public class FormActionScanner
    {
        private readonly HashSet<string> _uniqueKeys =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public List<FunctionActionDto> ScanActions(Form formInstance)
        {
            if (formInstance == null)
            {
                return new List<FunctionActionDto>();
            }

            _uniqueKeys.Clear();
            List<FunctionActionDto> result = new List<FunctionActionDto>();
            ScanControlsRecursive(formInstance, formInstance.GetType(), result);
            return OrderActions(result);
        }

        public List<FunctionActionDto> ScanActions(Type formType)
        {
            if (formType == null)
            {
                return new List<FunctionActionDto>();
            }

            _uniqueKeys.Clear();
            List<FunctionActionDto> result = new List<FunctionActionDto>();
            ScanSimpleButtonFields(formType, result);
            return OrderActions(result);
        }

        public void ScanControlsRecursive(Control parent, Type formType, List<FunctionActionDto> result)
        {
            if (parent == null || formType == null || result == null)
            {
                return;
            }

            foreach (Control control in parent.Controls)
            {
                SimpleButton simpleButton = control as SimpleButton;
                if (simpleButton != null)
                {
                    AddAction(result, formType, simpleButton.Name, "Click", simpleButton.Text);
                }

                if (control.HasChildren)
                {
                    ScanControlsRecursive(control, formType, result);
                }
            }
        }

        private void ScanSimpleButtonFields(Type formType, List<FunctionActionDto> result)
        {
            for (Type currentType = formType;
                 currentType != null && currentType != typeof(object);
                 currentType = currentType.BaseType)
            {
                FieldInfo[] fields = currentType.GetFields(
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic |
                    BindingFlags.DeclaredOnly);

                foreach (FieldInfo field in fields)
                {
                    if (!typeof(SimpleButton).IsAssignableFrom(field.FieldType))
                    {
                        continue;
                    }

                    AddAction(result, formType, field.Name, "Click", field.Name);
                }
            }
        }

        private List<FunctionActionDto> OrderActions(List<FunctionActionDto> actions)
        {
            return actions
                .OrderBy(x => x.ControlName)
                .ThenBy(x => x.EventName)
                .ToList();
        }

        private void AddAction(List<FunctionActionDto> result, Type formType,
            string controlName, string eventName, string caption)
        {
            if (string.IsNullOrWhiteSpace(controlName) || string.IsNullOrWhiteSpace(eventName))
            {
                return;
            }

            string actionCode = ResolveActionCode(formType, controlName, eventName);
            if (string.IsNullOrWhiteSpace(actionCode) || !_uniqueKeys.Add(actionCode))
            {
                return;
            }

            result.Add(new FunctionActionDto
            {
                ActionCode = actionCode,
                ActionName = ResolveActionName(caption, controlName, eventName),
                ControlName = controlName,
                EventName = eventName,
                HandlerMethodName = ResolveHandlerMethodName(formType, controlName, eventName),
                IsChecked = false,
                IsExistsInDB = false,
                IsActive = true
            });
        }

        public string ResolveActionCode(Type formType, string controlName, string eventName)
        {
            if (formType == null)
            {
                return string.Empty;
            }

            return string.Format("{0}.{1}.{2}", formType.FullName, controlName, eventName);
        }

        public string ResolveActionName(string caption, string controlName, string eventName)
        {
            if (!string.IsNullOrWhiteSpace(caption))
            {
                return caption;
            }

            if (string.IsNullOrWhiteSpace(controlName))
            {
                return eventName ?? string.Empty;
            }

            return string.Format("{0} - {1}", controlName, eventName);
        }

        public string ResolveHandlerMethodName(Type formType, string controlName, string eventName)
        {
            if (formType == null || string.IsNullOrWhiteSpace(controlName) || string.IsNullOrWhiteSpace(eventName))
            {
                return string.Empty;
            }

            string[] candidates =
            {
                string.Format("{0}_{1}", controlName, eventName),
                string.Format("{0}{1}", controlName, eventName)
            };

            foreach (string candidate in candidates)
            {
                MethodInfo method = formType.GetMethod(candidate,
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (method != null)
                {
                    return method.Name;
                }
            }

            return string.Empty;
        }
    }
}
