using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Repositories;

public class ReaderRepository
{
    public async Task<List<Reader>> SearchAsync(string? keyword)
    {
        using var db = Db.Create();
        var q = db.Readers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var k = keyword.Trim();
            q = q.Where(r => r.FullName.Contains(k) || r.CardNumber.Contains(k)
                          || (r.Phone != null && r.Phone.Contains(k)));
        }
        return await q.OrderBy(r => r.FullName).ToListAsync();
    }

    public async Task<Reader?> GetByIdAsync(int id)
    {
        using var db = Db.Create();
        return await db.Readers.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<bool> CardExistsAsync(string card, int? excludeId = null)
    {
        using var db = Db.Create();
        return await db.Readers.AnyAsync(r => r.CardNumber == card && r.Id != excludeId);
    }

    public async Task<bool> HasTicketsAsync(int readerId)
    {
        using var db = Db.Create();
        return await db.BorrowTickets.AnyAsync(t => t.ReaderId == readerId);
    }

    public async Task AddAsync(Reader reader)
    {
        using var db = Db.Create();
        db.Readers.Add(reader);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Reader reader)
    {
        using var db = Db.Create();
        db.Readers.Update(reader);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        using var db = Db.Create();
        var r = await db.Readers.FindAsync(id);
        if (r == null) return;
        db.Readers.Remove(r);
        await db.SaveChangesAsync();
    }
}
