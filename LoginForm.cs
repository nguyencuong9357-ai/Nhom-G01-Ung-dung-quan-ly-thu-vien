using LibraryApp.Services;

namespace LibraryApp;

// Tầng Presentation: chỉ lấy dữ liệu từ ô nhập, gọi AuthService, hiển thị kết quả.
public partial class LoginForm : Form
{
    private readonly AuthService _auth = new();

    public LoginForm() => InitializeComponent();

    private void SetBusy(bool busy)
    {
        txtUsername.Enabled = txtPassword.Enabled = btnLogin.Enabled = btnExit.Enabled = !busy;
        btnLogin.Text = busy ? "Đang kiểm tra..." : "Đăng nhập";
        UseWaitCursor = busy;
    }

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";
        bool ok = false;

        await UiHelper.RunAsync(async () =>
        {
            try
            {
                Session.CurrentUser = await _auth.LoginAsync(txtUsername.Text, txtPassword.Text);
                ok = true;
            }
            catch (BusinessException ex)
            {
                lblError.Text = ex.Message;
                await Task.Delay(600);   // làm chậm việc dò mật khẩu hàng loạt
            }
        }, SetBusy);

        if (ok)
        {
            DialogResult = DialogResult.OK;   // đóng form đăng nhập, Program mở màn hình chính
        }
        else if (lblError.Text.Length > 0)
        {
            txtPassword.Clear();
            (txtUsername.Text.Trim().Length == 0 ? txtUsername : txtPassword).Focus();
        }
    }

    private void chkShow_CheckedChanged(object? sender, EventArgs e)
        => txtPassword.UseSystemPasswordChar = !chkShow.Checked;

    private void lnkRegister_Click(object? sender, EventArgs e)
    {
        using var f = new RegisterForm();
        if (f.ShowDialog(this) != DialogResult.OK) return;

        // Đăng ký xong: điền sẵn tên đăng nhập, người dùng chỉ cần nhập mật khẩu.
        lblError.Text = "";
        txtUsername.Text = f.RegisteredUsername;
        txtPassword.Clear();
        txtPassword.Focus();
        UiHelper.Info("Đăng ký thành công! Hãy nhập mật khẩu để đăng nhập.");
    }
}
