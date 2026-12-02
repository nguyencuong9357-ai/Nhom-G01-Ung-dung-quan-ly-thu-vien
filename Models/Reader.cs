namespace LibraryApp.Models;

public class Reader
{
    public int Id { get; set; }
    public string CardNumber { get; set; } = "";
    public string FullName { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public List<BorrowTicket> Tickets { get; set; } = new();

    public string Display => $"{CardNumber} - {FullName}";
}
