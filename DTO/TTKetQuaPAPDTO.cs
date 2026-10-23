// File: DTO/TTKetQuaPAPDTO.cs
// Version: v2026.10.18.4
// Updated: 2026-10-18
// Changes: Carry the internal note saved in GPB_NHANMAU with the receiving/result transaction.

using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public class TTKetQuaPAPDTO
    {
        // Null keeps the existing note; empty text clears it when explicitly saved.
        public string GhiChuNoiBo { get; set; }
        // Null: caller cũ giữ nguyên metadata đã lưu.
        public ResultClinicalInfoDTO ClinicalInfo { get; set; }

        string _SoTBan;
        public string SoTBan
        {
            get { return _SoTBan; }
            set { _SoTBan = value; }
        }

        string _SoBN;
        public string SoBN
        {
            get { return _SoBN; }
            set { _SoBN = value; }
        }

        string _SoHS;
        public string SoHS
        {
            get { return _SoHS; }
            set { _SoHS = value; }
        }

        string _KetLuan;
        public string KetLuan
        {
            get { return _KetLuan; }
            set { _KetLuan = value; }
        }

        public string IDBacSiDuyet { get; set; }

        string _IDBacSiTH;
        public string IDBacSiTH
        {
            get { return _IDBacSiTH; }
            set { _IDBacSiTH = value; }
        }

        string _IDKTV;
        public string IDKTV
        {
            get { return _IDKTV; }
            set { _IDKTV = value; }
        }

        int _LoaiBenhPham;
        public int LoaiBenhPham
        {
            get { return _LoaiBenhPham; }
            set { _LoaiBenhPham = value; }
        }

        int _chatLuongPhet = 1;
        /// <summary>
        /// Chất lượng phết: 0 = không đạt, 1 = đạt.
        /// </summary>
        public int ChatLuongPhet
        {
            get { return _chatLuongPhet; }
            set { _chatLuongPhet = value; }
        }

        string _Host;
        public string Host
        {
            get { return _Host; }
            set { _Host = value; }
        }

        string _UserName;
        public string UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }
      
        DateTime _CDate;
        public DateTime CDate
        {
            get { return _CDate; }
            set { _CDate = value; }
        }
        DateTime _pDate;
        public DateTime pDate
        {
            get { return _pDate; }
            set { _pDate = value; }
        }

        string _GhiChu;
        public string GhiChu
        {
            get { return _GhiChu; }
            set { _GhiChu = value; }
        }

        int _IDDoiTac;
        public int IDDoiTac
        {
            get { return _IDDoiTac; }
            set { _IDDoiTac = value; }
        }
        string _KetLuanRtf;
        public string KetLuanRtf
        {
            get { return _KetLuanRtf; }
            set { _KetLuanRtf = value; }
        }

        string _KetLuan_ENG;
        public string KetLuan_ENG
        {
            get { return _KetLuan_ENG; }
            set { _KetLuan_ENG = value; }
        }
        string _KetLuan_ENGRtf;
        public string KetLuan_ENGRtf
        {
            get { return _KetLuan_ENGRtf; }
            set { _KetLuan_ENGRtf = value; }
        }
    }
}
