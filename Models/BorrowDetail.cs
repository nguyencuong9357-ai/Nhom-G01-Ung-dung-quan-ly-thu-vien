namespace LibraryApp.Models;

// Mỗi dòng = 1 cuốn sách trong phiếu mượn. ReturnDate = null nghĩa là chưa trả.
public class BorrowDetail
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public BorrowTicket? Ticket { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public DateTime? ReturnDate { get; set; }
    public string? ReturnCondition { get; set; }

    public string BookTitle => Book?.Title ?? "";
    public string ReturnText => ReturnDate?.ToString("dd/MM/yyyy") ?? "Chưa trả";
}
