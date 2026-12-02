using System.Text.Json;
using System.IO;

namespace LibraryApp.Data;

// Đọc cấu hình từ appsettings.json (nằm cạnh file .exe).
// Có thể ghi đè chuỗi kết nối bằng biến môi trường LIBRARY_CONNECTION.
public static class AppConfig
{
    public static string ConnectionString { get; }

    static AppConfig()
    {
        string cs = "Server=localhost;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;";
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (File.Exists(path))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                if (doc.RootElement.TryGetProperty("ConnectionString", out var c) && !string.IsNullOrWhiteSpace(c.GetString()))
                    cs = c.GetString()!;
            }
        }
        catch { /* file cấu hình lỗi thì dùng giá trị mặc định */ }

        var env = Environment.GetEnvironmentVariable("LIBRARY_CONNECTION");
        if (!string.IsNullOrWhiteSpace(env)) cs = env;

        ConnectionString = cs;
    }
}
