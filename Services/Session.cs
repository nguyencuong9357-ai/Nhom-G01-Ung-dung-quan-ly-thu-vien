using LibraryApp.Models;

namespace LibraryApp.Services;

// Lưu người đang đăng nhập trong suốt phiên làm việc của ứng dụng.
public static class Session
{
    public static User? CurrentUser { get; set; }
    public static bool IsLoggedIn => CurrentUser != null;
}
