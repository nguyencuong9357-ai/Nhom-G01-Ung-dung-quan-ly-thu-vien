using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp.Tests;

// Test cho chức năng đăng nhập (băm mật khẩu + kiểm tra tài khoản).
public class AuthServiceTests : TestBase
{
    private readonly AuthService _auth = new();

    public AuthServiceTests()
    {
        using var db = Db.Create();
        db.Users.Add(new User
        {
            Username = "admin",
            PasswordHash = AuthService.HashPassword("secret123"),
            FullName = "Quản trị viên"
        });
        db.SaveChanges();
    }

    [Fact] // TC26
    public async Task Login_Valid_ReturnsUser()
    {
        var u = await _auth.LoginAsync("admin", "secret123");
        Assert.Equal("Quản trị viên", u.FullName);
    }

    [Fact] // TC27
    public async Task Login_WrongPassword_Throws()
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(() => _auth.LoginAsync("admin", "wrong"));
        Assert.Contains("không đúng", ex.Message);
    }

    [Fact] // TC28 - không lộ tài khoản nào tồn tại
    public async Task Login_UnknownUser_SameMessageAsWrongPassword()
    {
        var wrongPw = await Assert.ThrowsAsync<BusinessException>(() => _auth.LoginAsync("admin", "wrong"));
        var wrongUser = await Assert.ThrowsAsync<BusinessException>(() => _auth.LoginAsync("nobody", "secret123"));
        Assert.Equal(wrongPw.Message, wrongUser.Message);
    }

    [Fact] // TC29 - dữ liệu rỗng
    public async Task Login_EmptyUsernameOrPassword_Throws()
    {
        var e1 = await Assert.ThrowsAsync<BusinessException>(() => _auth.LoginAsync("   ", "secret123"));
        Assert.Contains("tên đăng nhập", e1.Message);
        var e2 = await Assert.ThrowsAsync<BusinessException>(() => _auth.LoginAsync("admin", ""));
        Assert.Contains("mật khẩu", e2.Message);
    }

    [Fact] // TC30 - bỏ khoảng trắng thừa ở tên đăng nhập
    public async Task Login_UsernameWithSpaces_IsTrimmed()
    {
        var u = await _auth.LoginAsync("  admin  ", "secret123");
        Assert.Equal("admin", u.Username);
    }

    [Fact] // TC31 - băm
    public void Hash_SamePassword_DifferentSalt_ButBothVerify()
    {
        var h1 = AuthService.HashPassword("abc");
        var h2 = AuthService.HashPassword("abc");
        Assert.NotEqual(h1, h2);
        Assert.True(AuthService.Verify("abc", h1));
        Assert.True(AuthService.Verify("abc", h2));
        Assert.False(AuthService.Verify("abd", h1));
    }

    [Fact] // TC32 - chuỗi băm hỏng không làm app văng
    public void Verify_MalformedHash_ReturnsFalse()
    {
        Assert.False(AuthService.Verify("x", ""));
        Assert.False(AuthService.Verify("x", "abc"));
        Assert.False(AuthService.Verify("x", "PBKDF2$notnumber$AAAA$BBBB"));
        Assert.False(AuthService.Verify("x", "PBKDF2$1000$!!!$???"));
    }

    // ===== Đăng ký =====
    [Fact] // TC33
    public async Task Register_Valid_CanThenLogin()
    {
        var u = await _auth.RegisterAsync(" thuthu.1 ", " Nguyễn Văn A ", "matkhau1", "matkhau1");
        Assert.Equal("thuthu.1", u.Username);
        Assert.Equal("Nguyễn Văn A", u.FullName);
        Assert.NotEqual("matkhau1", u.PasswordHash);   // không lưu mật khẩu thô

        var logged = await _auth.LoginAsync("thuthu.1", "matkhau1");
        Assert.Equal("Nguyễn Văn A", logged.FullName);
    }

    [Fact] // TC34
    public async Task Register_DuplicateUsername_Throws()
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(
            () => _auth.RegisterAsync("admin", "Người khác", "matkhau1", "matkhau1"));
        Assert.Contains("đã tồn tại", ex.Message);
    }

    [Fact] // TC35
    public async Task Register_ShortPassword_Throws()
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(
            () => _auth.RegisterAsync("user1", "Tên", "12345", "12345"));
        Assert.Contains("ít nhất 6", ex.Message);
    }

    [Fact] // TC36
    public async Task Register_ConfirmMismatch_Throws()
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(
            () => _auth.RegisterAsync("user1", "Tên", "matkhau1", "matkhau2"));
        Assert.Contains("không khớp", ex.Message);
    }

    [Theory] // TC37
    [InlineData("ab")]                 // quá ngắn
    [InlineData("có dấu")]             // có dấu tiếng Việt và khoảng trắng
    [InlineData("user name")]          // có khoảng trắng
    [InlineData("user@mail")]          // ký tự không cho phép
    public async Task Register_InvalidUsername_Throws(string username)
    {
        await Assert.ThrowsAsync<BusinessException>(
            () => _auth.RegisterAsync(username, "Tên", "matkhau1", "matkhau1"));
    }

    [Fact] // TC38
    public async Task Register_EmptyFullName_Throws()
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(
            () => _auth.RegisterAsync("user1", "   ", "matkhau1", "matkhau1"));
        Assert.Contains("họ tên", ex.Message);
    }
}
