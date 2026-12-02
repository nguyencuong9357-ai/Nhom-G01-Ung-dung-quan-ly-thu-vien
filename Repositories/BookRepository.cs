using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Repositories;

// Tầng Data Access: chỉ làm việc với DB, không chứa quy tắc nghiệp vụ.
public class BookRepository
{
    public async Task<List<Book>> SearchAsync(string? keyword, int? categoryId)
    {
        using var db = Db.Create();
        var query = db.Books.Include(b => b.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var k = keyword.Trim();
            query = query.Where(b => b.Title.Contains(k) || b.Author.Contains(k)
                                  || (b.Category != null && b.Category.Name.Contains(k)));
        }
        if (categoryId is > 0)
            query = query.Where(b => b.CategoryId == categoryId);

        return await query.OrderBy(b => b.Title).ToListAsync();
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        using var db = Db.Create();
        return await db.Categories.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        using var db = Db.Create();
        return await db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<bool> ExistsAsync(string title, string author, int? excludeId = null)
    {
        using var db = Db.Create();
        return await db.Books.AnyAsync(b =>
            b.Title == title && b.Author == author && b.Id != excludeId);
    }

    public async Task<bool> HasBorrowHistoryAsync(int bookId)
    {
        using var db = Db.Create();
        return await db.BorrowDetails.AnyAsync(d => d.BookId == bookId);
    }

    public async Task AddAsync(Book book)
    {
        using var db = Db.Create();
        db.Books.Add(book);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Book book)
    {
        using var db = Db.Create();
        db.Books.Update(book);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        using var db = Db.Create();
        var book = await db.Books.FindAsync(id);
        if (book == null) return;
        db.Books.Remove(book);
        await db.SaveChangesAsync();
    }
}
