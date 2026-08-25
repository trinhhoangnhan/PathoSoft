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
        private readonly HashSet<string> _uniqueKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public List<FunctionActionDto> ScanActions(Form formInstance)
        {
            if (formInstance == null)
            {
                return new List<FunctionActionDto>();
            }

            _uniqueKeys.Clear();
            List<FunctionActionDto> result = new List<FunctionActionDto>();

            ScanControlsRecursive(formInstance, formInstance.GetType(), result);
            ScanDevExpressBarItems(formInstance, formInstance.GetType(), result);
            ScanEventHandlers(formInstance.GetType(), result);

            return result
                .OrderBy(x => x.ControlName)
                .ThenBy(x => x.EventName)
                .ToList();
        }

        public List<FunctionActionDto> ScanActions(Type formType)
        {
            if (formType == null)
            {
                return new List<FunctionActionDto>();
            }

            _uniqueKeys.Clear();
            List<FunctionActionDto> result = new List<FunctionActionDto>();
            ScanEventHandlers(formType, result);

            return result
                .OrderBy(x => x.ControlName)
                .ThenBy(x => x.EventName)
                .ToList();
        }

        public void ScanControlsRecursive(Control parent, Type formType, List<FunctionActionDto> result)
        {
            if (parent == null)
            {
                return;
            }

            foreach (Control control in parent.Controls)
            {
                if (control is SimpleButton || control is Button)
                {
                    AddAction(result, formType, control.Name, "Click", control.Text);
                }
                else if (control is ButtonEdit)
                {
                    AddAction(result, formType, control.Name, "ButtonClick", control.Text);
                }
                else if (IsGridControl(control))
                {
                    AddAction(result, formType, control.Name, "DoubleClick", control.Text);
                }

                if (control.HasChildren)
                {
                    ScanControlsRecursive(control, formType, result);
                }
            }
        }

        public void ScanDevExpressBarItems(Form formInstance, Type formType, List<FunctionActionDto> result)
        {
            if (formType == null)
            {
                return;
            }

            FieldInfo[] fields = formType.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            foreach (FieldInfo field in fields)
            {
                if (!typeof(BarManager).IsAssignableFrom(field.FieldType))
                {
                    continue;
                }

                BarManager manager = field.GetValue(formInstance) as BarManager;
                if (manager == null)
                {
                    continue;
                }

                foreach (BarItem item in manager.Items)
                {
                    if (item is BarButtonItem)
                    {
                        AddAction(result, formType, item.Name, "ItemClick", item.Caption);
                    }
                }
            }
        }

        private void ScanEventHandlers(Type formType, List<FunctionActionDto> result)
        {
            MethodInfo[] methods = formType.GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            foreach (MethodInfo method in methods)
            {
                if (method.IsSpecialName)
                {
                    continue;
                }

                string name = method.Name;
                if (!(name.EndsWith("_Click", StringComparison.OrdinalIgnoreCase)
                      || name.EndsWith("_ItemClick", StringComparison.OrdinalIgnoreCase)
                      || name.EndsWith("_ButtonClick", StringComparison.OrdinalIgnoreCase)
                      || name.EndsWith("_EditValueChanged", StringComparison.OrdinalIgnoreCase)
                      || name.EndsWith("_DoubleClick", StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                int idx = name.LastIndexOf('_');
                if (idx <= 0 || idx >= name.Length - 1)
                {
                    continue;
                }

                string controlName = name.Substring(0, idx);
                string eventName = name.Substring(idx + 1);
                AddAction(result, formType, controlName, eventName, controlName);
            }
        }

        private void AddAction(List<FunctionActionDto> result, Type formType, string controlName, string eventName, string caption)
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

            string handlerName = ResolveHandlerMethodName(formType, controlName, eventName);
            FunctionActionDto dto = new FunctionActionDto
            {
                ActionCode = actionCode,
                ActionName = ResolveActionName(caption, controlName, eventName),
                ControlName = controlName,
                EventName = eventName,
                HandlerMethodName = handlerName,
                IsChecked = false,
                IsExistsInDB = false,
                IsActive = true
            };

            result.Add(dto);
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
                string.Format("{0}{1}", controlName, eventName),
                string.Format("{0}_{1}", controlName, "Click"),
                string.Format("{0}_ItemClick", controlName)
            };

            foreach (string candidate in candidates)
            {
                MethodInfo method = formType.GetMethod(candidate, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (method != null)
                {
                    return method.Name;
                }
            }

            return string.Empty;
        }

        private bool IsGridControl(Control control)
        {
            if (control == null)
            {
                return false;
            }

            Type type = control.GetType();
            return type.FullName != null && type.FullName.IndexOf("DevExpress.XtraGrid.GridControl", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
