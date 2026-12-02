using LibraryApp.Services;

namespace LibraryApp;

// Tầng Presentation: lấy dữ liệu từ ô nhập, gọi AuthService.RegisterAsync, hiển thị kết quả.
public partial class RegisterForm : Form
{
    private readonly AuthService _auth = new();

    // Tên đăng nhập vừa tạo, để form đăng nhập điền sẵn.
    public string RegisteredUsername { get; private set; } = "";

    public RegisterForm() => InitializeComponent();

    private void SetBusy(bool busy)
    {
        foreach (Control c in new Control[] { txtFullName, txtUsername, txtPassword, txtConfirm, chkShow, btnRegister, btnBack })
            c.Enabled = !busy;
        btnRegister.Text = busy ? "Đang tạo tài khoản..." : "Đăng ký";
        UseWaitCursor = busy;
    }

    private async void btnRegister_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";
        bool ok = false;

        await UiHelper.RunAsync(async () =>
        {
            try
            {
                var user = await _auth.RegisterAsync(txtUsername.Text, txtFullName.Text, txtPassword.Text, txtConfirm.Text);
                RegisteredUsername = user.Username;
                ok = true;
            }
            catch (BusinessException ex)
            {
                lblError.Text = ex.Message;   // giữ nguyên các ô để người dùng sửa
            }
        }, SetBusy);

        if (ok) DialogResult = DialogResult.OK;
    }

    private void chkShow_CheckedChanged(object? sender, EventArgs e)
        => txtPassword.UseSystemPasswordChar = txtConfirm.UseSystemPasswordChar = !chkShow.Checked;
}
