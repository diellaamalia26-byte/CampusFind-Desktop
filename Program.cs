namespace CampusFind;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        while (true)
        {
            using var login = new LoginForm();
            if (login.ShowDialog() != DialogResult.OK) break;
            var main = new MainForm(login.IsSatpam, login.UserName, login.UserId);
            Application.Run(main);
            if (!main.LoggedOut) break;   // tombol "Keluar" -> kembali ke login
        }
    }
}
