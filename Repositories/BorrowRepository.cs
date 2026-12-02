using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace LibraryApp.Repositories;

// Giữ MỘT DbContext cho cả một nghiệp vụ, để Service có thể bọc nhiều bước trong cùng một transaction.
public class BorrowRepository : IDisposable
{
    private readonly AppDbContext _db = Db.Create();

    public Task<IDbContextTransaction> BeginTransactionAsync() => _db.Database.BeginTransactionAsync();

    public Task<Reader?> GetReaderAsync(int id)
        => _db.Readers.FirstOrDefaultAsync(r => r.Id == id);

    public Task<int> CountUnreturnedAsync(int readerId)
        => _db.BorrowDetails.CountAsync(d => d.ReturnDate == null && d.Ticket!.ReaderId == readerId);

    public Task<List<Book>> GetBooksByIdsAsync(List<int> ids)
        => _db.Books.Where(b => ids.Contains(b.Id)).ToListAsync();

    public void AddTicket(BorrowTicket ticket) => _db.BorrowTickets.Add(ticket);

    public Task<int> SaveAsync() => _db.SaveChangesAsync();

    public Task<BorrowDetail?> GetDetailAsync(int id)
        => _db.BorrowDetails.Include(d => d.Ticket).Include(d => d.Book)
              .FirstOrDefaultAsync(d => d.Id == id);

    public async Task<List<BorrowTicket>> SearchTicketsAsync(string? readerKeyword, bool onlyOutstanding)
    {
        var q = _db.BorrowTickets.AsNoTracking()
                   .Include(t => t.Reader)
                   .Include(t => t.Details).ThenInclude(d => d.Book)
                   .AsQueryable();

        if (!string.IsNullOrWhiteSpace(readerKeyword))
        {
            var k = readerKeyword.Trim();
            q = q.Where(t => t.Reader!.FullName.Contains(k) || t.Reader!.CardNumber.Contains(k));
        }
        if (onlyOutstanding)
            q = q.Where(t => t.Details.Any(d => d.ReturnDate == null));

        return await q.OrderByDescending(t => t.BorrowDate).ThenByDescending(t => t.Id).ToListAsync();
    }

    public void Dispose() => _db.Dispose();
}
