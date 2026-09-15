using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.IO;
using BUS;
using System.Runtime.InteropServices;
using DShowNET;
using DShowNET.Device;
using System.Collections;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Data.SqlClient;

namespace PathoSoft
{
    public partial class frmChupHinh_DS : DevExpress.XtraEditors.XtraForm, ISampleGrabberCB
    {
        // --- Fields: Quản lý thiết bị, hình ảnh, trạng thái ---
        private string pathTemp = "";
        public string sThuGoc = "";
        private Bitmap bmHinh1 = null;
        private Bitmap bmHinh2 = null;
        public string sotieuban = "";
        public string DVuCode = "";
        public string sophieu = "";
        public int isCl = 0;
        private int flag = 0;
        private int[] isImg = new int[4]{0,0,0,0} ;
        public delegate void DelegeChupH(object sender, Object data);
        public event DelegeChupH thoatEven;

        // DirectShow.NET
        private ArrayList capDevices;
        private IMediaControl mediaCtrl;
        private ICaptureGraphBuilder2 capGraph;
        private ISampleGrabber sampGrabber;
        private IBaseFilter capFilter;
        private IGraphBuilder graphBuilder;
        private VideoInfoHeader videoInfoHeader;
        private IVideoWindow videoWin;
        private IMediaEventEx mediaEvt;
        private IBaseFilter baseGrabFlt;
        private const int WM_GRAPHNOTIFY = 0x00008001;
        private const int WS_CHILD = 0x40000000;
        private const int WS_CLIPCHILDREN = 0x02000000;
        private const int WS_CLIPSIBLINGS = 0x04000000;
        private bool firstActive;
#if DEBUG
        private int rotCookie = 0;
#endif
        private byte[] savedArray;
        private bool captured = true;
        private int bufferedSize;
        private int p100 = 0, p400 = 0;
        private string UrlSave = "";
        public static string _strConnectPK;
        SqlConnection conpk;

        // --- Constructor ---
        public frmChupHinh_DS() { InitializeComponent(); }
        public frmChupHinh_DS(string _sotieuban, int _isCl)
        {
            InitializeComponent();
            sotieuban = _sotieuban;
            isCl = _isCl;
        }

