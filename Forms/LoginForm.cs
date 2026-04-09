using desktop_pos.Data;
using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;
using desktop_pos.Models;

namespace desktop_pos.Forms;

public class LoginForm : Form
{
    private TextBox _usernameBox = null!;
    private TextBox _passwordBox = null!;
    private Button _loginBtn = null!;
    private Label _errorLabel = null!;

    public User? LoggedInUser { get; private set; }

    public LoginForm()
    {
        InitializeUI();
    }

    private void InitializeUI()
    {
        // ─── Form Settings ───
        this.Text = "POS System - Login";
        this.Size = new Size(480, 580);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.None;
        this.BackColor = ThemeManager.Background;
        this.DoubleBuffered = true;

        // Allow dragging the borderless window
        this.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { Capture = false; Message m = Message.Create(Handle, 0xA1, (IntPtr)2, IntPtr.Zero); WndProc(ref m); } };

        // ─── Main Container ───
        var mainPanel = new Panel
        {
            Size = new Size(400, 480),
            BackColor = ThemeManager.Surface,
            Location = new Point(40, 50),
        };
        mainPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, 400, 480, 16, 16));

        // ─── Close Button ───
        var closeBtn = new Label
        {
            Text = "✕",
            Font = new Font("Segoe UI", 14),
            ForeColor = ThemeManager.TextMuted,
            Size = new Size(36, 36),
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand,
            Location = new Point(350, 10),
        };
        closeBtn.Click += (s, e) => Application.Exit();
        closeBtn.MouseEnter += (s, e) => closeBtn.ForeColor = ThemeManager.Danger;
        closeBtn.MouseLeave += (s, e) => closeBtn.ForeColor = ThemeManager.TextMuted;
        mainPanel.Controls.Add(closeBtn);

        // ─── Logo / App Icon ───
        var iconLabel = new Label
        {
            Text = "⚡",
            Font = new Font("Segoe UI Emoji", 40),
            ForeColor = ThemeManager.Primary,
            Size = new Size(90, 80),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(155, 40),
            BackColor = Color.Transparent,
        };
        mainPanel.Controls.Add(iconLabel);

        // ─── Title ───
        var titleLabel = new Label
        {
            Text = "POS System",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = ThemeManager.TextPrimary,
            AutoSize = false,
            Size = new Size(400, 40),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, 125),
            BackColor = Color.Transparent,
        };
        mainPanel.Controls.Add(titleLabel);

        var subtitleLabel = new Label
        {
            Text = "Sign in to your account",
            Font = ThemeManager.BodyFont,
            ForeColor = ThemeManager.TextSecondary,
            AutoSize = false,
            Size = new Size(400, 25),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, 165),
            BackColor = Color.Transparent,
        };
        mainPanel.Controls.Add(subtitleLabel);

        // ─── Username Field ───
        var userLabel = ThemeManager.CreateLabel("Username", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        userLabel.Location = new Point(50, 210);
        mainPanel.Controls.Add(userLabel);

        _usernameBox = ThemeManager.CreateTextBox("Enter username", 300);
        _usernameBox.Location = new Point(50, 232);
        _usernameBox.Height = 38;
        _usernameBox.Text = "admin";
        mainPanel.Controls.Add(_usernameBox);

        // ─── Password Field ───
        var passLabel = ThemeManager.CreateLabel("Password", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        passLabel.Location = new Point(50, 285);
        mainPanel.Controls.Add(passLabel);

        _passwordBox = ThemeManager.CreateTextBox("Enter password", 300);
        _passwordBox.Location = new Point(50, 307);
        _passwordBox.Height = 38;
        _passwordBox.UseSystemPasswordChar = true;
        _passwordBox.Text = "admin123";
        mainPanel.Controls.Add(_passwordBox);

        // ─── Error Label ───
        _errorLabel = new Label
        {
            Text = "",
            Font = ThemeManager.SmallFont,
            ForeColor = ThemeManager.Danger,
            AutoSize = false,
            Size = new Size(300, 20),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(50, 358),
            BackColor = Color.Transparent,
        };
        mainPanel.Controls.Add(_errorLabel);

        // ─── Login Button ───
        _loginBtn = ThemeManager.CreateButton("Sign In", ThemeManager.Primary, 300, 44);
        _loginBtn.Location = new Point(50, 385);
        _loginBtn.Font = new Font("Segoe UI Semibold", 11, FontStyle.Bold);
        _loginBtn.Click += OnLoginClick;
        mainPanel.Controls.Add(_loginBtn);

        // ─── Footer ───
        var footerLabel = new Label
        {
            Text = "Default: admin / admin123",
            Font = ThemeManager.SmallFont,
            ForeColor = ThemeManager.TextMuted,
            AutoSize = false,
            Size = new Size(400, 20),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, 445),
            BackColor = Color.Transparent,
        };
        mainPanel.Controls.Add(footerLabel);

        this.Controls.Add(mainPanel);

        // ─── Enter key to login ───
        _passwordBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) OnLoginClick(this, EventArgs.Empty); };
        _usernameBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) _passwordBox.Focus(); };

        this.AcceptButton = _loginBtn;
    }

    private void OnLoginClick(object? sender, EventArgs e)
    {
        var username = _usernameBox.Text.Trim();
        var password = _passwordBox.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            _errorLabel.Text = "Please enter both username and password";
            return;
        }

        var user = UserRepository.Authenticate(username, password);
        if (user != null)
        {
            LoggedInUser = user;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        else
        {
            _errorLabel.Text = "Invalid username or password";
            _passwordBox.SelectAll();
            _passwordBox.Focus();
        }
    }
}
