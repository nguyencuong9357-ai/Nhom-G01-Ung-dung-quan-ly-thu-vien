namespace LibraryApp.Models;

public class BorrowTicket
{
    public int Id { get; set; }
    public int ReaderId { get; set; }
    public Reader? Reader { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public List<BorrowDetail> Details { get; set; } = new();

    // Các thuộc tính chỉ đọc (không lưu DB)
    public string ReaderName => Reader?.FullName ?? "";
    public int UnreturnedCount => Details.Count(d => d.ReturnDate == null);
    public string BookTitles => string.Join(", ", Details.Select(d => d.Book?.Title ?? $"#{d.BookId}"));

    public string StatusAt(DateTime today)
        => UnreturnedCount == 0 ? "Đã trả hết"
         : DueDate.Date < today.Date ? "Quá hạn" : "Đang mượn";

    public string Status => StatusAt(DateTime.Today);
}
