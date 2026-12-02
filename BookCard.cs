using System.Drawing.Drawing2D;
using LibraryApp.Models;

namespace LibraryApp;

// Một "thẻ sách": ảnh bìa (biểu tượng cuốn sách), tên, tác giả, thể loại, số lượng còn và tình trạng.
// Tự vẽ bằng GDI+ nên không cần ảnh ngoài và hiển thị đẹp ở mọi mức DPI.
public class BookCard : Control
{
    private static readonly Color Navy = Color.FromArgb(31, 60, 136);
    private static readonly Color Ink = Color.FromArgb(17, 24, 39);
    private static readonly Color Gray = Color.FromArgb(107, 114, 128);
    private static readonly Color Border = Color.FromArgb(227, 231, 239);
    private static readonly Color BorderHover = Color.FromArgb(150, 168, 214);
    private static readonly Color CoverBack = Color.FromArgb(232, 237, 248);
    private static readonly Color Green = Color.FromArgb(22, 163, 74);
    private static readonly Color Red = Color.FromArgb(220, 38, 38);

    private static readonly Font TitleFont = new("Segoe UI", 10.5F, FontStyle.Bold);
    private static readonly Font TextFont = new("Segoe UI", 9F);
    private static readonly Font BoldFont = new("Segoe UI", 9F, FontStyle.Bold);

    private const TextFormatFlags Flags = TextFormatFlags.NoPadding | TextFormatFlags.Left |
                                          TextFormatFlags.Top | TextFormatFlags.EndEllipsis |
                                          TextFormatFlags.NoPrefix;

    private bool _selected;
    private bool _hover;
    private readonly Image? _cover;   // ảnh bìa đã giải mã (null nếu sách chưa có ảnh)

    public Book Book { get; }

    public bool Selected
    {
        get => _selected;
        set { if (_selected == value) return; _selected = value; Invalidate(); }
    }

    public BookCard(Book book)
    {
        Book = book;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        Size = new Size(S(184), S(332));
        _cover = ImageHelper.FromBytes(book.CoverImage);
        Margin = new Padding(S(6));
        Cursor = Cursors.Hand;
    }

    private int S(int v) => (int)Math.Round(v * DeviceDpi / 96f);

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var back = Parent?.BackColor ?? SystemColors.Control;
        g.Clear(back.A == 255 ? back : Color.FromArgb(244, 246, 250));

        // ----- khung thẻ -----
        var frame = new Rectangle(1, 1, Width - 3, Height - 3);
        using (var path = RoundRect(frame, S(10)))
        using (var fill = new SolidBrush(Color.White))
        using (var pen = new Pen(_selected ? Navy : _hover ? BorderHover : Border, _selected ? 2.5F : 1.5F))
        {
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }

        // ----- ảnh bìa -----
        int pad = S(12);
        var cover = new Rectangle(pad, pad, Width - pad * 2, S(180));
        using (var path = RoundRect(cover, S(6)))
        using (var fill = new SolidBrush(CoverBack))
        {
            g.FillPath(fill, path);
            if (_cover == null) DrawBookIcon(g, cover);
            else DrawCover(g, path, cover);
        }

        // ----- chữ -----
        int x = pad, w = Width - pad * 2;
        int y = cover.Bottom + S(12);

        TextRenderer.DrawText(g, Book.Title, TitleFont, new Rectangle(x, y, w, S(40)), Ink,
            Flags | TextFormatFlags.WordBreak);
        y += S(44);

        TextRenderer.DrawText(g, Book.Author, TextFont, new Rectangle(x, y, w, S(18)), Gray, Flags);
        y += S(18);

        TextRenderer.DrawText(g, Book.CategoryName, TextFont, new Rectangle(x, y, w, S(18)), Navy, Flags);
        y += S(19);

        // "Còn 2 / 3" (số còn in đậm)
        int cx = x;
        cx += DrawPiece(g, "Còn ", TextFont, Ink, cx, y);
        cx += DrawPiece(g, Book.Available.ToString(), BoldFont, Ink, cx, y);
        DrawPiece(g, $" / {Book.Quantity}", TextFont, Ink, cx, y);
        y += S(19);

