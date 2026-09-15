using BUS;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class FrmChupHinhToupCam : XtraForm
    {
        private Toupcam camera;
        private readonly List<Toupcam.DeviceV2> cameraDevices = new List<Toupcam.DeviceV2>();
        private bool isConnected;

        private Bitmap bmp_;
        private readonly object bmp_lock_ = new object();
        private const int PreviewThrottleMs_ = 33;
        private int lastInvalidateTick_ = 0;

        private readonly AutoResetEvent frameArrived_ = new AutoResetEvent(false);
        private readonly AutoResetEvent stillWait_ = new AutoResetEvent(false);
        private readonly object stillLock_ = new object();
        private Bitmap lastStillBmp_;

        private string pathTemp = string.Empty;
        public string sThuGoc = string.Empty;
        private Bitmap bmHinh1;
        private Bitmap bmHinh2;
        public string sotieuban = string.Empty;
        public string DVuCode = string.Empty;
        public string sophieu = string.Empty;
        public int isCl = 0;
        private int flag = 0;
        private readonly int[] isImg = new int[4] { 0, 0, 0, 0 };
        public static string _strConnectPK;
        private System.Data.SqlClient.SqlConnection conpk;
        private string UrlSave = string.Empty;

        private enum AnnotationMode { None, Rectangle, Circle, Line, Arrow, Move, Text, Number, Delete }
        private AnnotationMode currentAnnotationMode = AnnotationMode.None;
        private bool isDrawing;
        private bool isMoving;
        private Point _currentStartPoint;
        private Point _currentEndPoint;
        private Point lastMousePosition;
        private int currentNumber = 1;
        private bool isResizing;
        private int activeHandleIndex = -1;

        private readonly List<AnnotationShape> annotations = new List<AnnotationShape>();
        private AnnotationShape selectedShape;
        private AnnotationShape movingShape;
        private readonly Font annotationFont = new Font("Arial", 12, FontStyle.Bold);
        private readonly Brush annotationBrush = new SolidBrush(Color.Red);
        private readonly Pen annotationPen = new Pen(Color.Red, 2);
        private Rectangle lastDisplayRect_ = Rectangle.Empty;
        private Color currentStrokeColor = Color.Red;
        private int currentStrokeWidth = 2;
        private ContextMenuStrip annotationMenu;

        private struct ImageAdjustments
        {
            public int Saturation;
            public int Brightness;
            public int Contrast;
            public int Gamma;
        }
        private ImageAdjustments imgAdj_ = new ImageAdjustments
        {
            Saturation = 128,
            Brightness = 0,
            Contrast = 0,
            Gamma = 100
        };

        public abstract class AnnotationShape
        {
            public Rectangle Bounds { get; set; }
            public Color Color { get; set; } = Color.Red;
            public int LineWidth { get; set; } = 2;
            public bool IsSelected { get; set; }
            public abstract void Draw(Graphics g, Pen pen, Brush brush, Font font);
            public abstract bool Contains(Point point);
            public abstract void Move(int deltaX, int deltaY);
        }
        public class RectangleShape : AnnotationShape
        {
            public override void Draw(Graphics g, Pen pen, Brush brush, Font font)
            {
                using (var p = new Pen(Color, LineWidth))
                {
                    if (IsSelected)
                    {
                        p.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    }
                    g.DrawRectangle(p, Bounds);
                }
            }
            public override bool Contains(Point point)
            {
                return Bounds.Contains(point);
            }
            public override void Move(int dx, int dy)
            {
                Bounds = new Rectangle(Bounds.X + dx, Bounds.Y + dy, Bounds.Width, Bounds.Height);
            }
        }
        public class CircleShape : AnnotationShape
        {
            public override void Draw(Graphics g, Pen pen, Brush brush, Font font)
            {
                using (var p = new Pen(Color, LineWidth))
                {
                    if (IsSelected)
                    {
                        p.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    }
                    g.DrawEllipse(p, Bounds);
                }
            }
            public override bool Contains(Point point)
            {
                int cx = Bounds.X + Bounds.Width / 2;
                int cy = Bounds.Y + Bounds.Height / 2;
                int r = Math.Min(Bounds.Width, Bounds.Height) / 2;
                return Math.Sqrt((point.X - cx) * (point.X - cx) + (point.Y - cy) * (point.Y - cy)) <= r;
            }
            public override void Move(int dx, int dy)
            {
                Bounds = new Rectangle(Bounds.X + dx, Bounds.Y + dy, Bounds.Width, Bounds.Height);
            }
        }
        public class LineShape : AnnotationShape
        {
            public Point StartPoint { get; set; }
            public Point EndPoint { get; set; }
            public override void Draw(Graphics g, Pen pen, Brush brush, Font font)
            {
                using (var p = new Pen(Color, LineWidth))
                {
                    if (IsSelected)
                    {
                        p.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    }
                    g.DrawLine(p, StartPoint, EndPoint);
                }
            }
            public override bool Contains(Point point)
            {
                double A = point.X - StartPoint.X;
                double B = point.Y - StartPoint.Y;
                double C = EndPoint.X - StartPoint.X;
                double D = EndPoint.Y - StartPoint.Y;
                double dot = A * C + B * D;
                double lenSq = C * C + D * D;
                if (lenSq == 0)
                {
                    return Math.Sqrt(A * A + B * B) <= 5;
                }
                double param = dot / lenSq;
                double xx;
                double yy;
                if (param < 0)
                {
                    xx = StartPoint.X;
                    yy = StartPoint.Y;
                }
                else if (param > 1)
                {
                    xx = EndPoint.X;
                    yy = EndPoint.Y;
                }
                else
                {
                    xx = StartPoint.X + param * C;
                    yy = StartPoint.Y + param * D;
                }
                double dx = point.X - xx;
                double dy = point.Y - yy;
                return Math.Sqrt(dx * dx + dy * dy) <= 5;
            }
            public override void Move(int dx, int dy)
            {
                StartPoint = new Point(StartPoint.X + dx, StartPoint.Y + dy);
                EndPoint = new Point(EndPoint.X + dx, EndPoint.Y + dy);
                Bounds = new Rectangle(
                    Math.Min(StartPoint.X, EndPoint.X),
                    Math.Min(StartPoint.Y, EndPoint.Y),
                    Math.Abs(EndPoint.X - StartPoint.X),
                    Math.Abs(EndPoint.Y - StartPoint.Y)
                );
            }
        }
        public class ArrowShape : AnnotationShape
        {
            public Point StartPoint { get; set; }
            public Point EndPoint { get; set; }
            public override void Draw(Graphics g, Pen pen, Brush brush, Font font)
            {
                using (var p = new Pen(Color, LineWidth))
                {
                    if (IsSelected)
                    {
                        p.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    }
                    g.DrawLine(p, StartPoint, EndPoint);
                    double angle = Math.Atan2(EndPoint.Y - StartPoint.Y, EndPoint.X - StartPoint.X);
                    double len = 15;
                    double ang = Math.PI / 6;
                    var a1 = new Point((int)(EndPoint.X - len * Math.Cos(angle - ang)), (int)(EndPoint.Y - len * Math.Sin(angle - ang)));
                    var a2 = new Point((int)(EndPoint.X - len * Math.Cos(angle + ang)), (int)(EndPoint.Y - len * Math.Sin(angle + ang)));
                    g.DrawLine(p, EndPoint, a1);
                    g.DrawLine(p, EndPoint, a2);
                }
            }
            public override bool Contains(Point point)
            {
                double A = point.X - StartPoint.X;
                double B = point.Y - StartPoint.Y;
                double C = EndPoint.X - StartPoint.X;
                double D = EndPoint.Y - StartPoint.Y;
                double dot = A * C + B * D;
                double lenSq = C * C + D * D;
                if (lenSq == 0)
                {
                    return Math.Sqrt(A * A + B * B) <= 5;
                }
                double param = dot / lenSq;
                double xx;
                double yy;
                if (param < 0)
                {
                    xx = StartPoint.X;
                    yy = StartPoint.Y;
                }
                else if (param > 1)
                {
                    xx = EndPoint.X;
                    yy = EndPoint.Y;
                }
                else
                {
                    xx = StartPoint.X + param * C;
                    yy = StartPoint.Y + param * D;
                }
                double dx = point.X - xx;
                double dy = point.Y - yy;
                return Math.Sqrt(dx * dx + dy * dy) <= 5;
            }
            public override void Move(int dx, int dy)
            {
                StartPoint = new Point(StartPoint.X + dx, StartPoint.Y + dy);
                EndPoint = new Point(EndPoint.X + dx, EndPoint.Y + dy);
                Bounds = new Rectangle(
                    Math.Min(StartPoint.X, EndPoint.X),
                    Math.Min(StartPoint.Y, EndPoint.Y),
                    Math.Abs(EndPoint.X - StartPoint.X),
                    Math.Abs(EndPoint.Y - StartPoint.Y)
                );
            }
        }
        public class TextShape : AnnotationShape
        {
            public string Text { get; set; } = string.Empty;
            public Point Position { get; set; }
            public float Scale { get; set; } = 1f;
            public override void Draw(Graphics g, Pen pen, Brush brush, Font font)
            {
                using (var b = new SolidBrush(Color))
                using (var f = new Font(font.FontFamily, Math.Max(1f, font.Size * Scale), font.Style, GraphicsUnit.Pixel))
                {
                    if (IsSelected)
                    {
                        var sz = g.MeasureString(Text, f);
                        var rc = new Rectangle(Position.X - 2, Position.Y - 2, (int)sz.Width + 4, (int)sz.Height + 4);
                        using (var sp = new Pen(Color.Blue, 1))
                        {
                            sp.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                            g.DrawRectangle(sp, rc);
                        }
                        Bounds = rc;
                    }
                    g.DrawString(Text, f, b, Position);
                }
            }
            public override bool Contains(Point point)
            {
                using (var bmp = new Bitmap(1, 1))
                using (var g = Graphics.FromImage(bmp))
                using (var f = new Font("Arial", 12 * Scale, FontStyle.Bold, GraphicsUnit.Pixel))
                {
                    var sz = g.MeasureString(Text, f);
                    return new Rectangle(Position.X, Position.Y, (int)sz.Width, (int)sz.Height).Contains(point);
                }
            }
            public override void Move(int dx, int dy)
            {
                Position = new Point(Position.X + dx, Position.Y + dy);
            }
        }
        public class NumberShape : AnnotationShape
        {
            public int Number { get; set; }
            public Point Position { get; set; }
            public float Scale { get; set; } = 1f;
            public override void Draw(Graphics g, Pen pen, Brush brush, Font font)
            {
                using (var nb = new SolidBrush(Color))
                using (var f = new Font(font.FontFamily, Math.Max(1f, font.Size * Scale), font.Style, GraphicsUnit.Pixel))
                using (var bg = new SolidBrush(Color.FromArgb(180, Color.Black)))
                {
                    string t = Number.ToString();
                    var sz = g.MeasureString(t, f);
                    var rc = new Rectangle(Position.X - (int)(sz.Width / 2) - 5, Position.Y - (int)(sz.Height / 2) - 5, (int)sz.Width + 10, (int)sz.Height + 10);
                    if (IsSelected)
                    {
                        using (var sp = new Pen(Color.Blue, 2))
                        {
                            sp.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                            g.DrawEllipse(sp, rc);
                        }
                    }
                    g.FillEllipse(bg, rc);
                    var tp = new Point(Position.X - (int)(sz.Width / 2), Position.Y - (int)(sz.Height / 2));
                    g.DrawString(t, f, nb, tp);
                    Bounds = rc;
                }
            }
            public override bool Contains(Point point)
            {
                using (var bmp = new Bitmap(1, 1))
                using (var g = Graphics.FromImage(bmp))
                using (var f = new Font("Arial", 12 * Scale, FontStyle.Bold, GraphicsUnit.Pixel))
                {
                    var sz = g.MeasureString(Number.ToString(), f);
                    var rc = new Rectangle(Position.X - (int)(sz.Width / 2) - 5, Position.Y - (int)(sz.Height / 2) - 5, (int)sz.Width + 10, (int)sz.Height + 10);
                    int cx = rc.X + rc.Width / 2;
                    int cy = rc.Y + rc.Height / 2;
                    int r = Math.Min(rc.Width, rc.Height) / 2;
                    return Math.Sqrt((point.X - cx) * (point.X - cx) + (point.Y - cy) * (point.Y - cy)) <= r;
                }
            }
            public override void Move(int dx, int dy)
            {
                Position = new Point(Position.X + dx, Position.Y + dy);
            }
        }

        public FrmChupHinhToupCam()
        {
            InitializeComponent();
            this.FormClosing += FrmChupHinhToupCam_FormClosing;
        }
        public FrmChupHinhToupCam(string _SoTieuBan) : this()
        {
            sotieuban = _SoTieuBan;
        }

        private void FrmChupHinhToupCam_Load(object sender, EventArgs e)
        {
            try
            {
                txtsohs.Text = string.Empty;
                txtsobn.Text = string.Empty;
                txtdiachi.Text = string.Empty;
                txtGioi.Text = string.Empty;
                txtHoTen.Text = string.Empty;
                txttendv.Text = string.Empty;
                txtTuoi.Text = string.Empty;
                txtSoTieuBan.Text = sotieuban;
                CnPKham();
                getPathStrHinh(conpk);
                pathTemp = Path.Combine(Application.StartupPath, "PictureTemp");
                if (!Directory.Exists(pathTemp))
                {
                    Directory.CreateDirectory(pathTemp);
                }
                txtSoTieuBan.Enabled = isCl != 1;
                btnNext.Visible = isCl != 1;
                btnPrevious.Visible = isCl != 1;
                btngo.Visible = isCl != 1;
                InitializeAnnotationSystem();
                EnableDoubleBuffer(pictureBox1, true);
                if (spinNumber != null)
                {
                    spinNumber.Value = 1;
                    spinNumber.Properties.MinValue = 1;
                    spinNumber.Properties.MaxValue = 999;
                }
                RefreshCameraList();
                UpdateAnnotationButtonsEnabled(false);
                currentAnnotationMode = AnnotationMode.None;
                UpdateAnnotationButtons();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khởi tạo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeAnnotationSystem()
        {
            if (pictureBox1 == null)
            {
                return;
            }
            pictureBox1.Paint -= pictureBox1_Paint;
            pictureBox1.Paint += pictureBox1_Paint;
            pictureBox1.SizeChanged += (s, e) =>
            {
                try
                {
                    pictureBox1.Invalidate();
                }
                catch
                {
                }
            };
            pictureBox1.MouseDown -= pictureBox1_MouseDown;
            pictureBox1.MouseDown += pictureBox1_MouseDown;
            pictureBox1.MouseMove -= pictureBox1_MouseMove;
            pictureBox1.MouseMove += pictureBox1_MouseMove;
            pictureBox1.MouseUp -= pictureBox1_MouseUp;
            pictureBox1.MouseUp += pictureBox1_MouseUp;
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Image = null;
            lastDisplayRect_ = Rectangle.Empty;
            BuildAnnotationContextMenu();
            pictureBox1.ContextMenuStrip = annotationMenu;
        }

        private void BuildAnnotationContextMenu()
        {
            annotationMenu?.Dispose();
            annotationMenu = new ContextMenuStrip();
            var miColor = new ToolStripMenuItem("Chọn màu...");
            miColor.Click += (s, e) =>
            {
                using (var dlg = new ColorDialog())
                {
                    dlg.Color = currentStrokeColor;
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        currentStrokeColor = dlg.Color;
                        if (selectedShape != null)
                        {
                            selectedShape.Color = currentStrokeColor;
                            pictureBox1.Invalidate();
                        }
                    }
                }
            };
            var miWidth = new ToolStripMenuItem("Độ rộng");
            int[] widths = new[] { 1, 2, 3, 4, 5, 6, 8, 10 };
            foreach (var w in widths)
            {
                var item = new ToolStripMenuItem(w.ToString()) { Tag = w, Checked = (w == currentStrokeWidth) };
                item.Click += (s, e) =>
                {
                    foreach (ToolStripMenuItem x in miWidth.DropDownItems)
                    {
                        x.Checked = false;
                    }
                    var it = (ToolStripMenuItem)s;
                    it.Checked = true;
                    currentStrokeWidth = (int)it.Tag;
                    if (selectedShape != null)
                    {
                        selectedShape.LineWidth = currentStrokeWidth;
                        pictureBox1.Invalidate();
                    }
                };
                miWidth.DropDownItems.Add(item);
            }
            var miApplySelected = new ToolStripMenuItem("Áp dụng cho hình đang chọn");
            miApplySelected.Click += (s, e) =>
            {
                if (selectedShape != null)
                {
                    selectedShape.Color = currentStrokeColor;
                    selectedShape.LineWidth = currentStrokeWidth;
                    pictureBox1.Invalidate();
                }
            };
            var miImageSettings = new ToolStripMenuItem("Cài đặt hình ảnh...");
            miImageSettings.Click += (s, e) => ShowImageSettingsDialog();
            annotationMenu.Items.Add(miColor);
            annotationMenu.Items.Add(miWidth);
            annotationMenu.Items.Add(new ToolStripSeparator());
            annotationMenu.Items.Add(miApplySelected);
            annotationMenu.Items.Add(new ToolStripSeparator());
            annotationMenu.Items.Add(miImageSettings);
        }

        private void ShowImageSettingsDialog()
        {
            using (var f = new Form())
            using (var lblSat = new Label())
            using (var tbSat = new TrackBar())
            using (var lblBri = new Label())
            using (var tbBri = new TrackBar())
            using (var lblCon = new Label())
            using (var tbCon = new TrackBar())
            using (var lblGam = new Label())
            using (var tbGam = new TrackBar())
            using (var btnOk = new Button())
            using (var btnCancel = new Button())
            {
                f.Text = "Cài đặt hình ảnh";
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.StartPosition = FormStartPosition.CenterParent;
                f.MinimizeBox = false;
                f.MaximizeBox = false;
                f.ClientSize = new Size(400, 280);
                int xLabel = 10;
                int xBar = 120;
                int y = 15;
                int dy = 55;
                int wBar = 240;
                lblSat.Text = "Saturation";
                lblSat.SetBounds(xLabel, y, 100, 20);
                tbSat.SetBounds(xBar, y - 5, wBar, 40);
                tbSat.TickFrequency = 16;
                y += dy;
                lblBri.Text = "Brightness";
                lblBri.SetBounds(xLabel, y, 100, 20);
                tbBri.SetBounds(xBar, y - 5, wBar, 40);
                tbBri.TickFrequency = 16;
                y += dy;
                lblCon.Text = "Contrast";
                lblCon.SetBounds(xLabel, y, 100, 20);
                tbCon.SetBounds(xBar, y - 5, wBar, 40);
                tbCon.TickFrequency = 16;
                y += dy;
                lblGam.Text = "Gamma";
                lblGam.SetBounds(xLabel, y, 100, 20);
                tbGam.SetBounds(xBar, y - 5, wBar, 40);
                tbGam.TickFrequency = 10;
                y += dy;
                btnOk.Text = "OK";
                btnOk.SetBounds(190, y, 80, 28);
                btnCancel.Text = "Hủy";
                btnCancel.SetBounds(280, y, 80, 28);
                f.Controls.AddRange(new Control[] { lblSat, tbSat, lblBri, tbBri, lblCon, tbCon, lblGam, tbGam, btnOk, btnCancel });
                try
                {
                    tbSat.Minimum = Toupcam.SATURATION_MIN;
                    tbSat.Maximum = Toupcam.SATURATION_MAX;
                }
                catch
                {
                    tbSat.Minimum = 0;
                    tbSat.Maximum = 255;
                }
                try
                {
                    tbBri.Minimum = Toupcam.BRIGHTNESS_MIN;
                    tbBri.Maximum = Toupcam.BRIGHTNESS_MAX;
                }
                catch
                {
                    tbBri.Minimum = -64;
                    tbBri.Maximum = 64;
                }
                try
                {
                    tbCon.Minimum = Toupcam.CONTRAST_MIN;
                    tbCon.Maximum = Toupcam.CONTRAST_MAX;
                }
                catch
                {
                    tbCon.Minimum = -100;
                    tbCon.Maximum = 100;
                }
                try
                {
                    tbGam.Minimum = Toupcam.GAMMA_MIN;
                    tbGam.Maximum = Toupcam.GAMMA_MAX;
                }
                catch
                {
                    tbGam.Minimum = 20;
                    tbGam.Maximum = 180;
                }
                tbSat.Value = Clamp(imgAdj_.Saturation, tbSat.Minimum, tbSat.Maximum);
                tbBri.Value = Clamp(imgAdj_.Brightness, tbBri.Minimum, tbBri.Maximum);
                tbCon.Value = Clamp(imgAdj_.Contrast, tbCon.Minimum, tbCon.Maximum);
                tbGam.Value = Clamp(imgAdj_.Gamma, tbGam.Minimum, tbGam.Maximum);
                btnOk.DialogResult = DialogResult.OK;
                btnCancel.DialogResult = DialogResult.Cancel;
                f.AcceptButton = btnOk;
                f.CancelButton = btnCancel;
                EventHandler applyLive = (s, e) =>
                {
                    imgAdj_.Saturation = tbSat.Value;
                    imgAdj_.Brightness = tbBri.Value;
                    imgAdj_.Contrast = tbCon.Value;
                    imgAdj_.Gamma = tbGam.Value;
                    ApplyImageAdjustmentsToCamera();
                };
                tbSat.Scroll += applyLive;
                tbBri.Scroll += applyLive;
                tbCon.Scroll += applyLive;
                tbGam.Scroll += applyLive;
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    imgAdj_.Saturation = tbSat.Value;
                    imgAdj_.Brightness = tbBri.Value;
                    imgAdj_.Contrast = tbCon.Value;
                    imgAdj_.Gamma = tbGam.Value;
                    ApplyImageAdjustmentsToCamera();
                }
            }
        }

        private void ApplyImageAdjustmentsToCamera()
        {
            if (camera == null || !isConnected)
            {
                return;
            }
            try
            {
                camera.put_Saturation(Clamp(imgAdj_.Saturation, Toupcam.SATURATION_MIN, Toupcam.SATURATION_MAX));
            }
            catch
            {
            }
            try
            {
                camera.put_Brightness(Clamp(imgAdj_.Brightness, Toupcam.BRIGHTNESS_MIN, Toupcam.BRIGHTNESS_MAX));
            }
            catch
            {
            }
            try
            {
                camera.put_Contrast(Clamp(imgAdj_.Contrast, Toupcam.CONTRAST_MIN, Toupcam.CONTRAST_MAX));
            }
            catch
            {
            }
            try
            {
                camera.put_Gamma(Clamp(imgAdj_.Gamma, Toupcam.GAMMA_MIN, Toupcam.GAMMA_MAX));
            }
            catch
            {
            }
        }

        private static int Clamp(int v, int min, int max)
        {
            if (v < min)
            {
                return min;
            }
            if (v > max)
            {
                return max;
            }
            return v;
        }

        private void RefreshCameraList()
        {
            try
            {
                cboCamera.Properties.Items.Clear();
                cameraDevices.Clear();
                var devs = Toupcam.EnumV2();
                if (devs != null)
                {
                    foreach (var d in devs)
                    {
                        cameraDevices.Add(d);
                        cboCamera.Properties.Items.Add(d.displayname);
                    }
                    if (cboCamera.Properties.Items.Count > 0)
                    {
                        cboCamera.SelectedIndex = 0;
                    }
                }
                UpdateCameraButtons();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi tìm camera: {ex.Message}");
            }
        }
        private void UpdateCameraButtons()
        {
            btnConnectCamera.Text = isConnected ? "Ngắt Kết Nối" : "Kết Nối";
            cboCamera.Enabled = !isConnected;
            btnRefreshCameras.Enabled = !isConnected;
            btnConnectCamera.Enabled = true;
            btnChupHinh.Enabled = isConnected;
            btnChupHinhX400.Enabled = isConnected;
            UpdateAnnotationButtonsEnabled(isConnected);
        }
        private void UpdateAnnotationButtonsEnabled(bool enabled)
        {
            string[] names = { "btnNone", "btnRectangle", "btnRetangle", "btnCircle", "btnCicle", "btnLine", "btnArrow", "btnMove", "btnText", "btnNumber", "btnDelete", "btnDeleteAll" };
            foreach (var n in names)
            {
                if (this.Controls.Find(n, true).FirstOrDefault() is SimpleButton b)
                {
                    b.Enabled = enabled;
                }
            }
        }
        private void UpdateAnnotationButtons()
        {
            string[] names = { "btnNone", "btnRetangle", "btnRectangle", "btnCicle", "btnCircle", "btnLine", "btnArrow", "btnMove", "btnText", "btnNumber", "btnDelete" };
            foreach (var n in names)
            {
                if (this.Controls.Find(n, true).FirstOrDefault() is SimpleButton b)
                {
                    b.Appearance.BackColor = SystemColors.Control;
                    b.Appearance.Options.UseBackColor = false;
                }
            }
            SimpleButton active = null;
            switch (currentAnnotationMode)
            {
                case AnnotationMode.None:
                    active = this.Controls.Find("btnNone", true).FirstOrDefault() as SimpleButton;
                    break;
                case AnnotationMode.Rectangle:
                    active = (this.Controls.Find("btnRetangle", true).FirstOrDefault() as SimpleButton) ?? (this.Controls.Find("btnRectangle", true).FirstOrDefault() as SimpleButton);
                    break;
                case AnnotationMode.Circle:
                    active = (this.Controls.Find("btnCicle", true).FirstOrDefault() as SimpleButton) ?? (this.Controls.Find("btnCircle", true).FirstOrDefault() as SimpleButton);
                    break;
                case AnnotationMode.Line:
                    active = this.Controls.Find("btnLine", true).FirstOrDefault() as SimpleButton;
                    break;
                case AnnotationMode.Arrow:
                    active = this.Controls.Find("btnArrow", true).FirstOrDefault() as SimpleButton;
                    break;
                case AnnotationMode.Move:
                    active = this.Controls.Find("btnMove", true).FirstOrDefault() as SimpleButton;
                    break;
                case AnnotationMode.Text:
                    active = this.Controls.Find("btnText", true).FirstOrDefault() as SimpleButton;
                    break;
                case AnnotationMode.Number:
                    active = this.Controls.Find("btnNumber", true).FirstOrDefault() as SimpleButton;
                    break;
                case AnnotationMode.Delete:
                    active = this.Controls.Find("btnDelete", true).FirstOrDefault() as SimpleButton;
                    break;
            }
            if (active != null)
            {
                active.Appearance.BackColor = Color.LightBlue;
                active.Appearance.Options.UseBackColor = true;
            }
            switch (currentAnnotationMode)
            {
                case AnnotationMode.None:
                    if (pictureBox1 != null)
                    {
                        pictureBox1.Cursor = Cursors.Default;
                    }
                    break;
                case AnnotationMode.Rectangle:
                case AnnotationMode.Circle:
                case AnnotationMode.Line:
                case AnnotationMode.Arrow:
                    if (pictureBox1 != null)
                    {
                        pictureBox1.Cursor = Cursors.Cross;
                    }
                    break;
                case AnnotationMode.Move:
                    if (pictureBox1 != null)
                    {
                        pictureBox1.Cursor = Cursors.SizeAll;
                    }
                    break;
                case AnnotationMode.Text:
                case AnnotationMode.Number:
                    if (pictureBox1 != null)
                    {
                        pictureBox1.Cursor = Cursors.IBeam;
                    }
                    break;
                case AnnotationMode.Delete:
                    if (pictureBox1 != null)
                    {
                        pictureBox1.Cursor = Cursors.No;
                    }
                    break;
            }
        }

        private void ClearAllSelections()
        {
            foreach (var s in annotations)
            {
                s.IsSelected = false;
            }
            selectedShape = null;
        }

        private const int HandleSize = 8;
        private List<Rectangle> GetHandleRects(AnnotationShape s)
        {
            var list = new List<Rectangle>();
            if (s == null)
            {
                return list;
            }
            if (s is RectangleShape || s is CircleShape)
            {
                var r = s.Bounds;
                if (r.Width <= 0 || r.Height <= 0)
                {
                    return list;
                }
                var pts = new[]
                {
                    new Point(r.Left, r.Top),
                    new Point(r.Right, r.Top),
                    new Point(r.Right, r.Bottom),
                    new Point(r.Left, r.Bottom),
                    new Point(r.Left + r.Width / 2, r.Top),
                    new Point(r.Right, r.Top + r.Height / 2),
                    new Point(r.Left + r.Width / 2, r.Bottom),
                    new Point(r.Left, r.Top + r.Height / 2)
                };
                foreach (var pt in pts)
                {
                    list.Add(new Rectangle(pt.X - HandleSize / 2, pt.Y - HandleSize / 2, HandleSize, HandleSize));
                }
            }
            else if (s is LineShape ls)
            {
                var pts = new[] { ls.StartPoint, ls.EndPoint };
                foreach (var pt in pts)
                {
                    list.Add(new Rectangle(pt.X - HandleSize / 2, pt.Y - HandleSize / 2, HandleSize, HandleSize));
                }
            }
            else if (s is ArrowShape ar)
            {
                var pts = new[] { ar.StartPoint, ar.EndPoint };
                foreach (var pt in pts)
                {
                    list.Add(new Rectangle(pt.X - HandleSize / 2, pt.Y - HandleSize / 2, HandleSize, HandleSize));
                }
            }
            else if (s is TextShape ts)
            {
                using (var bmp = new Bitmap(1, 1))
                using (var g = Graphics.FromImage(bmp))
                using (var f = new Font(annotationFont.FontFamily, Math.Max(1f, annotationFont.Size * ts.Scale), annotationFont.Style, GraphicsUnit.Pixel))
                {
                    var sz = g.MeasureString(ts.Text ?? string.Empty, f);
                    var br = new Point(ts.Position.X + (int)sz.Width, ts.Position.Y + (int)sz.Height);
                    list.Add(new Rectangle(br.X - HandleSize / 2, br.Y - HandleSize / 2, HandleSize, HandleSize));
                }
            }
            else if (s is NumberShape ns)
            {
                using (var bmp = new Bitmap(1, 1))
                using (var g = Graphics.FromImage(bmp))
                using (var f = new Font(annotationFont.FontFamily, Math.Max(1f, annotationFont.Size * ns.Scale), annotationFont.Style, GraphicsUnit.Pixel))
                {
                    string t = ns.Number.ToString();
                    var sz = g.MeasureString(t, f);
                    var br = new Point(ns.Position.X + (int)(sz.Width / 2) + 5, ns.Position.Y + (int)(sz.Height / 2) + 5);
                    list.Add(new Rectangle(br.X - HandleSize / 2, br.Y - HandleSize / 2, HandleSize, HandleSize));
                }
            }
            return list;
        }
        private int HitTestHandle(AnnotationShape s, Point p)
        {
            var list = GetHandleRects(s);
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Contains(p))
                {
                    return i;
                }
            }
            return -1;
        }
        private void ResizeShape(AnnotationShape s, int handleIndex, Point newPos)
        {
            if (s is RectangleShape || s is CircleShape)
            {
                var r = s.Bounds;
                switch (handleIndex)
                {
                    case 0:
                        r = Rectangle.FromLTRB(newPos.X, newPos.Y, r.Right, r.Bottom);
                        break;
                    case 1:
                        r = Rectangle.FromLTRB(r.Left, newPos.Y, newPos.X, r.Bottom);
                        break;
                    case 2:
                        r = Rectangle.FromLTRB(r.Left, r.Top, newPos.X, newPos.Y);
                        break;
                    case 3:
                        r = Rectangle.FromLTRB(newPos.X, r.Top, r.Right, newPos.Y);
                        break;
                    case 4:
                        r = Rectangle.FromLTRB(r.Left, newPos.Y, r.Right, r.Bottom);
                        break;
                    case 5:
                        r = Rectangle.FromLTRB(r.Left, r.Top, newPos.X, r.Bottom);
                        break;
                    case 6:
                        r = Rectangle.FromLTRB(r.Left, r.Top, r.Right, newPos.Y);
                        break;
                    case 7:
                        r = Rectangle.FromLTRB(newPos.X, r.Top, r.Right, r.Bottom);
                        break;
                }
                int x1 = Math.Min(r.Left, r.Right);
                int x2 = Math.Max(r.Left, r.Right);
                int y1 = Math.Min(r.Top, r.Bottom);
                int y2 = Math.Max(r.Top, r.Bottom);
                s.Bounds = Rectangle.FromLTRB(x1, y1, x2, y2);
            }
            else if (s is LineShape ls)
            {
                if (handleIndex == 0)
                {
                    ls.StartPoint = newPos;
                }
                else
                {
                    ls.EndPoint = newPos;
                }
                ls.Bounds = new Rectangle(
                    Math.Min(ls.StartPoint.X, ls.EndPoint.X),
                    Math.Min(ls.StartPoint.Y, ls.EndPoint.Y),
                    Math.Abs(ls.EndPoint.X - ls.StartPoint.X),
                    Math.Abs(ls.EndPoint.Y - ls.StartPoint.Y)
                );
            }
            else if (s is ArrowShape ar)
            {
                if (handleIndex == 0)
                {
                    ar.StartPoint = newPos;
                }
                else
                {
                    ar.EndPoint = newPos;
                }
                ar.Bounds = new Rectangle(
                    Math.Min(ar.StartPoint.X, ar.EndPoint.X),
                    Math.Min(ar.StartPoint.Y, ar.EndPoint.Y),
                    Math.Abs(ar.EndPoint.X - ar.StartPoint.X),
                    Math.Abs(ar.EndPoint.Y - ar.StartPoint.Y)
                );
            }
            else if (s is TextShape ts)
            {
                using (var bmp = new Bitmap(1, 1))
                using (var g = Graphics.FromImage(bmp))
                using (var fBase = new Font(annotationFont.FontFamily, annotationFont.Size, annotationFont.Style, GraphicsUnit.Pixel))
                {
                    var baseSz = g.MeasureString(ts.Text ?? string.Empty, fBase);
                    float newW = Math.Max(1f, newPos.X - ts.Position.X);
                    float scale = newW / Math.Max(1f, baseSz.Width);
                    ts.Scale = Math.Max(0.2f, Math.Min(10f, scale));
                }
            }
            else if (s is NumberShape ns)
            {
                using (var bmp = new Bitmap(1, 1))
                using (var g = Graphics.FromImage(bmp))
                using (var fBase = new Font(annotationFont.FontFamily, annotationFont.Size, annotationFont.Style, GraphicsUnit.Pixel))
                {
                    string t = ns.Number.ToString();
                    var baseSz = g.MeasureString(t, fBase);
                    float dx = Math.Abs(newPos.X - ns.Position.X);
                    float dy = Math.Abs(newPos.Y - ns.Position.Y);
                    float targetW = 2f * Math.Max(dx, dy);
                    float baseW = baseSz.Width + 10f;
                    float scale = targetW / Math.Max(1f, baseW);
                    ns.Scale = Math.Max(0.2f, Math.Min(10f, scale));
                }
            }
        }

        private AnnotationShape FindShapeAtPoint(Point p)
        {
            for (int i = annotations.Count - 1; i >= 0; i--)
            {
                var s = annotations[i];
                if (s is LineShape ls && ls.Contains(p))
                {
                    return s;
                }
                if (s is ArrowShape ar && ar.Contains(p))
                {
                    return s;
                }
                if (!(s is LineShape) && !(s is ArrowShape) && s.Contains(p))
                {
                    return s;
                }
            }
            return null;
        }
        private void AddNumberAnnotation(Point location)
        {
            annotations.Add(new NumberShape { Number = currentNumber, Position = location, Color = currentStrokeColor, LineWidth = currentStrokeWidth, Bounds = new Rectangle(location.X - 20, location.Y - 20, 40, 40) });
            currentNumber++;
        }

        private void FrmChupHinhToupCam_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (camera != null)
                {
                    camera.Close();
                    camera = null;
                }
                isConnected = false;
                lock (bmp_lock_)
                {
                    bmp_?.Dispose();
                    bmp_ = null;
                }
                lock (stillLock_)
                {
                    lastStillBmp_?.Dispose();
                    lastStillBmp_ = null;
                }
                try
                {
                    stillWait_?.Set();
                }
                catch
                {
                }
                try
                {
                    frameArrived_?.Set();
                }
                catch
                {
                }
                try
                {
                    stillWait_?.Dispose();
                }
                catch
                {
                }
                try
                {
                    frameArrived_?.Dispose();
                }
                catch
                {
                }
                try
                {
                    annotationPen?.Dispose();
                }
                catch
                {
                }
                try
                {
                    annotationBrush?.Dispose();
                }
                catch
                {
                }
                try
                {
                    annotationFont?.Dispose();
                }
                catch
                {
                }
                try
                {
                    if (conpk != null)
                    {
                        if (conpk.State != System.Data.ConnectionState.Closed)
                        {
                            conpk.Close();
                        }
                        conpk.Dispose();
                        conpk = null;
                    }
                }
                catch
                {
                }
            }
            catch
            {
            }
        }

        private void Camera_EventCallback(Toupcam.eEVENT evt)
        {
            if (evt == Toupcam.eEVENT.EVENT_IMAGE)
            {
                int w;
                int h;
                camera.get_Size(out w, out h);
                if (w <= 0 || h <= 0)
                {
                    return;
                }
                lock (bmp_lock_)
                {
                    if (bmp_ == null || bmp_.Width != w || bmp_.Height != h)
                    {
                        bmp_?.Dispose();
                        bmp_ = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                    }
                    var data = bmp_.LockBits(new Rectangle(0, 0, bmp_.Width, bmp_.Height), ImageLockMode.WriteOnly, bmp_.PixelFormat);
                    uint oW;
                    uint oH;
                    camera.PullImage(data.Scan0, 24, out oW, out oH);
                    bmp_.UnlockBits(data);
                    // Rotate preview by 180 degrees so top-left becomes bottom-right
                    try
                    {
                        bmp_.RotateFlip(RotateFlipType.Rotate180FlipNone);
                    }
                    catch
                    {
                    }
                }
                int now = Environment.TickCount;
                if (now - lastInvalidateTick_ >= PreviewThrottleMs_)
                {
                    lastInvalidateTick_ = now;
                    try
                    {
                        pictureBox1.BeginInvoke((Action)(() =>
                        {
                            pictureBox1.Invalidate();
                        }));
                    }
                    catch
                    {
                    }
                }
                try
                {
                    frameArrived_.Set();
                }
                catch
                {
                }
            }
            else if (evt == Toupcam.eEVENT.EVENT_STILLIMAGE)
            {
                try
                {
                    Toupcam.FrameInfoV4 info = new Toupcam.FrameInfoV4();
                    if (camera.PullImage(IntPtr.Zero, 1, 24, 0, out info))
                    {
                        using (var sbmp = new Bitmap((int)info.v3.width, (int)info.v3.height, PixelFormat.Format24bppRgb))
                        {
                            BitmapData bd = null;
                            bool ok = false;
                            try
                            {
                                bd = sbmp.LockBits(new Rectangle(0, 0, sbmp.Width, sbmp.Height), ImageLockMode.WriteOnly, sbmp.PixelFormat);
                                ok = camera.PullImage(bd.Scan0, 1, 24, bd.Stride, out info);
                            }
                            finally
                            {
                                if (bd != null)
                                {
                                    sbmp.UnlockBits(bd);
                                }
                            }
                            if (ok)
                            {
                                lock (stillLock_)
                                {
                                    lastStillBmp_?.Dispose();
                                    var tmp = (Bitmap)sbmp.Clone();
                                    try
                                    {
                                        // Rotate still image by 180 to match preview orientation
                                        tmp.RotateFlip(RotateFlipType.Rotate180FlipNone);
                                    }
                                    catch
                                    {
                                    }
                                    lastStillBmp_ = tmp;
                                }
                            }
                        }
                    }
                }
                catch
                {
                }
                finally
                {
                    stillWait_.Set();
                }
            }
        }

        private void btnConnectCamera_Click(object sender, EventArgs e)
        {
            if (!isConnected)
            {
                try
                {
                    if (cboCamera.SelectedIndex < 0 || cboCamera.SelectedIndex >= cameraDevices.Count)
                    {
                        XtraMessageBox.Show("Chọn camera.");
                        return;
                    }
                    var dev = cameraDevices[cboCamera.SelectedIndex];
                    camera = Toupcam.Open(dev.id);
                    if (camera == null)
                    {
                        throw new Exception("Không mở được camera");
                    }
                    lock (bmp_lock_)
                    {
                        bmp_?.Dispose();
                        bmp_ = null;
                    }
                    lastInvalidateTick_ = 0;
                    camera.StartPullModeWithCallback(new Toupcam.DelegateEventCallback(Camera_EventCallback));
                    isConnected = true;
                    UpdateCameraButtons();
                    UpdateAnnotationButtonsEnabled(true);
                    ApplyImageAdjustmentsToCamera();
                }
                catch (Exception ex)
                {
                    isConnected = false;
                    try
                    {
                        camera?.Close();
                    }
                    catch
                    {
                    }
                    camera = null;
                    UpdateCameraButtons();
                    XtraMessageBox.Show($"Lỗi kết nối camera: {ex.Message}");
                }
            }
            else
            {
                try
                {
                    camera?.Close();
                    camera = null;
                    isConnected = false;
                    UpdateCameraButtons();
                    UpdateAnnotationButtonsEnabled(false);
                    lock (bmp_lock_)
                    {
                        bmp_?.Dispose();
                        bmp_ = null;
                    }
                    pictureBox1.Invalidate();
                    annotations.Clear();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show($"Lỗi ngắt kết nối: {ex.Message}");
                }
            }
        }
        private void btnRefreshCameras_Click(object sender, EventArgs e)
        {
            RefreshCameraList();
        }

        private void btnChupHinh_Click(object sender, EventArgs e)
        {
            try
            {
                if (camera == null || !isConnected)
                {
                    XtraMessageBox.Show("Camera chưa kết nối.");
                    return;
                }
                uint stillIndex = 0;
                if (camera.StillResolutionNumber > 0)
                {
                    if (stillIndex >= camera.StillResolutionNumber)
                    {
                        stillIndex = camera.StillResolutionNumber - 1;
                    }
                    lock (stillLock_)
                    {
                        lastStillBmp_?.Dispose();
                        lastStillBmp_ = null;
                    }
                    stillWait_.Reset();
                    if (!camera.Snap(stillIndex))
                    {
                        throw new Exception("Không thể chụp ảnh tĩnh");
                    }
                    if (!stillWait_.WaitOne(5000))
                    {
                        throw new Exception("Hết thời gian chờ ảnh tĩnh");
                    }
                    Bitmap captured = null;
                    lock (stillLock_)
                    {
                        if (lastStillBmp_ != null)
                        {
                            captured = (Bitmap)lastStillBmp_.Clone();
                        }
                    }
                    if (captured == null)
                    {
                        throw new Exception("Không nhận được ảnh tĩnh");
                    }
                    MergeAnnotations(captured);
                    var old = pic100.Image;
                    pic100.Image = captured;
                    old?.Dispose();
                    LuuImage("\\x100_", 1);
                }
                else
                {
                    try
                    {
                        camera.Stop();
                        Thread.Sleep(100);
                        int w;
                        int h;
                        camera.get_Size(out w, out h);
                        var b = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                        var data = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
                        uint oW;
                        uint oH;
                        bool ok = camera.PullImage(data.Scan0, 24, out oW, out oH);
                        b.UnlockBits(data);
                        if (!ok)
                        {
                            throw new Exception("Không thể lấy hình");
                        }
                        // Rotate fallback captured frame to match preview
                        try { b.RotateFlip(RotateFlipType.Rotate180FlipNone); } catch { }
                        MergeAnnotations(b);
                        var old = pic100.Image;
                        pic100.Image = b;
                        old?.Dispose();
                        LuuImage("\\x100_", 1);
                    }
                    finally
                    {
                        camera.StartPullModeWithCallback(new Toupcam.DelegateEventCallback(Camera_EventCallback));
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi chụp hình: {ex.Message}");
                try
                {
                    if (camera != null && isConnected)
                    {
                        camera.StartPullModeWithCallback(new Toupcam.DelegateEventCallback(Camera_EventCallback));
                    }
                }
                catch
                {
                }
            }
        }
        private void btnChupHinhX400_Click(object sender, EventArgs e)
        {
            try
            {
                if (camera == null || !isConnected)
                {
                    XtraMessageBox.Show("Camera chưa kết nối.");
                    return;
                }
                uint stillIndex = 0;
                if (camera.StillResolutionNumber > 0)
                {
                    if (stillIndex >= camera.StillResolutionNumber)
                    {
                        stillIndex = camera.StillResolutionNumber - 1;
                    }
                    lock (stillLock_)
                    {
                        lastStillBmp_?.Dispose();
                        lastStillBmp_ = null;
                    }
                    stillWait_.Reset();
                    if (!camera.Snap(stillIndex))
                    {
                        throw new Exception("Không thể chụp ảnh tĩnh");
                    }
                    if (!stillWait_.WaitOne(5000))
                    {
                        throw new Exception("Hết thời gian chờ ảnh tĩnh");
                    }
                    Bitmap captured = null;
                    lock (stillLock_)
                    {
                        if (lastStillBmp_ != null)
                        {
                            captured = (Bitmap)lastStillBmp_.Clone();
                        }
                    }
                    if (captured == null)
                    {
                        throw new Exception("Không nhận được ảnh tĩnh");
                    }
                    MergeAnnotations(captured);
                    var old = pic400.Image;
                    pic400.Image = captured;
                    old?.Dispose();
                    LuuImage("\\x400_", 2);
                }
                else
                {
                    int w;
                    int h;
                    camera.get_Size(out w, out h);
                    if (w <= 0 || h <= 0)
                    {
                        throw new Exception("Kích thước khung hình không hợp lệ");
                    }
                    var b = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                    var data = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
                    uint oW;
                    uint oH;
                    bool ok = camera.PullImage(data.Scan0, 24, out oW, out oH);
                    b.UnlockBits(data);
                    if (!ok)
                    {
                        frameArrived_.Reset();
                        if (!frameArrived_.WaitOne(500))
                        {
                            Thread.Sleep(200);
                        }
                        data = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
                        ok = camera.PullImage(data.Scan0, 24, out oW, out oH);
                        b.UnlockBits(data);
                    }
                    if (!ok)
                    {
                        throw new Exception("Không thể lấy hình");
                    }
                    // Rotate fallback captured frame to match preview
                    try { b.RotateFlip(RotateFlipType.Rotate180FlipNone); } catch { }
                    MergeAnnotations(b);
                    var old = pic400.Image;
                    pic400.Image = b;
                    old?.Dispose();
                    LuuImage("\\x400_", 2);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi chụp hình: {ex.Message}");
            }
        }

        private void MergeAnnotations(Bitmap target)
        {
            if (target == null || annotations.Count == 0 || pictureBox1 == null)
            {
                return;
            }
            try
            {
                int imgW;
                int imgH;
                lock (bmp_lock_)
                {
                    imgW = bmp_?.Width ?? 0;
                    imgH = bmp_?.Height ?? 0;
                }
                if (imgW <= 0 || imgH <= 0)
                {
                    return;
                }
                var pbSize = pictureBox1.ClientSize;
                float imageAspect = (float)imgW / Math.Max(1, imgH);
                float controlAspect = (float)Math.Max(1, pbSize.Width) / Math.Max(1, pbSize.Height);
                int width;
                int height;
                int xOff;
                int yOff;
                if (imageAspect > controlAspect)
                {
                    width = pbSize.Width;
                    height = (int)(width / imageAspect);
                    xOff = 0;
                    yOff = (pbSize.Height - height) / 2;
                }
                else
                {
                    height = pbSize.Height;
                    width = (int)(height * imageAspect);
                    xOff = (pbSize.Width - width) / 2;
                    yOff = 0;
                }
                if (width <= 0 || height <= 0)
                {
                    return;
                }
                var dest = new Rectangle(xOff, yOff, width, height);
                float sx = (float)target.Width / dest.Width;
                float sy = (float)target.Height / dest.Height;
                float s = Math.Min(sx, sy);
                float mappedW = dest.Width * s;
                float mappedH = dest.Height * s;
                float offsetX = (target.Width - mappedW) * 0.5f;
                float offsetY = (target.Height - mappedH) * 0.5f;
                PointF MapPt(Point p)
                {
                    return new PointF(offsetX + (p.X - dest.X) * s, offsetY + (p.Y - dest.Y) * s);
                }
                RectangleF MapRect(Rectangle r)
                {
                    var tl = MapPt(new Point(r.Left, r.Top));
                    var br = MapPt(new Point(r.Right, r.Bottom));
                    float x = Math.Min(tl.X, br.X);
                    float y = Math.Min(tl.Y, br.Y);
                    float w = Math.Abs(br.X - tl.X);
                    float h = Math.Abs(br.Y - tl.Y);
                    return new RectangleF(x, y, w, h);
                }
                using (var g = Graphics.FromImage(target))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                    float fontSize = Math.Max(1f, annotationFont.Size * s);
                    using (var fontScaled = new Font(annotationFont.FontFamily, fontSize, annotationFont.Style, GraphicsUnit.Pixel))
                    {
                        foreach (var shape in annotations)
                        {
                            bool sel = shape.IsSelected;
                            shape.IsSelected = false;
                            float penWidth = Math.Max(1f, shape.LineWidth * s);
                            using (var pen = new Pen(shape.Color, penWidth))
                            using (var brush = new SolidBrush(shape.Color))
                            {
                                if (shape is RectangleShape rs)
                                {
                                    var r = MapRect(rs.Bounds);
                                    g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
                                }
                                else if (shape is CircleShape cs)
                                {
                                    var r = MapRect(cs.Bounds);
                                    g.DrawEllipse(pen, r.X, r.Y, r.Width, r.Height);
                                }
                                else if (shape is LineShape ls)
                                {
                                    var p1 = MapPt(ls.StartPoint);
                                    var p2 = MapPt(ls.EndPoint);
                                    g.DrawLine(pen, p1, p2);
                                }
                                else if (shape is ArrowShape ar)
                                {
                                    var p1 = MapPt(ar.StartPoint);
                                    var p2 = MapPt(ar.EndPoint);
                                    g.DrawLine(pen, p1, p2);
                                    double angle = Math.Atan2(p2.Y - p1.Y, p2.X - p1.X);
                                    double headLen = 15.0 * s;
                                    double ang = Math.PI / 6.0;
                                    var a1 = new PointF((float)(p2.X - headLen * Math.Cos(angle - ang)), (float)(p2.Y - headLen * Math.Sin(angle - ang)));
                                    var a2 = new PointF((float)(p2.X - headLen * Math.Cos(angle + ang)), (float)(p2.Y - headLen * Math.Sin(angle + ang)));
                                    g.DrawLine(pen, p2, a1);
                                    g.DrawLine(pen, p2, a2);
                                }
                                else if (shape is TextShape ts)
                                {
                                    var pos = MapPt(ts.Position);
                                    using (var btxt = new SolidBrush(ts.Color))
                                    {
                                        g.DrawString(ts.Text ?? string.Empty, fontScaled, btxt, pos);
                                    }
                                }
                                else if (shape is NumberShape ns)
                                {
                                    var pos = MapPt(ns.Position);
                                    string t = ns.Number.ToString();
                                    SizeF sz = g.MeasureString(t, fontScaled);
                                    float pad = 5f * s;
                                    var rc = new RectangleF(pos.X - sz.Width / 2f - pad, pos.Y - sz.Height / 2f - pad, sz.Width + pad * 2f, sz.Height + pad * 2f);
                                    using (var bg = new SolidBrush(Color.FromArgb(180, Color.Black)))
                                    {
                                        g.FillEllipse(bg, rc);
                                    }
                                    using (var btxt = new SolidBrush(ns.Color))
                                    {
                                        var tp = new PointF(pos.X - sz.Width / 2f, pos.Y - sz.Height / 2f);
                                        g.DrawString(t, fontScaled, btxt, tp);
                                    }
                                }
                            }
                            shape.IsSelected = sel;
                        }
                    }
                }
            }
            catch
            {
            }
        }

        public void getConnectStringPK()
        {
            string s = DTO.PathoSoftDatabase.GetConnectionString();
            _strConnectPK = s;
        }
        public void CnPKham()
        {
            if (conpk == null || conpk.State == System.Data.ConnectionState.Closed)
            {
                getConnectStringPK();
                conpk = Uit.it_Conn.getConnect(_strConnectPK);
            }
        }
        public void getPathStrHinh(System.Data.SqlClient.SqlConnection cnn)
        {
            var dt = GetThongTinSearchBUS.GetURLHinh(hensu.URLHINH_CONF, cnn);
            if (dt != null && dt.Rows.Count > 0)
            {
                sThuGoc = Convert.ToString(dt.Rows[0]["GiaTri"]);
            }
        }
        private void CreateDir(DateTime NgNhan)
        {
            try
            {
                DateTime dt = NgNhan == default ? DateTime.Today : NgNhan;
                string urlNam = Path.Combine(sThuGoc, dt.Year.ToString());
                string urlThang = Path.Combine(urlNam, dt.ToString("yyMM"));
                if (!Directory.Exists(urlNam))
                {
                    Directory.CreateDirectory(urlNam);
                }
                if (!Directory.Exists(urlThang))
                {
                    Directory.CreateDirectory(urlThang);
                }
                UrlSave = urlThang + Path.DirectorySeparatorChar;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi tạo thư mục lưu trữ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UrlSave = Path.Combine(sThuGoc, DateTime.Today.Year.ToString(), DateTime.Today.ToString("yyMM")) + Path.DirectorySeparatorChar;
            }
        }
        public void ReloadImage(string urlTemp, string urlSer)
        {
            try
            {
                DataTable dtPL = GetThongTinSearchBUS.SearchPhanLoaiDV(DVuCode, conpk);
                int NhomPL = dtPL.Rows.Count > 0 ? int.Parse(dtPL.Rows[0]["IDLoai"].ToString()) : 0;
                string local1;
                string serv1;
                string local2;
                string serv2;
                if (NhomPL == 1 && isCl == 1)
                {
                    local1 = Path.Combine(urlTemp, $"x100_{txtSoTieuBan.Text}_{isCl}.jpg");
                    serv1 = Path.Combine(urlSer, $"x100_{txtSoTieuBan.Text}_{isCl}.jpg");
                    local2 = Path.Combine(urlTemp, $"x400_{txtSoTieuBan.Text}_{isCl}.jpg");
                    serv2 = Path.Combine(urlSer, $"x400_{txtSoTieuBan.Text}_{isCl}.jpg");
                }
                else
                {
                    local1 = Path.Combine(urlTemp, $"x100_{txtSoTieuBan.Text}.jpg");
                    serv1 = Path.Combine(urlSer, $"x100_{txtSoTieuBan.Text}.jpg");
                    local2 = Path.Combine(urlTemp, $"x400_{txtSoTieuBan.Text}.jpg");
                    serv2 = Path.Combine(urlSer, $"x400_{txtSoTieuBan.Text}.jpg");
                }
                if (File.Exists(local1))
                {
                    LoadHinh(pic100, local1);
                }
                else if (File.Exists(serv1))
                {
                    LoadHinh(pic100, serv1);
                }
                else
                {
                    ClearHinh(1);
                    bmHinh1 = null;
                    pic100.Image = null;
                }
                if (File.Exists(local2))
                {
                    LoadHinh(pic400, local2);
                }
                else if (File.Exists(serv2))
                {
                    LoadHinh(pic400, serv2);
                }
                else
                {
                    ClearHinh(2);
                    bmHinh2 = null;
                    pic400.Image = null;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi tải hình ảnh: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadHinh(DevExpress.XtraEditors.PictureEdit edit, string path)
        {
            try
            {
                if (edit.Name == "pic100" && bmHinh1 != null)
                {
                    bmHinh1.Dispose();
                    bmHinh1 = null;
                }
                else if (edit.Name == "pic400" && bmHinh2 != null)
                {
                    bmHinh2.Dispose();
                    bmHinh2 = null;
                }
                using (var stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (var temp = (Bitmap)Image.FromStream(stream))
                {
                    var clone = new Bitmap(temp);
                    if (edit.Name == "pic100")
                    {
                        bmHinh1 = clone;
                        edit.Image = bmHinh1;
                    }
                    else if (edit.Name == "pic400")
                    {
                        bmHinh2 = clone;
                        edit.Image = bmHinh2;
                    }
                    else
                    {
                        edit.Image = clone;
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi tải hình từ {path}: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                edit.Image = null;
                if (edit.Name == "pic100")
                {
                    bmHinh1 = null;
                }
                else if (edit.Name == "pic400")
                {
                    bmHinh2 = null;
                }
            }
        }

        private void btngo_Click(object sender, EventArgs e)
        {
            string SoTieuBan = txtSoTieuBan.Text.Trim();
            if (string.IsNullOrEmpty(SoTieuBan))
            {
                return;
            }
            try
            {
                DataTable dt = GetThongTinSearchBUS.SearchDaXacNhanBySoTB(SoTieuBan, conpk);
                if (dt != null && dt.Rows.Count > 0)
                {
                    btnChupHinh.Enabled = true;
                    btnChupHinhX400.Enabled = true;
                    DateTime NgayNhan = DateTime.Parse(dt.Rows[0]["ngaynhan"].ToString());
                    CreateDir(NgayNhan);
                    txtHoTen.Text = dt.Rows[0]["HoTen"].ToString();
                    txtTuoi.Text = $"{dt.Rows[0]["namsinh"]} ({dt.Rows[0]["tuoi"]} Tuổi)";
                    txtGioi.Text = dt.Rows[0]["gioi"].ToString();
                    txtdiachi.Text = dt.Rows[0]["DiaChi"].ToString();
                    txttendv.Text = dt.Rows[0]["tendvu"].ToString();
                    txtsohs.Text = dt.Rows[0]["SoHS"].ToString();
                    txtsobn.Text = dt.Rows[0]["SoBN"].ToString();
                    sotieuban = txtSoTieuBan.Text;
                    DVuCode = dt.Rows[0]["dvucode"].ToString();
                    pathTemp = Path.Combine(Application.StartupPath, "PictureTemp");
                    if (!Directory.Exists(pathTemp))
                    {
                        Directory.CreateDirectory(pathTemp);
                    }
                    ReloadImage(pathTemp, UrlSave);
                }
                else
                {
                    txtHoTen.Text = string.Empty;
                    txtTuoi.Text = string.Empty;
                    txtGioi.Text = string.Empty;
                    txtdiachi.Text = string.Empty;
                    txttendv.Text = string.Empty;
                    txtsohs.Text = string.Empty;
                    txtsobn.Text = string.Empty;
                    ClearHinh(0);
                    bmHinh1 = null;
                    bmHinh2 = null;
                    pic100.Image = null;
                    pic400.Image = null;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi tải thông tin số tiêu bản {SoTieuBan}: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearHinh(int num)
        {
            if (num == 1 || num == 0)
            {
                if (bmHinh1 != null)
                {
                    bmHinh1.Dispose();
                    bmHinh1 = null;
                    pic100.Image = null;
                    pic100.Refresh();
                }
            }
            if (num == 2 || num == 0)
            {
                if (bmHinh2 != null)
                {
                    bmHinh2.Dispose();
                    bmHinh2 = null;
                    pic400.Image = null;
                    pic400.Refresh();
                }
            }
        }
        public string Right(string value, int length)
        {
            return string.IsNullOrEmpty(value) ? string.Empty : value.Substring(value.Length - length);
        }
        public string Left(string value, int length)
        {
            return string.IsNullOrEmpty(value) ? string.Empty : value.Substring(0, length);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSoTieuBan.Text))
            {
                return;
            }
            int cur = int.Parse(Right(txtSoTieuBan.Text, hensu.LengTeBao));
            if (cur >= 1)
            {
                btnPrevious.Enabled = true;
            }
            int next = cur + 1;
            string pre;
            if (isCl == 1)
            {
                pre = Left(txtSoTieuBan.Text, 5);
            }
            else
            {
                pre = Left(txtSoTieuBan.Text, 4);
            }
            if (isCl == 1)
            {
                txtSoTieuBan.Text = string.Format("{0}{1:0000}", pre, next);
            }
            else
            {
                txtSoTieuBan.Text = string.Format("{0}{1:00000}", pre, next);
            }
            btngo_Click(sender, e);
        }
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSoTieuBan.Text))
            {
                return;
            }
            int cur = int.Parse(Right(txtSoTieuBan.Text, hensu.LengTeBao));
            if (cur <= 2)
            {
                btnPrevious.Enabled = false;
            }
            int prev = cur - 1;
            string pre;
            if (isCl == 1)
            {
                pre = Left(txtSoTieuBan.Text, 5);
            }
            else
            {
                pre = Left(txtSoTieuBan.Text, 4);
            }
            if (isCl == 1)
            {
                txtSoTieuBan.Text = string.Format("{0}{1:0000}", pre, prev);
            }
            else
            {
                txtSoTieuBan.Text = string.Format("{0}{1:00000}", pre, prev);
            }
            btngo_Click(sender, e);
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch
            {
            }
        }

        private static void EnableDoubleBuffer(Control c, bool enable)
        {
            var prop = typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            prop?.SetValue(c, enable, null);
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            try
            {
                if (isConnected && camera != null)
                {
                    try
                    {
                        camera.Close();
                    }
                    catch
                    {
                    }
                    camera = null;
                    isConnected = false;
                    UpdateCameraButtons();
                    if (pictureBox1 != null)
                    {
                        try
                        {
                            pictureBox1.Image = null;
                            pictureBox1.Invalidate();
                        }
                        catch
                        {
                        }
                    }
                }
                using (var f = new frmSettingCamera())
                {
                    f.ShowDialog(this);
                }
                RefreshCameraList();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi mở Setting: {ex.Message}");
            }
        }

        private void cboCamera_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                UpdateCameraButtons();
            }
            catch
            {
            }
        }
        private void pic400_EditValueChanged(object sender, EventArgs e)
        {
        }
        private void pic400_DoubleClick(object sender, EventArgs e)
        {
        }
        private void pic100_EditValueChanged(object sender, EventArgs e)
        {
        }
        private void pic100_DoubleClick(object sender, EventArgs e)
        {
        }

        private void btnNone_Click(object sender, EventArgs e)
        {
            currentAnnotationMode = AnnotationMode.None;
            ClearAllSelections();
            UpdateAnnotationButtons();
            pictureBox1?.Invalidate();
        }
        private void btnRectangle_Click(object sender, EventArgs e)
        {
            currentAnnotationMode = AnnotationMode.Rectangle;
            ClearAllSelections();
            UpdateAnnotationButtons();
            pictureBox1?.Invalidate();
        }
        private void btnCircle_Click(object sender, EventArgs e)
        {
            currentAnnotationMode = AnnotationMode.Circle;
            ClearAllSelections();
            UpdateAnnotationButtons();
            pictureBox1?.Invalidate();
        }
        private void btnLine_Click(object sender, EventArgs e)
        {
            currentAnnotationMode = AnnotationMode.Line;
            ClearAllSelections();
            UpdateAnnotationButtons();
            pictureBox1?.Invalidate();
        }
        private void btnArrow_Click(object sender, EventArgs e)
        {
            currentAnnotationMode = AnnotationMode.Arrow;
            ClearAllSelections();
            UpdateAnnotationButtons();
            pictureBox1?.Invalidate();
        }
        private void btnMove_Click(object sender, EventArgs e)
        {
            currentAnnotationMode = AnnotationMode.Move;
            UpdateAnnotationButtons();
            pictureBox1?.Invalidate();
        }
        private void btnText_Click(object sender, EventArgs e)
        {
            currentAnnotationMode = AnnotationMode.Text;
            ClearAllSelections();
            UpdateAnnotationButtons();
            pictureBox1?.Invalidate();
        }
        private void btnNumber_Click(object sender, EventArgs e)
        {
            currentAnnotationMode = AnnotationMode.Number;
            ClearAllSelections();
            UpdateAnnotationButtons();
            pictureBox1?.Invalidate();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            currentAnnotationMode = AnnotationMode.Delete;
            ClearAllSelections();
            UpdateAnnotationButtons();
            pictureBox1?.Invalidate();
        }
        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            if (!annotations.Any())
            {
                XtraMessageBox.Show("Không có hình vẽ để xoá.");
                return;
            }
            if (XtraMessageBox.Show("Xoá tất cả hình vẽ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                annotations.Clear();
                selectedShape = null;
                pictureBox1?.Invalidate();
            }
        }

        private void LuuImage(string PreName, int imgTimes)
        {
            try
            {
                DataTable dtPL = GetThongTinSearchBUS.SearchPhanLoaiDV(DVuCode, conpk);
                int NhomPL = dtPL.Rows.Count > 0 ? int.Parse(dtPL.Rows[0]["IDLoai"].ToString()) : 0;
                string pathLocal = NhomPL == 1 && isCl == 1 ? $"{pathTemp}{PreName}{sotieuban}_{isCl}.jpg" : $"{pathTemp}{PreName}{sotieuban}.jpg";
                string pathServer = NhomPL == 1 && isCl == 1 ? $"{UrlSave}{PreName}{sotieuban}_{isCl}.jpg" : $"{UrlSave}{PreName}{sotieuban}.jpg";
                var dirLocal = Path.GetDirectoryName(pathLocal);
                if (!string.IsNullOrEmpty(dirLocal) && !Directory.Exists(dirLocal))
                {
                    Directory.CreateDirectory(dirLocal);
                }
                var dirServer = Path.GetDirectoryName(pathServer);
                if (!string.IsNullOrEmpty(dirServer) && !Directory.Exists(dirServer))
                {
                    Directory.CreateDirectory(dirServer);
                }
                if (imgTimes == 1 && pic100.Image != null)
                {
                    using (var bmp = new Bitmap(pic100.Image))
                    {
                        bmp.Save(pathLocal, ImageFormat.Jpeg);
                    }
                    LoadHinh(pic100, pathLocal);
                }
                else if (imgTimes == 2 && pic400.Image != null)
                {
                    using (var bmp = new Bitmap(pic400.Image))
                    {
                        bmp.Save(pathLocal, ImageFormat.Jpeg);
                    }
                    LoadHinh(pic400, pathLocal);
                }
                if (File.Exists(pathLocal))
                {
                    flag = 1;
                    isImg[0] = 1;
                    if (!Directory.Exists(sThuGoc))
                    {
                        Directory.CreateDirectory(sThuGoc);
                    }
                    if (File.Exists(pathServer))
                    {
                        try
                        {
                            File.Delete(pathServer);
                        }
                        catch
                        {
                        }
                    }
                    File.Copy(pathLocal, pathServer, true);
                    try
                    {
                        File.Delete(pathLocal);
                    }
                    catch
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi lưu hình: {ex.Message}");
            }
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Rectangle dest = Rectangle.Empty;
            if (pictureBox1 != null)
            {
                int imgW;
                int imgH;
                lock (bmp_lock_)
                {
                    imgW = bmp_?.Width ?? 0;
                    imgH = bmp_?.Height ?? 0;
                }
                if (imgW > 0 && imgH > 0)
                {
                    var pbSize = pictureBox1.ClientSize;
                    float imageAspect = (float)imgW / Math.Max(1, imgH);
                    float controlAspect = (float)Math.Max(1, pbSize.Width) / Math.Max(1, pbSize.Height);
                    int width;
                    int height;
                    int xOff;
                    int yOff;
                    if (imageAspect > controlAspect)
                    {
                        width = pbSize.Width;
                        height = (int)(width / imageAspect);
                        xOff = 0;
                        yOff = (pbSize.Height - height) / 2;
                    }
                    else
                    {
                        height = pbSize.Height;
                        width = (int)(height * imageAspect);
                        xOff = (pbSize.Width - width) / 2;
                        yOff = 0;
                    }
                    dest = new Rectangle(xOff, yOff, Math.Max(0, width), Math.Max(0, height));
                }
            }
            lock (bmp_lock_)
            {
                if (bmp_ != null && dest.Width > 0 && dest.Height > 0)
                {
                    e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
                    e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                    e.Graphics.DrawImage(bmp_, dest);
                }
            }
            foreach (var s in annotations)
            {
                s.Draw(e.Graphics, annotationPen, annotationBrush, annotationFont);
            }
            if (selectedShape != null)
            {
                foreach (var hr in GetHandleRects(selectedShape))
                {
                    using ( var b = new SolidBrush(Color.White))
                    {
                        e.Graphics.FillRectangle(b, hr);
                    }
                    using (var p = new Pen(Color.Black, 1))
                    {
                        e.Graphics.DrawRectangle(p, hr);
                    }
                }
            }
            if (isDrawing)
            {
                using (var p = new Pen(currentStrokeColor, currentStrokeWidth))
                {
                    switch (currentAnnotationMode)
                    {
                        case AnnotationMode.Rectangle:
                            var r = new Rectangle(
                                Math.Min(_currentStartPoint.X, _currentEndPoint.X),
                                Math.Min(_currentStartPoint.Y, _currentEndPoint.Y),
                                Math.Abs(_currentEndPoint.X - _currentStartPoint.X),
                                Math.Abs(_currentEndPoint.Y - _currentStartPoint.Y)
                            );
                            e.Graphics.DrawRectangle(p, r);
                            break;
                        case AnnotationMode.Circle:
                            var c = new Rectangle(
                                Math.Min(_currentStartPoint.X, _currentEndPoint.X),
                                Math.Min(_currentStartPoint.Y, _currentEndPoint.Y),
                                Math.Abs(_currentEndPoint.X - _currentStartPoint.X),
                                Math.Abs(_currentEndPoint.Y - _currentStartPoint.Y)
                            );
                            e.Graphics.DrawEllipse(p, c);
                            break;
                        case AnnotationMode.Line:
                        case AnnotationMode.Arrow:
                            e.Graphics.DrawLine(p, _currentStartPoint, _currentEndPoint);
                            break;
                    }
                }
            }
        }
        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            lastMousePosition = e.Location;
            if (currentAnnotationMode == AnnotationMode.Move)
            {
                if (selectedShape != null)
                {
                    int hit = HitTestHandle(selectedShape, e.Location);
                    if (hit >= 0)
                    {
                        isResizing = true;
                        activeHandleIndex = hit;
                        movingShape = selectedShape;
                        return;
                    }
                }
                movingShape = FindShapeAtPoint(e.Location);
                if (movingShape != null)
                {
                    isMoving = true;
                    ClearAllSelections();
                    movingShape.IsSelected = true;
                    selectedShape = movingShape;
                }
                pictureBox1.Invalidate();
                return;
            }
            if (currentAnnotationMode == AnnotationMode.Delete)
            {
                var hit = FindShapeAtPoint(e.Location);
                if (hit != null)
                {
                    annotations.Remove(hit);
                    pictureBox1.Invalidate();
                }
                return;
            }
            if (currentAnnotationMode == AnnotationMode.Text)
            {
                try
                {
                    string s = DevExpress.XtraEditors.XtraInputBox.Show("Nhập nội dung", "Thêm Text", string.Empty);
                    if (!string.IsNullOrWhiteSpace(s))
                    {
                        annotations.Add(new TextShape { Text = s, Position = e.Location, Color = currentStrokeColor });
                        pictureBox1.Invalidate();
                    }
                }
                catch
                {
                    annotations.Add(new TextShape { Text = "Text", Position = e.Location, Color = currentStrokeColor });
                    pictureBox1.Invalidate();
                }
                return;
            }
            if (currentAnnotationMode == AnnotationMode.Number)
            {
                AddNumberAnnotation(e.Location);
                pictureBox1.Invalidate();
                return;
            }
            if (currentAnnotationMode == AnnotationMode.Rectangle || currentAnnotationMode == AnnotationMode.Circle || currentAnnotationMode == AnnotationMode.Line || currentAnnotationMode == AnnotationMode.Arrow)
            {
                isDrawing = true;
                _currentStartPoint = e.Location;
                _currentEndPoint = e.Location;
            }
        }
        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isResizing && selectedShape != null)
            {
                ResizeShape(selectedShape, activeHandleIndex, e.Location);
                pictureBox1.Invalidate();
                return;
            }
            if (isMoving && movingShape != null)
            {
                int dx = e.Location.X - lastMousePosition.X;
                int dy = e.Location.Y - lastMousePosition.Y;
                movingShape.Move(dx, dy);
                lastMousePosition = e.Location;
                pictureBox1.Invalidate();
                return;
            }
            if (isDrawing)
            {
                _currentEndPoint = e.Location;
                pictureBox1.Invalidate();
            }
        }
        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (isResizing)
            {
                isResizing = false;
                activeHandleIndex = -1;
                movingShape = null;
                return;
            }
            if (isMoving)
            {
                isMoving = false;
                movingShape = null;
                return;
            }
            if (!isDrawing)
            {
                return;
            }
            isDrawing = false;
            var start = _currentStartPoint;
            var end = _currentEndPoint;
            switch (currentAnnotationMode)
            {
                case AnnotationMode.Rectangle:
                    var r = new Rectangle(
                        Math.Min(start.X, end.X),
                        Math.Min(start.Y, end.Y),
                        Math.Abs(end.X - start.X),
                        Math.Abs(end.Y - start.Y)
                    );
                    if (r.Width > 2 && r.Height > 2)
                    {
                        annotations.Add(new RectangleShape { Bounds = r, Color = currentStrokeColor, LineWidth = currentStrokeWidth });
                    }
                    break;
                case AnnotationMode.Circle:
                    var c = new Rectangle(
                        Math.Min(start.X, end.X),
                        Math.Min(start.Y, end.Y),
                        Math.Abs(end.X - start.X),
                        Math.Abs(end.Y - start.Y)
                    );
                    if (c.Width > 2 && c.Height > 2)
                    {
                        annotations.Add(new CircleShape { Bounds = c, Color = currentStrokeColor, LineWidth = currentStrokeWidth });
                    }
                    break;
                case AnnotationMode.Line:
                    annotations.Add(new LineShape { StartPoint = start, EndPoint = end, Color = currentStrokeColor, LineWidth = currentStrokeWidth });
                    break;
                case AnnotationMode.Arrow:
                    annotations.Add(new ArrowShape { StartPoint = start, EndPoint = end, Color = currentStrokeColor, LineWidth = currentStrokeWidth });
                    break;
            }
            pictureBox1.Invalidate();
        }
    }
}