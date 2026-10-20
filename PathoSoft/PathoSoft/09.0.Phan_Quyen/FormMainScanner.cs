// File: PathoSoft/09.0.Phan_Quyen/FormMainScanner.cs
// Version: v2026.10.18.11
// Updated: 2026-10-18
// Changes: Scan hidden and visible Ribbon menus, resolve actual event/generic targets without constructors, and correct assembly names.

using System;
using System.Collections.Generic;
using System.Linq;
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

        private Type _mainFormType;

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
            const string defaultKey = "Category::DEFAULT_CATEGORY";
            if (ribbon.Pages.Cast<RibbonPage>().Any(p => p.Category == null))
            {
                TryAddFunction(result, uniqueKeys, new SoftwareFunctionDto
                {
                    FunctionType = FunctionTypeCategory, FunctionCode = "DEFAULT_CATEGORY",
                    ControlName = "DEFAULT_CATEGORY", FunctionName = "Menu chung", NodeKey = defaultKey,
                    ParentNodeKey = string.Empty, IsActive = true
                });
                ScanRibbonPages(ribbon.Pages, defaultKey, result, uniqueKeys);
            }

            // Ribbon.Items also contains quick-access/application commands and items not linked to a page group.
            // Register them under a stable DB-only branch; scanning never adds links to the live Ribbon.
            var registeredControls = new HashSet<string>(result.Where(n => n.FunctionType == FunctionTypeMenuItem)
                .Select(n => n.ControlName), StringComparer.OrdinalIgnoreCase);
            var unlinked = ribbon.Items.Cast<BarItem>().Where(item => (item is BarButtonItem || item is BarSubItem)
                && !string.IsNullOrWhiteSpace(item.Name) && !registeredControls.Contains(item.Name)).ToList();
            if (unlinked.Count > 0)
            {
                string categoryKey = BuildNodeKey(FunctionTypeCategory, "SYS_RIBBON_UNASSIGNED", "");
                string pageKey = BuildNodeKey(FunctionTypePage, "SYS_RIBBON_COMMANDS", categoryKey);
                string groupKey = BuildNodeKey(FunctionTypeGroup, "SYS_RIBBON_ITEMS", pageKey);
                TryAddFunction(result, uniqueKeys, new SoftwareFunctionDto
                {
                    FunctionType = FunctionTypeCategory, FunctionCode = "SYS_RIBBON_UNASSIGNED", ControlName = "SYS_RIBBON_UNASSIGNED",
                    FunctionName = "Lệnh Ribbon chưa gắn nhóm", NodeKey = categoryKey, ParentNodeKey = "", IsActive = true, SortOrder = 999
                });
                TryAddFunction(result, uniqueKeys, new SoftwareFunctionDto
                {
                    FunctionType = FunctionTypePage, FunctionCode = "SYS_RIBBON_COMMANDS", ControlName = "SYS_RIBBON_COMMANDS",
                    FunctionName = "Lệnh hệ thống", NodeKey = pageKey, ParentNodeKey = categoryKey, IsActive = true
                });
                TryAddFunction(result, uniqueKeys, new SoftwareFunctionDto
                {
                    FunctionType = FunctionTypeGroup, FunctionCode = "SYS_RIBBON_ITEMS", ControlName = "SYS_RIBBON_ITEMS",
                    FunctionName = "Menu chưa gắn nhóm", NodeKey = groupKey, ParentNodeKey = pageKey, IsActive = true
                });
                int order = 0;
                foreach (var item in unlinked) ScanBarItemRecursive(item, groupKey, result, uniqueKeys, ref order);
            }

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
                string categoryName = string.IsNullOrWhiteSpace(category.Text) ? category.Name : category.Text;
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
                if (parentKey != "Category::DEFAULT_CATEGORY" && !string.IsNullOrEmpty(parentKey) && page.Category == null)
                {
                    continue;
                }

                if ((string.IsNullOrEmpty(parentKey) || parentKey == "Category::DEFAULT_CATEGORY") && page.Category != null)
                {
                    continue;
                }

                string pageName = string.IsNullOrWhiteSpace(page.Text) ? page.Name : page.Text;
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
                string groupName = string.IsNullOrWhiteSpace(group.Text) ? group.Name : group.Text;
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
            if (buttonItem != null || item is BarSubItem)
            {
                string itemName = string.IsNullOrWhiteSpace(item.Caption) ? item.Name : item.Caption;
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
            Type target = ResolveTargetFormType(item);
            return target == null ? string.Empty : target.Name;
        }

        public string ResolveAssemblyName(BarItem item)
        {
            Type target = ResolveTargetFormType(item);
            return target == null ? string.Empty : target.Assembly.GetName().Name;
        }

        private Type ResolveTargetFormType(BarItem item)
        {
            if (item == null) return null;
            Type typed = item.Tag as Type;
            if (typed != null && typeof(Form).IsAssignableFrom(typed)) return typed;
            string name = item.Tag as string;
            if (!string.IsNullOrWhiteSpace(name) && _mainFormType != null)
            {
                var matches = _mainFormType.Assembly.GetTypes().Where(t => typeof(Form).IsAssignableFrom(t)
                    && (string.Equals(t.Name, name.Trim(), StringComparison.OrdinalIgnoreCase)
                    || string.Equals(t.FullName, name.Trim(), StringComparison.OrdinalIgnoreCase))).ToList();
                if (matches.Count == 1) return matches[0];
            }
            return _mainFormType == null ? null : FormCommandMetadata.ResolveTargetForm(_mainFormType, item.Name);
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