        TextRenderer.DrawText(g, Book.StockText, BoldFont, new Rectangle(x, y, w, S(18)),
            Book.Available > 0 ? Green : Red, Flags);
    }

    // Ảnh bìa: phủ kín toàn bộ khung (giữ tỉ lệ, cắt phần thừa ở giữa), bo góc theo khung.
    private void DrawCover(Graphics g, GraphicsPath clip, Rectangle area)
    {
        float r = Math.Max((float)area.Width / _cover!.Width, (float)area.Height / _cover.Height);
        float srcW = area.Width / r, srcH = area.Height / r;
        float srcX = (_cover.Width - srcW) / 2f, srcY = (_cover.Height - srcH) / 2f;

        var state = g.Save();
        g.SetClip(clip);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        using var attr = new System.Drawing.Imaging.ImageAttributes();
        attr.SetWrapMode(WrapMode.TileFlipXY);   // tránh viền mờ ở mép ảnh
        g.DrawImage(_cover, area, srcX, srcY, srcW, srcH, GraphicsUnit.Pixel, attr);
        g.Restore(state);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _cover?.Dispose();
        base.Dispose(disposing);
    }

    // Vẽ một đoạn chữ rồi trả về độ rộng để nối đoạn tiếp theo.
    private static int DrawPiece(Graphics g, string text, Font font, Color color, int x, int y)
    {
        var size = TextRenderer.MeasureText(g, text, font, new Size(int.MaxValue, int.MaxValue),
            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, text, font, new Point(x, y), color,
            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        return size.Width;
    }

    // Biểu tượng cuốn sách mở, vẽ bằng đường nét.
    private void DrawBookIcon(Graphics g, Rectangle area)
    {
        int cx = area.X + area.Width / 2;
        int cy = area.Y + area.Height / 2;
        int hw = S(21), hh = S(18);
        int x0 = cx - hw, x1 = cx + hw, y0 = cy - hh, y1 = cy + hh;
        int dip = S(4);

        var left = new[]
        {
            new Point(cx, y0 + dip), new Point(x0, y0), new Point(x0, y1 - dip), new Point(cx, y1)
        };
        var right = new[]
        {
            new Point(cx, y0 + dip), new Point(x1, y0), new Point(x1, y1 - dip), new Point(cx, y1)
        };

        using var pen = new Pen(Color.Black, Math.Max(2F, S(3))) { LineJoin = LineJoin.Round };
        using var page = new SolidBrush(Color.White);
        g.FillPolygon(page, left);
        g.FillPolygon(page, right);
        g.DrawPolygon(pen, left);
        g.DrawPolygon(pen, right);

        // vài dòng chữ giả trên mỗi trang
        using var thin = new Pen(Color.Black, Math.Max(1F, S(2)));
        for (int i = 0; i < 3; i++)
        {
            int ly = y0 + S(11) + i * S(8);
            g.DrawLine(thin, x0 + S(6), ly, cx - S(6), ly + S(1));
            g.DrawLine(thin, cx + S(6), ly + S(1), x1 - S(6), ly);
        }
    }

    private static GraphicsPath RoundRect(Rectangle r, int radius)
    {
        int d = radius * 2;
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}

// FlowLayoutPanel chống nháy + cuộn bằng con lăn chuột khi đang trỏ chuột trên danh sách sách
// (không cần click vào trước, và không cướp focus của ô tìm kiếm).
public class BufferedFlowPanel : FlowLayoutPanel
{
    private readonly WheelFilter _filter;

    public BufferedFlowPanel()
    {
        DoubleBuffered = true;
        _filter = new WheelFilter(this);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Application.AddMessageFilter(_filter);
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        Application.RemoveMessageFilter(_filter);
        base.OnHandleDestroyed(e);
    }

    private sealed class WheelFilter : IMessageFilter
    {
        private const int WM_MOUSEWHEEL = 0x020A;
        private readonly FlowLayoutPanel _panel;

        public WheelFilter(FlowLayoutPanel panel) => _panel = panel;

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg != WM_MOUSEWHEEL || !_panel.IsHandleCreated || !_panel.Visible) return false;
            if (Form.ActiveForm != _panel.FindForm()) return false;          // đang mở hộp thoại khác
            if (!_panel.RectangleToScreen(_panel.ClientRectangle).Contains(Cursor.Position)) return false;
            if (!_panel.VerticalScroll.Visible) return false;

            int delta = (short)(((long)m.WParam >> 16) & 0xFFFF);
            var pos = _panel.AutoScrollPosition;                              // giá trị âm
            _panel.AutoScrollPosition = new Point(-pos.X, -pos.Y - delta);
            return true;
        }
    }
}
