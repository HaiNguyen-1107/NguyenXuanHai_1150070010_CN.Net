using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp1
{
    // Historical aliases for compatibility during refactoring
    public class DashRoundedPanel : Panel
    {
        private readonly int _radius;
        public DashRoundedPanel(int r) { _radius = r; DoubleBuffered = true; }
        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var path = new GraphicsPath(); int d = _radius * 2;
            if (d > Height) d = Height; if (d > Width) d = Width;
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(Width - d, 0, d, d, 270, 90);
            path.AddArc(Width - d, Height - d, d, d, 0, 90);
            path.AddArc(0, Height - d, d, d, 90, 90);
            path.CloseFigure();
            using var br = new SolidBrush(BackColor);
            e.Graphics.FillPath(br, path);
        }
    }

    internal class RPanel : Panel
    {
        private readonly int _r;
        public RPanel(int r) { _r = r; DoubleBuffered = true; }
        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var path = new GraphicsPath(); int d = _r * 2;
            if (d > Height) d = Height; if (d > Width) d = Width;
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(Width - d, 0, d, d, 270, 90);
            path.AddArc(Width - d, Height - d, d, d, 0, 90);
            path.AddArc(0, Height - d, d, d, 90, 90);
            path.CloseFigure();
            using var br = new SolidBrush(BackColor);
            e.Graphics.FillPath(br, path);
        }
    }

    internal class CartRPanel : Panel
    {
        private readonly int _r;
        public CartRPanel(int r) { _r = r; DoubleBuffered = true; }
        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var path = new GraphicsPath(); int d = _r * 2;
            if (d > Height) d = Height; if (d > Width) d = Width;
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(Width - d, 0, d, d, 270, 90);
            path.AddArc(Width - d, Height - d, d, d, 0, 90);
            path.AddArc(0, Height - d, d, d, 90, 90);
            path.CloseFigure();
            using var br = new SolidBrush(BackColor);
            e.Graphics.FillPath(br, path);
        }
    }

    // Models
    public class CartItem
    {
        public string Name      { get; set; }
        public string Color     { get; set; }
        public string Storage   { get; set; }
        public long   UnitPrice { get; set; }
        public int    Qty       { get; set; }
        public string ImgUrl    { get; set; }
        public int    VariantID { get; set; }  // ID phiên bản sản phẩm
        public string IMEICode  { get; set; }  // Mã IMEI đã chọn
        public int    Stock     { get; set; }  // Tồn kho tối đa
        public long   LineTotal => UnitPrice * Qty;
    }

    public class SaleRecord
    {
        public string ProductName { get; set; }
        public long   Price       { get; set; }
        public DateTime Time      { get; set; }
        public Color ThemeColor   { get; set; }
    }
}

