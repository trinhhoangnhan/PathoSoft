using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using BUS;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DTO;
using System.Windows.Forms;

namespace PathoSoft
{
    public class MainFormPermissionService
    {
        private readonly UserPermissionBus _userPermissionBus;
        private readonly SoftwareFunctionBus _softwareFunctionBus;
        private readonly FunctionActionBus _functionActionBus;

        public MainFormPermissionService()
        {
            _userPermissionBus = new UserPermissionBus();
            _softwareFunctionBus = new SoftwareFunctionBus();
            _functionActionBus = new FunctionActionBus();
        }

        public void ApplyUserFunctionPermissionFromDb(RibbonControl ribbonControl, UserDTO currentUser)
        {
            if (ribbonControl == null)
            {
                return;
            }

            DataTable users = _userPermissionBus.GetAllUsers();
            int userId = ResolveCurrentUserId(users, currentUser);
            if (userId <= 0)
            {
                return;
            }

            HashSet<int> allowedFunctionIds = GetAllowedFunctionIds(userId);
            Dictionary<string, SoftwareFunctionDto> functionByControl = GetMenuFunctionMapByControlName();

            foreach (BarItem barItem in ribbonControl.Items)
            {
                BarButtonItem button = barItem as BarButtonItem;
                if (button == null || string.IsNullOrWhiteSpace(button.Name))
                {
                    continue;
                }

                bool isAllowed = functionByControl.TryGetValue(button.Name, out SoftwareFunctionDto function)
                    && function.FunctionID > 0
                    && allowedFunctionIds.Contains(function.FunctionID);

                button.Visibility = isAllowed
                    ? BarItemVisibility.Always
                    : BarItemVisibility.Never;
            }

            ApplyRibbonContainerVisibility(ribbonControl);
        }

        private void ApplyRibbonContainerVisibility(RibbonControl ribbonControl)
        {
            foreach (RibbonPage page in ribbonControl.Pages)
            {
                ApplyPageVisibility(page);
            }

            foreach (RibbonPageCategory category in ribbonControl.PageCategories)
            {
                foreach (RibbonPage page in category.Pages)
                {
                    ApplyPageVisibility(page);
                }

                category.Visible = category.Pages.Cast<RibbonPage>().Any(p => p.Visible);
            }
        }

        private void ApplyPageVisibility(RibbonPage page)
        {
            if (page == null)
            {
                return;
            }

            foreach (RibbonPageGroup group in page.Groups)
            {
                group.Visible = HasVisibleItem(group);
            }

            page.Visible = page.Groups.Cast<RibbonPageGroup>().Any(g => g.Visible);
        }

        private bool HasVisibleItem(RibbonPageGroup group)
        {
            if (group == null)
            {
                return false;
            }

            foreach (BarItemLink link in group.ItemLinks)
            {
                if (link.Item != null && link.Item.Visibility == BarItemVisibility.Always)
                {
                    return true;
                }
            }

            return false;
        }

        public int ResolveCurrentUserId(DataTable users, UserDTO currentUser)
        {
            if (users == null || users.Rows.Count == 0)
            {
                return 0;
            }

            string currentLogin = !string.IsNullOrWhiteSpace(UserDTO.LoginName)
                ? UserDTO.LoginName
                : !string.IsNullOrWhiteSpace(AppRuntimeContext.CurrentLoginName)
                ? AppRuntimeContext.CurrentLoginName
                : (Environment.UserName ?? string.Empty);

            DataRow match = users.AsEnumerable()
                .FirstOrDefault(r => string.Equals(r.Field<string>("LoginName") ?? string.Empty,
                    currentLogin,
                    StringComparison.OrdinalIgnoreCase));

            if (match == null)
            {
                match = users.AsEnumerable()
                    .FirstOrDefault(r => string.Equals(r.Field<string>("UserName") ?? string.Empty,
                        currentLogin,
                        StringComparison.OrdinalIgnoreCase));
            }

            if (match == null)
            {
                return 0;
            }

            int userId;
            return int.TryParse(match["UserID"].ToString(), out userId) ? userId : 0;
        }

        public HashSet<int> GetAllowedFunctionIds(int userId)
        {
            List<UserPermissionTreeDto> tree = _userPermissionBus.GetPermissionTreeByUser(userId);
            return new HashSet<int>(tree
                .Where(x => x != null
                    && x.IsChecked
                    && x.FunctionID.HasValue
                    && !x.ActionID.HasValue)
                .Select(x => x.FunctionID.Value));
        }

        public Dictionary<string, SoftwareFunctionDto> GetMenuFunctionMapByControlName()
        {
            List<SoftwareFunctionDto> allFunctions = _softwareFunctionBus.GetAllFunctions();
            return allFunctions
                .Where(x => x != null
                    && string.Equals(x.FunctionType, "MenuItem", StringComparison.OrdinalIgnoreCase)
                    && !string.IsNullOrWhiteSpace(x.ControlName))
                .GroupBy(x => x.ControlName, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);
        }

