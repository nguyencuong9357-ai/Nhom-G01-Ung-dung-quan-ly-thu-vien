using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Data;

// Nơi duy nhất tạo DbContext. Unit test đổi Create sang InMemory để không cần SQL Server.
public static class Db
{
    public static Func<AppDbContext> Create { get; set; } = () => new AppDbContext();

    // Database cũ chưa có cột ảnh bìa -> tự thêm (chạy 1 lần khi mở màn hình chính, không có gì thì bỏ qua).
    public static void EnsureSchema()
    {
        try
        {
            using var db = Create();
            db.Database.ExecuteSqlRaw(
                "IF COL_LENGTH('Books','CoverImage') IS NULL ALTER TABLE Books ADD CoverImage VARBINARY(MAX) NULL");
        }
        catch { /* lỗi kết nối sẽ được báo khi tải danh sách sách */ }
    }
}
