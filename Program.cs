using desktop_pos.Data;
using desktop_pos.Forms;

namespace desktop_pos;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Initialize database
        DatabaseHelper.Initialize();

        // Login loop - show login, then main form, loop back on logout
        while (true)
        {
            using var loginForm = new LoginForm();
            var loginResult = loginForm.ShowDialog();

            if (loginResult != DialogResult.OK || loginForm.LoggedInUser == null)
                break; // User closed login form

            using var mainForm = new MainForm(loginForm.LoggedInUser);
            var mainResult = mainForm.ShowDialog();

            if (mainResult != DialogResult.Retry) // Retry = logout
                break; // User closed the app
        }
    }
}