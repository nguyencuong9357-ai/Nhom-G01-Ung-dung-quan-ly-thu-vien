using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using LibraryApp.Services;

namespace LibraryApp;

// Xử lý ảnh bìa: đọc file ảnh -> thu nhỏ -> JPEG (để lưu gọn trong database).
public static class ImageHelper
{
    private const int MaxSide = 320;   // cạnh dài nhất sau khi thu nhỏ

    public static byte[] LoadAsCover(string path)
    {
        try
        {
            using var src = Image.FromFile(path);
            double scale = Math.Min(1.0, (double)MaxSide / Math.Max(src.Width, src.Height));
            int w = Math.Max(1, (int)Math.Round(src.Width * scale));
            int h = Math.Max(1, (int)Math.Round(src.Height * scale));

            using var bmp = new Bitmap(w, h);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);   // ảnh PNG trong suốt -> nền trắng
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(src, new Rectangle(0, 0, w, h));
            }
            using var ms = new MemoryStream();
            bmp.Save(ms, ImageFormat.Jpeg);
            return ms.ToArray();
        }
        catch (Exception ex) when (ex is OutOfMemoryException or ArgumentException)
        {
            throw new BusinessException("File được chọn không phải là ảnh hợp lệ (dùng JPG, PNG, BMP hoặc GIF).");
        }
    }

    // Chuyển byte[] thành Image độc lập với luồng nhớ (null nếu không có / lỗi).
    public static Image? FromBytes(byte[]? data)
    {
        if (data == null || data.Length == 0) return null;
        try
        {
            using var ms = new MemoryStream(data);
            using var img = Image.FromStream(ms);
            return new Bitmap(img);
        }
        catch { return null; }
    }
}