        public void ApplyUserActionPermissionToForm(Form targetForm, string menuControlName)
        {
            if (targetForm == null)
            {
                return;
            }

            DataTable users = _userPermissionBus.GetAllUsers();
            int userId = ResolveCurrentUserId(users, null);
            if (userId <= 0)
            {
                return;
            }

            List<SoftwareFunctionDto> allFunctions = _softwareFunctionBus.GetAllFunctions();
            SoftwareFunctionDto function = ResolveMenuFunction(allFunctions, targetForm, menuControlName);

            if (function == null || function.FunctionID <= 0)
            {
                return;
            }

            List<UserActionPermissionDto> userActions = _userPermissionBus.GetUserActionPermissions(userId);
            HashSet<long> allowedFunctionActionIds = new HashSet<long>(userActions
                .Where(x => x != null
                    && x.IsAllowed
                    && x.FunctionID == function.FunctionID
                    && x.FunctionActionID > 0)
                .Select(x => x.FunctionActionID));

            List<FunctionActionDto> actions = _functionActionBus.GetActionsByFunctionId(function.FunctionID);
            foreach (FunctionActionDto action in actions)
            {
                if (action == null || string.IsNullOrWhiteSpace(action.ControlName))
                {
                    continue;
                }

                bool isAllowed = action.FunctionActionID > 0 && allowedFunctionActionIds.Contains(action.FunctionActionID);
                ApplyPermissionToNamedControl(targetForm, action.ControlName.Trim(), isAllowed);
                ApplyPermissionToNamedBarItem(targetForm, action.ControlName.Trim(), isAllowed);
            }
        }

        private SoftwareFunctionDto ResolveMenuFunction(List<SoftwareFunctionDto> allFunctions, Form targetForm, string menuControlName)
        {
            if (allFunctions == null || targetForm == null)
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(menuControlName))
            {
                SoftwareFunctionDto byControl = allFunctions.FirstOrDefault(x => x != null
                    && string.Equals(x.FunctionType, "MenuItem", StringComparison.OrdinalIgnoreCase)
                    && x.FunctionID > 0
                    && string.Equals((x.ControlName ?? string.Empty).Trim(), menuControlName.Trim(), StringComparison.OrdinalIgnoreCase));
                if (byControl != null)
                {
                    return byControl;
                }
            }

            string formName = targetForm.GetType().Name;
            string normalizedFormName = NormalizeName(formName);

            return allFunctions.FirstOrDefault(x => x != null
                && string.Equals(x.FunctionType, "MenuItem", StringComparison.OrdinalIgnoreCase)
                && x.FunctionID > 0
                && !string.IsNullOrWhiteSpace(x.FormName)
                && (string.Equals(x.FormName.Trim(), formName, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(NormalizeName(x.FormName), normalizedFormName, StringComparison.OrdinalIgnoreCase)));
        }

        private string NormalizeName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return value.Replace("_", string.Empty).Trim().ToLowerInvariant();
        }

        private void ApplyPermissionToNamedControl(Control parent, string controlName, bool isAllowed)
        {
            if (parent == null || string.IsNullOrWhiteSpace(controlName))
            {
                return;
            }

            Control target = FindControlRecursive(parent, controlName);
            if (target == null)
            {
                return;
            }

            target.Enabled = isAllowed;
            if (target is Button || target is SimpleButton)
            {
                target.Visible = isAllowed;
            }
        }

        private void ApplyPermissionToNamedBarItem(Form form, string controlName, bool isAllowed)
        {
            if (form == null || string.IsNullOrWhiteSpace(controlName))
            {
                return;
            }

            FieldInfo[] fields = form.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            foreach (FieldInfo field in fields)
            {
                if (!typeof(BarManager).IsAssignableFrom(field.FieldType))
                {
                    continue;
                }

                BarManager manager = field.GetValue(form) as BarManager;
                if (manager == null)
                {
                    continue;
                }

                foreach (BarItem item in manager.Items)
                {
                    if (item != null && string.Equals(item.Name, controlName, StringComparison.OrdinalIgnoreCase))
                    {
                        item.Enabled = isAllowed;
                        item.Visibility = isAllowed ? BarItemVisibility.Always : BarItemVisibility.Never;
                    }
                }
            }

            RibbonControl ribbon = form.Controls.OfType<RibbonControl>().FirstOrDefault()
                ?? form.Controls.OfType<Control>().SelectMany(x => x.Controls.OfType<RibbonControl>()).FirstOrDefault();
            if (ribbon != null)
            {
                foreach (BarItem item in ribbon.Items)
                {
                    if (item != null && string.Equals(item.Name, controlName, StringComparison.OrdinalIgnoreCase))
                    {
                        item.Enabled = isAllowed;
                        item.Visibility = isAllowed ? BarItemVisibility.Always : BarItemVisibility.Never;
                    }
                }
            }
        }

        private Control FindControlRecursive(Control parent, string controlName)
        {
            foreach (Control child in parent.Controls)
            {
                if (string.Equals(child.Name, controlName, StringComparison.OrdinalIgnoreCase))
                {
                    return child;
                }

                Control nested = FindControlRecursive(child, controlName);
                if (nested != null)
                {
                    return nested;
                }
            }

            return null;
        }
    }

    public static class AppRuntimeContext
    {
        public static string CurrentLoginName { get; set; }
    }
    
}