        // --- Khởi tạo thiết bị, kết nối DB ---
        public void InitCapDev()
        {
            if (!DsUtils.IsCorrectDirectXVersion())
            {
                MessageBox.Show(this, "DirectX 8.1 NOT installed!", "DirectShow.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close(); return;
            }
            if (!DsDev.GetDevicesOfCat(FilterCategory.VideoInputDevice, out capDevices))
            {
                MessageBox.Show(this, "No video capture devices found!", "DirectShow.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            DsDevice dev = null;
            if (capDevices.Count == 1)
                dev = capDevices[0] as DsDevice;
            else
            {
                DeviceSelector selector = new DeviceSelector(capDevices);
                selector.ShowDialog(this);
                dev = selector.SelectedDevice;
            }
            if (dev == null) { this.Close(); return; }
            if (!StartupVideo(dev.Mon))
            {
                MessageBox.Show(this, "No video capture devices found!", "DirectShow.NET", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        public void getConnectStringPK()
        {
            string _sConnection = DTO.PathoSoftDatabase.GetConnectionString();
            _strConnectPK = _sConnection;
        }
        public void CnPKham()
        {
            if (conpk == null || conpk.State == ConnectionState.Closed)
            {
                getConnectStringPK();
                conpk = Uit.it_Conn.getConnect(_strConnectPK);
            }
        }
        public void getPathStrHinh(SqlConnection conpk)
        {
            DataTable dtUrl = GetThongTinSearchBUS.GetURLHinh(hensu.URLHINH_CONF, conpk);
            if (dtUrl != null)
                sThuGoc = Convert.ToString(dtUrl.Rows[0]["GiaTri"]);
        }

        // --- Sự kiện Form ---
        private SequenceManager _seq;
        private void frmChupHinh_Load(object sender, EventArgs e)
        {
            try
            {
                txtsohs.Text = "";
                txtsobn.Text = "";
                txtSoTieuBan.Text = sotieuban;
                txtdiachi.Text = "";
                txtGioi.Text = "";
                txtHoTen.Text = "";
                txttendv.Text = "";
                txtTuoi.Text = "";
                CnPKham();
                getPathStrHinh(conpk);
                pathTemp = Application.StartupPath + "\\PictureTemp";
                if (!Directory.Exists(pathTemp)) Directory.CreateDirectory(pathTemp);
                if (isCl == 1)
                {
                    txtSoTieuBan.Enabled = false;
                    btnNext.Visible = false;
                    btnPrevious.Visible = false;
                    btngo.Visible = false;
                    btngo_Click(sender, e);
                }
                else
                {
                    txtSoTieuBan.Enabled = true;
                }
                if (txtSoTieuBan.Text != "") btngo_Click(sender, e);
                if (firstActive) return;
                firstActive = true;
                InitCapDev();

                _seq = new SequenceManager(txtSoTieuBan, btnPrevious, allowExpand: true, minValue: 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH" + ex.Message.ToString(), "Thông Báo");
            }
        }
        private void frmChupHinh_DS_Activated(object sender, EventArgs e)
        {
            if (firstActive) return;
            firstActive = true;
            InitCapDev();
        }
        private void frmChupHinh_DS_FormClosed(object sender, FormClosedEventArgs e)
        {
            capFilter = null;
            if (mediaCtrl != null) mediaCtrl.Stop();
        }

        // --- Xử lý hình ảnh ---
        private void ClearHinh(int NumHinh)
        {
            if (NumHinh == 1 && bmHinh1 != null)
            {
                bmHinh1.Dispose(); bmHinh1 = null; pic100.Image = null; pic100.Refresh();
            }
            else if (NumHinh == 2 && bmHinh2 != null)
            {
                bmHinh2.Dispose(); bmHinh2 = null; pic400.Image = null; pic400.Refresh();
            }
            else if (NumHinh == 0)
            {
                if (bmHinh1 != null) { bmHinh1.Dispose(); bmHinh1 = null; pic100.Image = null; pic100.Refresh(); }
                if (bmHinh2 != null) { bmHinh2.Dispose(); bmHinh2 = null; pic400.Image = null; pic400.Refresh(); }
            }
        }
        private void LoadHinh(PictureBox edit, string pathStr)
        {
            if (!File.Exists(pathStr)) return;
            using (Stream stream = File.Open(pathStr, FileMode.Open, FileAccess.Read, FileShare.Delete))
            {
                if (edit.Name == "pic100")
                {
                    bmHinh1?.Dispose();
                    bmHinh1 = (Bitmap)Bitmap.FromStream(stream);
                    edit.Image = bmHinh1;
                }
                else if (edit.Name == "pic400")
                {
                    bmHinh2?.Dispose();
                    bmHinh2 = (Bitmap)Bitmap.FromStream(stream);
                    edit.Image = bmHinh2;
                }
            }
        }
        private void xoaHinh(string path, PictureEdit edit)
        {
            if (!File.Exists(path)) return;
            if (edit.Name == "pic100" && bmHinh1 != null)
            {
                bmHinh1.Dispose(); pic100.Image = null;
            }
            else if (edit.Name == "pic400" && bmHinh2 != null)
            {
                bmHinh2.Dispose(); pic400.Image = null;
            }
            File.Delete(path);
        }
        private void ChinhDoSang(string pathStrbf, string pathStr)
        {
            float value = int.Parse(txtdosang.Text) * 10;
            using (Stream stream = File.Open(pathStrbf, FileMode.Open, FileAccess.ReadWrite, FileShare.Delete))
            {
                using (Bitmap m_Bitmap = (Bitmap)Bitmap.FromStream(stream))
                {
                    BitmapFilter.Brightness(m_Bitmap, value);
                    BitmapFilter.Contrast(m_Bitmap, (sbyte)value);
                    Rectangle cropRect = new Rectangle(8, 3, m_Bitmap.Width - 20, m_Bitmap.Height - 4);
                    using (Bitmap target = (Bitmap)cropImage(m_Bitmap, cropRect))
                    {
                        target.Save(pathStr, ImageFormat.Jpeg);
                    }
                }
            }
            File.Delete(pathStrbf);
        }
        private static Image cropImage(Bitmap img, Rectangle cropArea)
        {
            using (Bitmap bmpImage = new Bitmap(img))
            {
                return bmpImage.Clone(cropArea, bmpImage.PixelFormat);
            }
        }
        private void LuuImage(string PreName, int imgTimes)
        {
            DataTable dtPL = GetThongTinSearchBUS.SearchPhanLoaiDV(DVuCode, conpk);
            int NhomPL = (dtPL.Rows.Count > 0) ? int.Parse(dtPL.Rows[0]["IDLoai"].ToString()) : 0;
            string pathStr, pathStrbF, pathHinh1Ser;
            if (NhomPL == 1 && isCl == 1)
            {
                pathStr = pathTemp + PreName + sotieuban + "_" + isCl.ToString() + ".jpg";
                pathStrbF = pathTemp + PreName + sotieuban + "bf_" + isCl.ToString() + ".jpg";
                pathHinh1Ser = UrlSave + PreName + sotieuban + "_" + isCl.ToString() + ".jpg";
            }
            else
            {
                pathStr = pathTemp + PreName + sotieuban + ".jpg";
                pathStrbF = pathTemp + PreName + sotieuban + "bf_" + ".jpg";
                pathHinh1Ser = UrlSave + PreName + sotieuban + ".jpg";
            }
            if (imgTimes == 1 && pic100.Image != null)
            {
                pic100.Image.Save(pathStrbF, ImageFormat.Jpeg);
                ChinhDoSang(pathStrbF, pathStr);
                LoadHinh(pic100, pathStr);
            }
            if (imgTimes == 2 && pic400.Image != null)
            {
                pic400.Image.Save(pathStrbF, ImageFormat.Jpeg);
                ChinhDoSang(pathStrbF, pathStr);
                pic400.Image = null;
                LoadHinh(pic400, pathStr);
            }
            if (File.Exists(pathStr))
            {
                flag = 1;
                isImg[0] = 1;
                if (!Directory.Exists(sThuGoc)) Directory.CreateDirectory(sThuGoc);
                if (File.Exists(pathHinh1Ser)) File.Delete(pathHinh1Ser);
                File.Copy(pathStr, pathHinh1Ser);
                File.Delete(pathStr);
            }
        }

        // --- Sự kiện UI ---
        private void btnThoat_Click(object sender, EventArgs e)
        {
            try
            {
                ClearHinh(0);
                thoatEven?.Invoke(this, isImg);
                CloseInterfaces();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH-" + ex.Message.ToString(), "Thông Báo");
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (pic100.Image != null)
                {
                    ClearHinh(1);
                    LuuImage("\\x100_", 1);
                }
                if (pic400.Image != null)
                {
                    ClearHinh(2);
                    LuuImage("\\x400_", 2);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH-" + ex.Message.ToString(), "Thông Báo");
                return;
            }
            finally
            {
                flag = 1;
                thoatEven?.Invoke(this, isImg);
            }
        }
        private void btnChupHinh_Click(object sender, EventArgs e)
        {
            try
            {
                int hr;
                p100 = 1;
                captured = false;
                int w = videoInfoHeader.BmiHeader.Width;
                int h = videoInfoHeader.BmiHeader.Height;
                int stride = w * 3;
                int bufferSize = h * stride;
                if (bufferSize < 1000 || bufferSize > hensu.MaxImageSize) {
                    MessageBox.Show($"Kích thước buffer không hợp lệ: w={w}, h={h}, stride={stride}, bufferSize={bufferSize}", "Thông Báo");
                    return;
                }
                if (savedArray == null || savedArray.Length != bufferSize)
                    savedArray = new byte[bufferSize];
                pic100.Image?.Dispose();
                pic100.Image = null;
                hr = sampGrabber.SetCallback(this, 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH" + ex.Message.ToString(), "Thông Báo");
                return;
            }
        }
        private void btnChupHinhX400_Click(object sender, EventArgs e)
        {
            try
            {
                int hr;
                p400 = 1;
                captured = false;
                int w = videoInfoHeader.BmiHeader.Width;
                int h = videoInfoHeader.BmiHeader.Height;
                int stride = w * 3;
                int bufferSize = h * stride;
                if (bufferSize < 1000 || bufferSize > hensu.MaxImageSize) {
                    MessageBox.Show($"Kích thước buffer không hợp lệ: w={w}, h={h}, stride={stride}, bufferSize={bufferSize}", "Thông Báo");
                    return;
                }
                if (savedArray == null || savedArray.Length != bufferSize)
                    savedArray = new byte[bufferSize];
                pic400.Image?.Dispose();
                pic400.Image = null;
                hr = sampGrabber.SetCallback(this, 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH" + ex.Message.ToString(), "Thông Báo");
                return;
            }
        }
        // XÓA TOÀN BỘ PHIÊN BẢN TRÙNG LẶP của các hàm btnChupHinh_Click, btnChupHinhX400_Click, btnLuu_Click
        // GIỮ LẠI DUY NHẤT MỖI HÀM:
        // private void btnChupHinh_Click(object sender, EventArgs e) {...}
        // private void btnChupHinhX400_Click(object sender, EventArgs e) {...}
        // private void btnLuu_Click(object sender, EventArgs e) {...}
        private void frmChupHinh_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F9) btnChupHinh_Click(sender, e);
                else if (e.KeyCode == Keys.F10) btnChupHinhX400_Click(sender, e);
                else if (e.KeyCode == Keys.F11) btnLuu_Click(sender, e);
                else if (e.KeyCode == Keys.Escape) btnThoat_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH-" + ex.Message.ToString(), "Thông Báo");
            }
        }
        private void pic100_Click(object sender, EventArgs e)
        {
            if (btnChupHinh.Enabled) btnChupHinh_Click(sender, e);
        }
        private void pic400_Click(object sender, EventArgs e)
        {
            if (btnChupHinhX400.Enabled) btnChupHinhX400_Click(sender, e);
        }

        // --- Tiện ích ---
        public string Right(string value, int length)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value.Substring(value.Length - length);
        }
        public string Left(string value, int length)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value.Substring(0, length);
        }

        // --- Quản lý thiết bị, COM objects ---
        void CloseInterfaces()
        {
            int hr;
            try
            {
#if DEBUG
                if (rotCookie != 0) DsROT.RemoveGraphFromRot(ref rotCookie);
#endif
                if (mediaCtrl != null) { hr = mediaCtrl.Stop(); mediaCtrl = null; }
                if (mediaEvt != null) { hr = mediaEvt.SetNotifyWindow(IntPtr.Zero, WM_GRAPHNOTIFY, IntPtr.Zero); mediaEvt = null; }
                if (videoWin != null) { hr = videoWin.put_Visible(DsHlp.OAFALSE); hr = videoWin.put_Owner(IntPtr.Zero); videoWin = null; }
                baseGrabFlt = null;
                if (sampGrabber != null) { Marshal.ReleaseComObject(sampGrabber); sampGrabber = null; }
                if (capGraph != null) { Marshal.ReleaseComObject(capGraph); capGraph = null; }
                if (graphBuilder != null) { Marshal.ReleaseComObject(graphBuilder); graphBuilder = null; }
                if (capFilter != null) { Marshal.ReleaseComObject(capFilter); capFilter = null; }
                if (capDevices != null)
                {
                    foreach (DsDevice d in capDevices) d.Dispose();
                    capDevices = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH-" + ex.Message.ToString(), "Thông Báo");
            }
        }

        // --- Các hàm DirectShow.NET giữ nguyên logic cũ, chỉ tối ưu quản lý vùng nhớ ---
        bool StartupVideo(UCOMIMoniker mon)
        {
            int hr;
            try
            {
                if (!CreateCaptureDevice(mon)) return false;
                if (!GetInterfaces()) return false;
                if (!SetupGraph()) return false;
                if (!SetupVideoWindow()) return false;
#if DEBUG
                DsROT.AddGraphToRot(graphBuilder, out rotCookie);
#endif
                hr = mediaCtrl.Run();
                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                DsUtils.ShowTunerPinDialog(capGraph, capFilter, this.Handle);
                return true;
            }
            catch (Exception ee)
            {
                MessageBox.Show(this, "Could not start video stream\r\n" + ee.Message, "DirectShow.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }
        private void btngo_Click(object sender, EventArgs e)
        {
            string SoTieuBan = txtSoTieuBan.Text;
            if (SoTieuBan.Equals("")) return;
            DataTable dt = GetThongTinSearchBUS.SearchDaXacNhanBySoTB(SoTieuBan, conpk);
            if (dt != null && dt.Rows.Count > 0)
            {
                btnChupHinh.Enabled = true;
                btnChupHinhX400.Enabled = true;
                btnLuu.Enabled = true;
                DateTime NgayNhan = DateTime.Parse(dt.Rows[0]["ngaynhan"].ToString());
                CreateDir(NgayNhan);
                txtHoTen.Text = dt.Rows[0]["HoTen"].ToString();
                txtTuoi.Text = dt.Rows[0]["namsinh"].ToString() + "(" + dt.Rows[0]["tuoi"].ToString() + " Tuổi)";
                txtGioi.Text = dt.Rows[0]["gioi"].ToString();
                txtdiachi.Text = dt.Rows[0]["DiaChi"].ToString();
                txttendv.Text = dt.Rows[0]["tendvu"].ToString();
                txtsohs.Text = dt.Rows[0]["SoHS"].ToString();
                txtsobn.Text = dt.Rows[0]["SoBN"].ToString();
                sotieuban = txtSoTieuBan.Text;
                DVuCode = dt.Rows[0]["dvucode"].ToString();
                ReloadImage(pathTemp, UrlSave);
                string[] words = txtsobn.Text.Split(new string[] { "*" }, StringSplitOptions.None);
                string stb = (words.Length > 1) ? words[0] + "_" + words[1] : txtsobn.Text;
                pathTemp = Application.StartupPath + "\\PictureTemp";
                if (!Directory.Exists(pathTemp)) Directory.CreateDirectory(pathTemp);
            }
            else
            {
                txtHoTen.Text = "";
                txtTuoi.Text = "";
                txtGioi.Text = "";
                txtdiachi.Text = "";
                txttendv.Text = "";
                txtsohs.Text = "";
                txtsobn.Text = "";
            }
        }
        int ISampleGrabberCB.SampleCB(double SampleTime, IMediaSample pSample)
        {
            return 0;
        }
        int ISampleGrabberCB.BufferCB(double SampleTime, IntPtr pBuffer, int BufferLen)
        {
            if (captured || (savedArray == null)) return 0;
            captured = true;
            bufferedSize = BufferLen;
            if ((pBuffer != IntPtr.Zero) && (BufferLen > 1000) && (BufferLen <= savedArray.Length))
                Marshal.Copy(pBuffer, savedArray, 0, BufferLen);
            if (p100 == 1)
                this.BeginInvoke(new Action(OnCaptureDone));
            else if (p400 == 1)
                this.BeginInvoke(new Action(OnCaptureDonePic400));
            return 0;
        }
        // Bổ sung lại các phương thức bị thiếu
        bool CreateCaptureDevice(UCOMIMoniker mon)
        {
            object capObj = null;
            try
            {
                Guid gbf = typeof(IBaseFilter).GUID;
                mon.BindToObject(null, null, ref gbf, out capObj);
                capFilter = (IBaseFilter)capObj;
                capObj = null;
                return true;
            }
            catch (Exception ee)
            {
                MessageBox.Show(this, "Could not create capture device\r\n" + ee.Message, "DirectShow.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            finally
            {
                if (capObj != null) Marshal.ReleaseComObject(capObj); capObj = null;
            }
        }
        bool GetInterfaces()
        {
            Type comType = null;
            object comObj = null;
            try
            {
                comType = Type.GetTypeFromCLSID(Clsid.FilterGraph);
                if (comType == null) throw new NotImplementedException(@"DirectShow FilterGraph not installed/registered!");
                comObj = Activator.CreateInstance(comType);
                graphBuilder = (IGraphBuilder)comObj; comObj = null;
                Guid clsid = Clsid.CaptureGraphBuilder2;
                Guid riid = typeof(ICaptureGraphBuilder2).GUID;
                comObj = DsBugWO.CreateDsInstance(ref clsid, ref riid);
                capGraph = (ICaptureGraphBuilder2)comObj; comObj = null;
                comType = Type.GetTypeFromCLSID(Clsid.SampleGrabber);
                if (comType == null) throw new NotImplementedException(@"DirectShow SampleGrabber not installed/registered!");
                comObj = Activator.CreateInstance(comType);
                sampGrabber = (ISampleGrabber)comObj; comObj = null;
                mediaCtrl = (IMediaControl)graphBuilder;
                videoWin = (IVideoWindow)graphBuilder;
                mediaEvt = (IMediaEventEx)graphBuilder;
                baseGrabFlt = (IBaseFilter)sampGrabber;
                return true;
            }
            catch (Exception ee)
            {
                MessageBox.Show(this, "Could not get interfaces\r\n" + ee.Message, "DirectShow.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            finally
            {
                if (comObj != null) Marshal.ReleaseComObject(comObj); comObj = null;
            }
        }
        bool SetupGraph()
        {
            int hr;
            try
            {
                hr = capGraph.SetFiltergraph(graphBuilder);
                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                hr = graphBuilder.AddFilter(capFilter, "Ds.NET Video Capture Device");
                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                DsUtils.ShowCapPinDialog(capGraph, capFilter, this.Handle);
                AMMediaType media = new AMMediaType();
                media.majorType = MediaType.Video;
                media.subType = MediaSubType.RGB24;
                media.formatType = FormatType.VideoInfo;
                hr = sampGrabber.SetMediaType(media);
                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                hr = graphBuilder.AddFilter(baseGrabFlt, "Ds.NET Grabber");
                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                Guid cat = PinCategory.Preview;
                Guid med = MediaType.Video;
                hr = capGraph.RenderStream(ref cat, ref med, capFilter, null, null);
                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                cat = PinCategory.Capture;
                med = MediaType.Video;
                hr = capGraph.RenderStream(ref cat, ref med, capFilter, null, baseGrabFlt);
                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                media = new AMMediaType();
                hr = sampGrabber.GetConnectedMediaType(media);
                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                if ((media.formatType != FormatType.VideoInfo) || (media.formatPtr == IntPtr.Zero))
                    throw new NotSupportedException("Unknown Grabber Media Format");
                videoInfoHeader = (VideoInfoHeader)Marshal.PtrToStructure(media.formatPtr, typeof(VideoInfoHeader));
                Marshal.FreeCoTaskMem(media.formatPtr);
                media.formatPtr = IntPtr.Zero;
                hr = sampGrabber.SetBufferSamples(false);
                if (hr == 0) hr = sampGrabber.SetOneShot(false);
                if (hr == 0) hr = sampGrabber.SetCallback(null, 0);
                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                return true;
            }
            catch (Exception ee)
            {
                MessageBox.Show(this, "Could not setup graph\r\n" + ee.Message, "DirectShow.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }
        bool SetupVideoWindow()
        {
            int hr;
            try
            {
                hr = videoWin.put_Owner(videoPanel.Handle);
                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                hr = videoWin.put_WindowStyle(WS_CHILD | WS_CLIPCHILDREN);
                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                ResizeVideoWindow();
                hr = videoWin.put_Visible(DsHlp.OATRUE);
                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                hr = mediaEvt.SetNotifyWindow(this.Handle, WM_GRAPHNOTIFY, IntPtr.Zero);
                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                return true;
            }
            catch (Exception ee)
            {
                MessageBox.Show(this, "Could not setup video window\r\n" + ee.Message, "DirectShow.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }
        void CreateDir(DateTime NgNhan)
        {
            DateTime dt = NgNhan;
            string namthang = dt.Year.ToString() + Uit.it_String.Right("0" + dt.Month.ToString(), 2);
            string urlNam = sThuGoc + "\\" + namthang.Substring(0, 4);
            string urlThang = sThuGoc + "\\" + namthang.Substring(0, 4) + "\\" + namthang.Substring(2, 4);
            if (!Directory.Exists(urlNam)) Directory.CreateDirectory(urlNam);
            if (!Directory.Exists(urlThang)) Directory.CreateDirectory(urlThang);
            UrlSave = urlThang + "\\";
        }
        void OnCaptureDone()
        {
            try
            {
                int hr;
                if (sampGrabber == null)
                    return;
                hr = sampGrabber.SetCallback(null, 0);

                int w = videoInfoHeader.BmiHeader.Width;
                int h = videoInfoHeader.BmiHeader.Height;
                if (((w & 0x03) != 0) || (w < 32) || (w > 8196) || (h < 32) || (h > 8196))
                    return;

                if (savedArray == null)
                    return;

                int stride = checked(w * 3);

                int required = checked(h * stride);
                if (savedArray.Length < required)
                    return;

                GCHandle handle = GCHandle.Alloc(savedArray, GCHandleType.Pinned);
                try
                {
                    IntPtr scan0 = handle.AddrOfPinnedObject();
                    scan0 = IntPtr.Add(scan0, checked((h - 1) * stride));

                    Bitmap b = new Bitmap(w, h, -stride, PixelFormat.Format24bppRgb, scan0);

                    savedArray = null;

                    Image old = pic100.Image;
                    pic100.Image = b;
                    if (old != null)
                        old.Dispose();

                    /*======================save image====================*/
                    LuuImage("\\x100_", 1);
                    p100 = 0;
                    /*======================end save image====================*/
                }
                finally
                {
                    if (handle.IsAllocated)
                        handle.Free();
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(this, "Could not grab picture\r\n" + ee.Message, "DirectShow.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
        void OnCaptureDonePic400()
        {
            try
            {
                int hr;
                if (sampGrabber == null)
                    return;
                hr = sampGrabber.SetCallback(null, 0);

                int w = videoInfoHeader.BmiHeader.Width;
                int h = videoInfoHeader.BmiHeader.Height;
                if (((w & 0x03) != 0) || (w < 32) || (w > 8192) || (h < 32) || (h > 8192))
                    return;

                // Validate buffer
                if (savedArray == null)
                    return;

                // Compute stride safely
                int stride = checked(w * 3);

                // Ensure buffer is large enough for h rows
                int required = checked(h * stride);
                if (savedArray.Length < required)
                    return;

                GCHandle handle = GCHandle.Alloc(savedArray, GCHandleType.Pinned);
                try
                {
                    // Use IntPtr and IntPtr.Add to avoid 64-bit to 32-bit overflow
                    IntPtr scan0 = handle.AddrOfPinnedObject();
                    // Move to the last row (bitmap is bottom-up)
                    scan0 = IntPtr.Add(scan0, checked((h - 1) * stride));

                    Bitmap b = new Bitmap(w, h, -stride, PixelFormat.Format24bppRgb, scan0);

                    savedArray = null;
                    Image old = pic400.Image;
                    pic400.Image = b;
                    if (old != null)
                        old.Dispose();

                    /*======================save image====================*/
                    LuuImage("\\x400_", 2);
                    p400 = 0;
                    /*======================end save image====================*/
                }
                finally
                {
                    if (handle.IsAllocated)
                        handle.Free();
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(this, "Could not grab picture\r\n" + ee.Message, "DS.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
        public void ReloadImage(string urlTemp, string urlSer)
        {
            string urlLocal1 = "";
            string urlServ1 = "";
            string[] words = txtsobn.Text.Split(new string[] { "*" }, StringSplitOptions.None);
            string sobn = (words.Length > 1) ? words[0] + "_" + words[1] : txtsobn.Text;
            DataTable dtPL = GetThongTinSearchBUS.SearchPhanLoaiDV(DVuCode, conpk);
            int NhomPL = (dtPL.Rows.Count > 0) ? int.Parse(dtPL.Rows[0]["IDLoai"].ToString()) : 0;
            if (NhomPL == 1 && isCl == 1)
            {
                urlLocal1 = urlTemp + "x100_" + txtSoTieuBan.Text + "_" + isCl.ToString() + ".jpg";
                urlServ1 = urlSer + "x100_" + txtSoTieuBan.Text + "_" + isCl.ToString() + ".jpg";
            }
            else
            {
                urlLocal1 = urlTemp + "x100_" + txtSoTieuBan.Text + ".jpg";
                urlServ1 = urlSer + "x100_" + txtSoTieuBan.Text + ".jpg";
            }
            if (File.Exists(urlLocal1)) LoadHinh(pic100, urlLocal1);
            else if (File.Exists(urlServ1)) LoadHinh(pic100, urlServ1);
            else { ClearHinh(1); bmHinh1 = null; pic100.Image = null; }
            string urlLocal2 = "";
            string urlServ2 = "";
            if (NhomPL == 1 && isCl == 1)
            {
                urlLocal2 = urlTemp + "\\x400_" + txtSoTieuBan.Text + "_" + isCl.ToString() + ".jpg";
                urlServ2 = urlSer + "\\x400_" + txtSoTieuBan.Text + "_" + isCl.ToString() + ".jpg";
            }
            else
            {
                urlLocal2 = urlTemp + "x400_" + txtSoTieuBan.Text + ".jpg";
                urlServ2 = urlSer + "\\x400_" + txtSoTieuBan.Text + ".jpg";
            }
            if (File.Exists(urlLocal2)) LoadHinh(pic400, urlLocal2);
            else if (File.Exists(urlServ2)) LoadHinh(pic400, urlServ2);
            else { ClearHinh(2); bmHinh2 = null; pic400.Image = null; }
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            _seq.Next();    
            btngo_Click(sender, e);
        }
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            _seq.Previous();
            btngo_Click(sender, e);
        }
        private void txtSoTieuBan_Validating(object sender, CancelEventArgs e) { txtSoTieuBan.Text = txtSoTieuBan.Text.ToUpper(); }
        private void txtSoTieuBan_Validated(object sender, EventArgs e) { btngo_Click(sender, e); }

        void ResizeVideoWindow()
        {
            if (videoWin != null)
            {
                Rectangle rc = videoPanel.ClientRectangle;
                videoWin.SetWindowPosition(0, 0, rc.Right, rc.Bottom);
            }
        }
    }
}