using System.Security.Cryptography;
using LibraryApp.Models;
using LibraryApp.Repositories;

namespace LibraryApp.Services;

// Tầng nghiệp vụ: đăng nhập. Mật khẩu được băm bằng PBKDF2-SHA256 + muối ngẫu nhiên.
// Định dạng chuỗi lưu trong DB:  PBKDF2$<số vòng lặp>$<muối Base64>$<băm Base64>
public class AuthService
{
    private const int Iterations = 100_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    private readonly UserRepository _repo = new();

    public async Task<User> LoginAsync(string? username, string? password)
    {
        username = (username ?? "").Trim();
        if (username.Length == 0) throw new BusinessException("Vui lòng nhập tên đăng nhập.");
        if (string.IsNullOrEmpty(password)) throw new BusinessException("Vui lòng nhập mật khẩu.");

        var user = await _repo.GetByUsernameAsync(username);

        // Sai tên và sai mật khẩu dùng CHUNG một thông báo để không lộ tài khoản nào tồn tại.
        if (user == null)
        {
            HashPassword(password);   // tốn thời gian tương đương, tránh đoán tài khoản qua độ trễ
            throw new BusinessException("Tên đăng nhập hoặc mật khẩu không đúng.");
        }
        if (!Verify(password, user.PasswordHash))
            throw new BusinessException("Tên đăng nhập hoặc mật khẩu không đúng.");

        return user;
    }

    // Đăng ký tài khoản mới. Kiểm tra dữ liệu ở đây (tầng nghiệp vụ), không kiểm tra trong form.
    public async Task<User> RegisterAsync(string? username, string? fullName, string? password, string? confirm)
    {
        username = (username ?? "").Trim();
        fullName = (fullName ?? "").Trim();

        if (fullName.Length == 0) throw new BusinessException("Vui lòng nhập họ tên.");
        if (fullName.Length > 100) throw new BusinessException("Họ tên tối đa 100 ký tự.");
        if (username.Length < 3 || username.Length > 50)
            throw new BusinessException("Tên đăng nhập phải từ 3 đến 50 ký tự.");
        if (!username.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '.'))
            throw new BusinessException("Tên đăng nhập chỉ gồm chữ không dấu, số, dấu gạch dưới (_) hoặc dấu chấm (.).");
        if (string.IsNullOrEmpty(password) || password.Length < 6)
            throw new BusinessException("Mật khẩu phải có ít nhất 6 ký tự.");
        if (password.Length > 100) throw new BusinessException("Mật khẩu tối đa 100 ký tự.");
        if (password != confirm) throw new BusinessException("Mật khẩu nhập lại không khớp.");

        if (await _repo.GetByUsernameAsync(username) != null)
            throw new BusinessException("Tên đăng nhập đã tồn tại, vui lòng chọn tên khác.");

        var user = new User { Username = username, FullName = fullName, PasswordHash = HashPassword(password) };
        await _repo.AddAsync(user);
        return user;
    }

    public static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"PBKDF2${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string password, string stored)
    {
        var parts = (stored ?? "").Split('$');
        if (parts.Length != 4 || parts[0] != "PBKDF2" || !int.TryParse(parts[1], out int iterations) || iterations <= 0)
            return false;
        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException)
        {
            return false;   // chuỗi băm trong DB bị hỏng
        }
    }
}
