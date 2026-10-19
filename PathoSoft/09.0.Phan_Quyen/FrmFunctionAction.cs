// File: PathoSoft/09.0.Phan_Quyen/FrmFunctionAction.cs
// Version: v2026.10.18.14
// Updated: 2026-10-18
// Changes: Pair the SearchLookUpEdit handler with the canonical Designer and ignore editor events during initialization.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using BUS;
using DevExpress.XtraEditors;
using DTO;

namespace PathoSoft
{
    public partial class FrmFunctionAction : XtraForm
    {
        private readonly FunctionActionBus _actionBus;
        private readonly SoftwareFunctionBus _functionBus;
        private readonly FormActionScanner _scanner;
        private List<SoftwareFunctionDto> _functions;
        private BindingList<FunctionActionDto> _actions;
        private bool _loadingFunctions;

        public FrmFunctionAction()
        {
            // Designer may raise editor events before services and binding lists are ready.
            _loadingFunctions = true;
            InitializeComponent();
            _actionBus = new FunctionActionBus();
            _functionBus = new SoftwareFunctionBus();
            _scanner = new FormActionScanner();
            _functions = new List<SoftwareFunctionDto>();
            _actions = new BindingList<FunctionActionDto>();
            _loadingFunctions = false;
        }

        private void FrmFunctionAction_Load(object sender, EventArgs e)
        {
            LoadFunctions();
        }

        private void cboFunction_EditValueChanged(object sender, EventArgs e)
        {
            if (_loadingFunctions) return;
            ScanSelectedFormActions();
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            SetAllChecked(true);
        }

        private void btnUnselectAll_Click(object sender, EventArgs e)
        {
            SetAllChecked(false);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveActions();
        }

        private void LoadFunctions()
        {
            _loadingFunctions = true;
            try
            {
                _functions = _functionBus.GetAllFunctions()
                    .Where(x => x != null && string.Equals(x.FunctionType, "MenuItem", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(x => x.FunctionName)
                    .ToList();

                cboFunction.Properties.DataSource = _functions;
                cboFunction.EditValue = _functions.Count == 0 ? null : (object)_functions[0].FunctionID;
            }
            catch (Exception ex)
            {
                _functions = new List<SoftwareFunctionDto>();
                cboFunction.Properties.DataSource = _functions;
                cboFunction.EditValue = null;
                ShowError("Tải danh sách chức năng", ex);
            }
            finally
            {
                _loadingFunctions = false;
            }
            ScanSelectedFormActions();
        }

        private SoftwareFunctionDto GetSelectedFunction()
        {
            int functionId;
            if (_functions == null || !int.TryParse(Convert.ToString(cboFunction.EditValue), out functionId))
                return null;

            return _functions.FirstOrDefault(x => x.FunctionID == functionId);
        }

        private void ScanSelectedFormActions()
        {
            try
            {
                // Không giữ action của form cũ nếu lựa chọn mới không có form hoặc quét bị lỗi.
                _actions = new BindingList<FunctionActionDto>();
                grdActions.DataSource = _actions;
                SoftwareFunctionDto selected = GetSelectedFunction();
                if (selected == null || string.IsNullOrWhiteSpace(selected.FormName))
                {
                    return;
                }

                Type formType = ResolveFormType(selected.FormName);
                if (formType == null)
                {
                    ShowInfo("Không tìm thấy form để quét action. Vui lòng kiểm tra FormName đã lưu.");
                    return;
                }

                // Metadata only: never start camera/HIS/GPB work from a form constructor while scanning.
                List<FunctionActionDto> scanned = _scanner.ScanActions(formType);

                List<FunctionActionDto> merged = _actionBus.MergeScannedActionsWithDb(selected.FunctionID, scanned);
                _actions = new BindingList<FunctionActionDto>(merged);
                grdActions.DataSource = _actions;
                viewActions.BestFitColumns();
            }
            catch (Exception ex)
            {
                ShowError("Scan action", ex);
            }
        }

        private void SaveActions()
        {
            try
            {
                SoftwareFunctionDto selected = GetSelectedFunction();
                if (selected == null)
                {
                    ShowInfo("Chưa chọn chức năng.");
                    return;
                }

                viewActions.CloseEditor();
                viewActions.UpdateCurrentRow();
                List<FunctionActionDto> selectedActions = _actions.Where(x => x != null && x.IsChecked).ToList();
                if (selectedActions.Count == 0)
                {
                    ShowInfo("Chưa chọn action để lưu.");
                    return;
                }

                int saved = _actionBus.SaveSelectedActions(selected.FunctionID, selectedActions);
                ShowInfo(string.Format("Lưu thành công: {0} dòng.", saved));
                ScanSelectedFormActions();
            }
            catch (Exception ex)
            {
                ShowError("Lưu action", ex);
            }
        }

        private void SetAllChecked(bool isChecked)
        {
            viewActions.CloseEditor();
            viewActions.UpdateCurrentRow();

            foreach (FunctionActionDto item in _actions)
            {
                item.IsChecked = isChecked;
            }

            grdActions.RefreshDataSource();
            viewActions.RefreshData();
        }

        private Type ResolveFormType(string formName)
        {
            if (string.IsNullOrWhiteSpace(formName))
            {
                return null;
            }

            Type formType = Type.GetType(formName, false);
            if (formType == null)
            {
                foreach (System.Reflection.Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    formType = asm.GetType(formName, false);
                    if (formType != null)
                    {
                        break;
                    }

                    Type[] types;
                    try
                    {
                        types = asm.GetTypes();
                    }
                    catch (ReflectionTypeLoadException ex)
                    {
                        types = ex.Types == null
                            ? new Type[0]
                            : ex.Types.Where(t => t != null).ToArray();
                    }
                    catch
                    {
                        types = new Type[0];
                    }

                    formType = types.FirstOrDefault(t =>
                        typeof(Form).IsAssignableFrom(t)
                        && string.Equals(t.Name, formName, StringComparison.OrdinalIgnoreCase));
                    if (formType != null)
                    {
                        break;
                    }
                }
            }

            return formType;
        }

        private void ShowInfo(string message)
        {
            XtraMessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowError(string actionName, Exception ex)
        {
            XtraMessageBox.Show(this,
                string.Format("{0} lỗi: {1}", actionName, ex.Message),
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
