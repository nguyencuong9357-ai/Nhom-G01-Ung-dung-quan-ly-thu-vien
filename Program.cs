namespace LibraryApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Đăng nhập -> màn hình chính. Bấm "Đăng xuất" thì quay lại màn hình đăng nhập.
        while (true)
        {
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK) return;
            }

            using var main = new MainForm();
            Application.Run(main);
            if (!main.LoggedOut) return;
        }
    }
}
