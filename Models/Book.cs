namespace LibraryApp.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public int Quantity { get; set; }
    public int Available { get; set; }
    public byte[]? CoverImage { get; set; }   // ảnh bìa (JPEG đã thu nhỏ), có thể null

    // Thuộc tính chỉ đọc, dùng để hiển thị (EF không ánh xạ vào bảng).
    public string Display => $"{Title} — {Author} (còn {Available})";
    public string CategoryName => Category?.Name ?? "";
    public string StockText => Available > 0 ? "Còn sách" : "Hết sách";
}
