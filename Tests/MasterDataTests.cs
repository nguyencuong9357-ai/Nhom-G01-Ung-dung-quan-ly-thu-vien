using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp.Tests;

// Test cho quản lý sách, thể loại, độc giả và thống kê.
public class MasterDataTests : TestBase
{
    private readonly BookService _books = new();
    private readonly CategoryService _cats = new();
    private readonly ReaderService _readers = new();
    private readonly BorrowService _borrow = new();

    [Fact] // TC13
    public async Task Book_Add_Valid_SetsAvailableEqualQuantity()
    {
        await _books.AddAsync(new Book { Title = "New", Author = "X", CategoryId = 1, Quantity = 4 });

        var found = (await _books.SearchAsync("New", null)).Single();
        Assert.Equal(4, found.Available);
    }

    [Fact] // TC14 - trùng
    public async Task Book_Add_Duplicate_Throws()
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _books.AddAsync(new Book { Title = "Book A", Author = "Au1", CategoryId = 1, Quantity = 1 }));
        Assert.Contains("đã tồn tại", ex.Message);
    }

    [Fact] // TC15 - dữ liệu rỗng
    public async Task Book_Add_EmptyTitle_Throws()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _books.AddAsync(new Book { Title = "  ", Author = "X", CategoryId = 1, Quantity = 1 }));
    }

    [Fact] // TC16 - không tìm thấy
    public async Task Book_Delete_NotFound_Throws()
    {
        await Assert.ThrowsAsync<BusinessException>(() => _books.DeleteAsync(999));
    }

    [Fact] // TC17 - khóa ngoại / nghiệp vụ
    public async Task Book_Delete_WhileBorrowed_Throws()
    {
        await _borrow.CreateTicketAsync(1, DateTime.Today, DateTime.Today.AddDays(7), new[] { 1 });

        var ex = await Assert.ThrowsAsync<BusinessException>(() => _books.DeleteAsync(1));
        Assert.Contains("đang có người mượn", ex.Message);
    }

    [Fact] // TC18
    public async Task Book_Update_QuantityBelowBorrowed_Throws()
    {
        await _borrow.CreateTicketAsync(1, DateTime.Today, DateTime.Today.AddDays(7), new[] { 1 });
        var book = (await _books.SearchAsync("Book A", null)).Single();   // đang cho mượn 1 cuốn
        book.Quantity = 0;

        await Assert.ThrowsAsync<BusinessException>(() => _books.UpdateAsync(book));
    }

    [Fact] // TC19 - tìm kiếm theo tác giả
    public async Task Book_Search_ByAuthor_Works()
    {
        var result = await _books.SearchAsync("Au3", null);
        Assert.Single(result);
        Assert.Equal("Book C", result[0].Title);
    }

    [Fact] // TC20
    public async Task Category_Add_Duplicate_Throws()
    {
        await Assert.ThrowsAsync<BusinessException>(() => _cats.AddAsync("IT"));
    }

    [Fact] // TC21
    public async Task Category_Delete_WithBooks_Throws()
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(() => _cats.DeleteAsync(1));
        Assert.Contains("không thể xóa", ex.Message);
    }

    [Fact] // TC22
    public async Task Reader_Add_DuplicateCard_Throws()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _readers.AddAsync(new Reader { CardNumber = "DG1", FullName = "Other" }));
    }

    [Fact] // TC23 - dữ liệu sai định dạng
    public async Task Reader_Add_InvalidEmail_Throws()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _readers.AddAsync(new Reader { CardNumber = "DG9", FullName = "Z", Email = "not-an-email" }));
    }

    [Fact] // TC24
    public async Task Reader_Delete_WithTickets_Throws()
    {
        await _borrow.CreateTicketAsync(1, DateTime.Today, DateTime.Today.AddDays(7), new[] { 1 });

        await Assert.ThrowsAsync<BusinessException>(() => _readers.DeleteAsync(1));
    }

    [Fact] // TC25 - thống kê LINQ (không cần DB)
    public void Stats_Compute_CountsOverdueAndMonths()
    {
        var today = new DateTime(2026, 11, 24);
        var overdue = new BorrowTicket
        {
            Id = 1, BorrowDate = new DateTime(2026, 10, 1), DueDate = new DateTime(2026, 10, 15),
            Reader = new Reader { FullName = "A" },
            Details = { new BorrowDetail { Book = new Book { Title = "B1" } },
                        new BorrowDetail { Book = new Book { Title = "B2" } } }
        };
        var returned = new BorrowTicket
        {
            Id = 2, BorrowDate = new DateTime(2026, 10, 10), DueDate = new DateTime(2026, 10, 24),
            Reader = new Reader { FullName = "B" },
            Details = { new BorrowDetail { ReturnDate = new DateTime(2026, 10, 20), Book = new Book { Title = "B3" } } }
        };

        var s = StatsService.Compute(new List<BorrowTicket> { overdue, returned }, today);

        Assert.Equal(2, s.BooksOnLoan);
        Assert.Equal(1, s.OverdueTickets);
        Assert.Equal(2, s.TotalTickets);
        Assert.Equal(40, s.Overdue[0].DaysLate);
        var oct = Assert.Single(s.ByMonth);
        Assert.Equal("10/2026", oct.Month);
        Assert.Equal(2, oct.Tickets);
        Assert.Equal(3, oct.Books);
    }
}
