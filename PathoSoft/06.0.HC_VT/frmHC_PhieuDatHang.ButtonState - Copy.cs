using DevExpress.XtraGrid.Views.Base;
using System;

namespace PathoSoft
{
    public partial class frmHC_PhieuDatHang
    {
        private bool _isButtonStateHooked;

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            EnsureButtonStateHooks();
            RefreshTabPhieuDatHangButtonState();
        }

        private void EnsureButtonStateHooks()
        {
            if (_isButtonStateHooked)
                return;

            _isButtonStateHooked = true;

            viewDSPhieuDatHang.FocusedRowChanged += ViewDSPhieuDatHang_FocusedRowChanged;
            btnTimPhieuDatHang.Click += (s, e) => BeginInvoke((Action)RefreshTabPhieuDatHangButtonState);
            btnChuyenDuyet.Click += (s, e) => BeginInvoke((Action)RefreshTabPhieuDatHangButtonState);
            btnHuyChuyenDuyet.Click += (s, e) => BeginInvoke((Action)RefreshTabPhieuDatHangButtonState);
            btnDuyetPhieu.Click += (s, e) => BeginInvoke((Action)RefreshTabPhieuDatHangButtonState);
            btnHuyDuyet.Click += (s, e) => BeginInvoke((Action)RefreshTabPhieuDatHangButtonState);
            btnDatHang.Click += (s, e) => BeginInvoke((Action)RefreshTabPhieuDatHangButtonState);
            btnHuyDatHang.Click += (s, e) => BeginInvoke((Action)RefreshTabPhieuDatHangButtonState);
            btnTuChoi.Click += (s, e) => BeginInvoke((Action)RefreshTabPhieuDatHangButtonState);
        }

        private void ViewDSPhieuDatHang_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            RefreshTabPhieuDatHangButtonState();
        }

        private void RefreshTabPhieuDatHangButtonState()
        {
            TrangThaiDonDatHang trangThai = TrangThaiDonDatHang.KhoiTao;

            if (viewDSPhieuDatHang != null && viewDSPhieuDatHang.FocusedRowHandle >= 0)
            {
                trangThai = SafeGetTrangThai(viewDSPhieuDatHang, "TrangThai");
            }

            ApplyTabPhieuDatHangButtonState(trangThai);
        }

        private void ApplyTabPhieuDatHangButtonState(TrangThaiDonDatHang trangThai)
        {
            btnLamMoi2.Visible = true;
            btnThoat2.Visible = true;
            btnLamMoi2.Enabled = true;
            btnThoat2.Enabled = true;

            btnXoaPhieu.Visible = false;

            btnChuyenDuyet.Visible = true;
            btnHuyChuyenDuyet.Visible = false;
            btnDuyetPhieu.Visible = true;
            btnHuyDuyet.Visible = false;
            btnDatHang.Visible = true;
            btnHuyDatHang.Visible = false;

            btnXoaPhieu.Enabled = false;
            btnChuyenDuyet.Enabled = false;
            btnHuyChuyenDuyet.Enabled = false;
            btnDuyetPhieu.Enabled = false;
            btnHuyDuyet.Enabled = false;
            btnDatHang.Enabled = false;
            btnHuyDatHang.Enabled = false;
            btnTuChoi.Enabled = false;

            switch (trangThai)
            {
                case TrangThaiDonDatHang.KhoiTao:
                    btnXoaPhieu.Visible = true;
                    btnXoaPhieu.Enabled = true;
                    btnChuyenDuyet.Enabled = true;
                    break;

                case TrangThaiDonDatHang.ChuyenDuyet:
                    btnChuyenDuyet.Visible = false;
                    btnHuyChuyenDuyet.Visible = true;
                    btnHuyChuyenDuyet.Enabled = true;
                    btnDuyetPhieu.Enabled = true;
                    btnHuyDuyet.Enabled = true;
                    btnTuChoi.Enabled = true;
                    break;

                case TrangThaiDonDatHang.DuyetMua:
                    btnDuyetPhieu.Visible = false;
                    btnHuyDuyet.Visible = true;
                    btnHuyDatHang.Visible = true;
                    btnDatHang.Enabled = true;
                    btnHuyDatHang.Enabled = true;
                    break;

                case TrangThaiDonDatHang.DatHang:
                    btnDatHang.Visible = false;
                    btnHuyDatHang.Visible = true;
                    btnHuyDatHang.Enabled = true;
                    break;

                case TrangThaiDonDatHang.TuChoi:
                    break;
            }
        }
    }
}
