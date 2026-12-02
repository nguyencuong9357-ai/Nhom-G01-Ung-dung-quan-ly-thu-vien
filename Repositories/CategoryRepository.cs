using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Repositories;

public class CategoryRepository
{
    public async Task<List<Category>> GetAllAsync()
    {
        using var db = Db.Create();
        return await db.Categories.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        using var db = Db.Create();
        return await db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Category?> GetByNameAsync(string name)
    {
        using var db = Db.Create();
        return await db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Name == name);
    }

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        using var db = Db.Create();
        return await db.Categories.AnyAsync(c => c.Name == name && c.Id != excludeId);
    }

    public async Task<int> CountBooksAsync(int categoryId)
    {
        using var db = Db.Create();
        return await db.Books.CountAsync(b => b.CategoryId == categoryId);
    }

    public async Task<Category> AddAsync(Category category)
    {
        using var db = Db.Create();
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return category;
    }

    public async Task UpdateAsync(Category category)
    {
        using var db = Db.Create();
        db.Categories.Update(category);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        using var db = Db.Create();
        var c = await db.Categories.FindAsync(id);
        if (c == null) return;
        db.Categories.Remove(c);
        await db.SaveChangesAsync();
    }
}
