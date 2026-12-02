namespace LibraryApp.Models;

// Tài khoản đăng nhập của thủ thư. Mật khẩu KHÔNG lưu dạng thô mà lưu bản băm (xem AuthService).
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string FullName { get; set; } = "";
}
