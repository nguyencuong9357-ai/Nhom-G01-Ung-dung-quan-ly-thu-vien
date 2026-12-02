using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Repositories;

public class UserRepository
{
    // SQL Server so sánh tên đăng nhập không phân biệt hoa/thường (collation mặc định).
    public async Task<User?> GetByUsernameAsync(string username)
    {
        using var db = Db.Create();
        return await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task AddAsync(User user)
    {
        using var db = Db.Create();
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }
}
