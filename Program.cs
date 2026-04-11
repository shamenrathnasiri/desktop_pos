using desktop_pos.Data;

namespace desktop_pos;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        ApplicationConfiguration.Initialize();

        // Initialize database and seed sample data
        DatabaseHelper.Initialize();

        // Launch the main form directly (no login required)
        Application.Run(new Forms.MainForm());
    }
}