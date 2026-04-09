using desktop_pos.Helpers;
using desktop_pos.Models;

namespace desktop_pos.Forms;

public class MainForm : Form
{
    private Panel _sidebar = null!;
    private Panel _contentPanel = null!;
    private Panel _headerPanel = null!;
    private Label _headerTitle = null!;
    private Label _userLabel = null!;
    private int _activeNavIndex = 0;
    private readonly List<NavItem> _navItems = new();
    private readonly List<Panel> _navPanels = new();

    public User CurrentUser { get; set; } = null!;

    // Panels (lazy loaded)
    private DashboardPanel? _dashboardPanel;
    private POSPanel? _posPanel;
    private ProductsPanel? _productsPanel;
    private CategoriesPanel? _categoriesPanel;
    private CustomersPanel? _customersPanel;
    private SalesHistoryPanel? _salesHistoryPanel;
    private SettingsPanel? _settingsPanel;

    private record NavItem(string Icon, string Label, string Key);

    public MainForm(User user)
    {
        CurrentUser = user;
        InitializeUI();
        NavigateTo(0); // Start on Dashboard
    }

    private void InitializeUI()
    {
        // ─── Form Settings ───
        this.Text = "POS System";
        this.WindowState = FormWindowState.Maximized;
        this.MinimumSize = new Size(1200, 700);
        this.BackColor = ThemeManager.Background;
        this.ForeColor = ThemeManager.TextPrimary;
        this.Font = ThemeManager.BodyFont;
        this.DoubleBuffered = true;

        // ─── Sidebar ───
        _sidebar = new Panel
        {
            Width = ThemeManager.SidebarWidth,
            Dock = DockStyle.Left,
            BackColor = ThemeManager.SidebarBg,
        };

        // Sidebar header
        var sidebarHeader = new Panel
        {
            Height = 80,
            Dock = DockStyle.Top,
            BackColor = Color.Transparent,
            Padding = new Padding(20, 0, 20, 0),
        };

        var logoLabel = new Label
        {
            Text = "⚡ POS",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = ThemeManager.Primary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };
        sidebarHeader.Controls.Add(logoLabel);
        _sidebar.Controls.Add(sidebarHeader);

        // Separator
        var sep = new Panel { Height = 1, Dock = DockStyle.Top, BackColor = ThemeManager.Border };
        _sidebar.Controls.Add(sep);

        // Navigation items
        _navItems.AddRange(new[]
        {
            new NavItem("📊", "Dashboard", "dashboard"),
            new NavItem("🛒", "Point of Sale", "pos"),
            new NavItem("📦", "Products", "products"),
            new NavItem("🏷️", "Categories", "categories"),
            new NavItem("👥", "Customers", "customers"),
            new NavItem("📋", "Sales History", "sales"),
            new NavItem("⚙️", "Settings", "settings"),
        });

        var navContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(12, 15, 12, 0),
            AutoScroll = true,
        };

        var navLabel = new Label
        {
            Text = "  MENU",
            Font = new Font("Segoe UI", 8, FontStyle.Bold),
            ForeColor = ThemeManager.TextMuted,
            Height = 30,
            Dock = DockStyle.Top,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };
        navContainer.Controls.Add(navLabel);

        // Build nav items from bottom to top (because of DockStyle.Top stacking order)
        for (int i = _navItems.Count - 1; i >= 0; i--)
        {
            var idx = i;
            var item = _navItems[i];
            var navPanel = CreateNavButton(item.Icon, item.Label, idx);
            navContainer.Controls.Add(navPanel);
            _navPanels.Insert(0, navPanel);
        }

        _sidebar.Controls.Add(navContainer);

        // Sidebar footer - user info + logout
        var sidebarFooter = new Panel
        {
            Height = 70,
            Dock = DockStyle.Bottom,
            BackColor = Color.FromArgb(20, 255, 255, 255),
            Padding = new Padding(16, 0, 10, 0),
        };

        var userNameLabel = new Label
        {
            Text = $"👤 {CurrentUser.FullName}",
            Font = ThemeManager.SmallBoldFont,
            ForeColor = ThemeManager.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };
        sidebarFooter.Controls.Add(userNameLabel);

        var logoutBtn = new Label
        {
            Text = "🚪",
            Font = new Font("Segoe UI Emoji", 14),
            Size = new Size(40, 40),
            Dock = DockStyle.Right,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand,
            ForeColor = ThemeManager.TextMuted,
            BackColor = Color.Transparent,
        };
        logoutBtn.Click += (s, e) => {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Retry;
                this.Close();
            }
        };
        logoutBtn.MouseEnter += (s, e) => logoutBtn.ForeColor = ThemeManager.Danger;
        logoutBtn.MouseLeave += (s, e) => logoutBtn.ForeColor = ThemeManager.TextMuted;
        sidebarFooter.Controls.Add(logoutBtn);

        var footerSep = new Panel { Height = 1, Dock = DockStyle.Top, BackColor = ThemeManager.Border };
        sidebarFooter.Controls.Add(footerSep);
        _sidebar.Controls.Add(sidebarFooter);

        this.Controls.Add(_sidebar);

        // ─── Right side (header + content) ───
        var rightPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = ThemeManager.Background,
        };

        // Header bar
        _headerPanel = new Panel
        {
            Height = 60,
            Dock = DockStyle.Top,
            BackColor = ThemeManager.Surface,
            Padding = new Padding(30, 0, 30, 0),
        };

        _headerTitle = new Label
        {
            Text = "Dashboard",
            Font = ThemeManager.SubHeaderFont,
            ForeColor = ThemeManager.TextPrimary,
            Dock = DockStyle.Left,
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };
        _headerPanel.Controls.Add(_headerTitle);

        _userLabel = new Label
        {
            Text = DateTime.Now.ToString("dddd, dd MMM yyyy"),
            Font = ThemeManager.BodyFont,
            ForeColor = ThemeManager.TextSecondary,
            Dock = DockStyle.Right,
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleRight,
            BackColor = Color.Transparent,
        };
        _headerPanel.Controls.Add(_userLabel);

        var headerSep = new Panel { Height = 1, Dock = DockStyle.Bottom, BackColor = ThemeManager.Border };
        _headerPanel.Controls.Add(headerSep);

        rightPanel.Controls.Add(_headerPanel);

        // Content panel
        _contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = ThemeManager.Background,
            Padding = new Padding(25),
        };
        rightPanel.Controls.Add(_contentPanel);

        // ─── NOTE: Order matters - content first (Fill), then header (Top) ───
        rightPanel.Controls.SetChildIndex(_headerPanel, 1);
        rightPanel.Controls.SetChildIndex(_contentPanel, 0);

        this.Controls.Add(rightPanel);

        // Timer to update date/time
        var timer = new System.Windows.Forms.Timer();
        timer.Interval = 60000;
        timer.Tick += (s, e) => _userLabel.Text = DateTime.Now.ToString("dddd, dd MMM yyyy  hh:mm tt");
        timer.Start();
        _userLabel.Text = DateTime.Now.ToString("dddd, dd MMM yyyy  hh:mm tt");
    }

    private Panel CreateNavButton(string icon, string label, int index)
    {
        var panel = new Panel
        {
            Height = 44,
            Dock = DockStyle.Top,
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 2, 0, 2),
            Tag = index,
        };
        panel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, ThemeManager.SidebarWidth - 24, 44, 10, 10));

        var iconLbl = new Label
        {
            Text = icon,
            Font = new Font("Segoe UI Emoji", 11),
            Size = new Size(36, 44),
            Location = new Point(12, 0),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
        };

        var textLbl = new Label
        {
            Text = label,
            Font = ThemeManager.SidebarFont,
            ForeColor = ThemeManager.TextSecondary,
            Location = new Point(50, 0),
            Size = new Size(150, 44),
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };

        // Active indicator bar
        var indicator = new Panel
        {
            Width = 3,
            Height = 28,
            Location = new Point(0, 8),
            BackColor = Color.Transparent,
        };
        indicator.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, 3, 28, 2, 2));

        panel.Controls.AddRange(new Control[] { indicator, iconLbl, textLbl });

        // Click handler
        void OnClick(object? s, EventArgs e) => NavigateTo(index);
        panel.Click += OnClick;
        iconLbl.Click += OnClick;
        textLbl.Click += OnClick;
        iconLbl.Cursor = Cursors.Hand;
        textLbl.Cursor = Cursors.Hand;

        // Hover effects
        void OnEnter(object? s, EventArgs e)
        {
            if ((int)panel.Tag! != _activeNavIndex)
                panel.BackColor = Color.FromArgb(20, 255, 255, 255);
        }
        void OnLeave(object? s, EventArgs e)
        {
            if ((int)panel.Tag! != _activeNavIndex)
                panel.BackColor = Color.Transparent;
        }
        panel.MouseEnter += OnEnter;
        panel.MouseLeave += OnLeave;
        iconLbl.MouseEnter += OnEnter;
        iconLbl.MouseLeave += OnLeave;
        textLbl.MouseEnter += OnEnter;
        textLbl.MouseLeave += OnLeave;

        return panel;
    }

    private void NavigateTo(int index)
    {
        _activeNavIndex = index;

        // Update nav button styles
        for (int i = 0; i < _navPanels.Count; i++)
        {
            var navPanel = _navPanels[i];
            var isActive = i == index;
            navPanel.BackColor = isActive ? Color.FromArgb(30, ThemeManager.Primary.R, ThemeManager.Primary.G, ThemeManager.Primary.B) : Color.Transparent;

            var indicator = navPanel.Controls[0] as Panel;
            if (indicator != null)
                indicator.BackColor = isActive ? ThemeManager.Primary : Color.Transparent;

            var textLabel = navPanel.Controls[2] as Label;
            if (textLabel != null)
            {
                textLabel.ForeColor = isActive ? ThemeManager.TextPrimary : ThemeManager.TextSecondary;
                textLabel.Font = isActive ? ThemeManager.SidebarActiveFont : ThemeManager.SidebarFont;
            }
        }

        // Update header title
        _headerTitle.Text = _navItems[index].Label;

        // Load the appropriate panel
        _contentPanel.SuspendLayout();
        _contentPanel.Controls.Clear();

        Control panel = index switch
        {
            0 => _dashboardPanel ??= new DashboardPanel(),
            1 => _posPanel ??= new POSPanel(CurrentUser),
            2 => _productsPanel ??= new ProductsPanel(),
            3 => _categoriesPanel ??= new CategoriesPanel(),
            4 => _customersPanel ??= new CustomersPanel(),
            5 => _salesHistoryPanel ??= new SalesHistoryPanel(),
            6 => _settingsPanel ??= new SettingsPanel(CurrentUser),
            _ => new Panel(),
        };

        panel.Dock = DockStyle.Fill;
        _contentPanel.Controls.Add(panel);
        _contentPanel.ResumeLayout(true);

        // Refresh data when navigating
        if (panel is DashboardPanel dp) dp.RefreshData();
        if (panel is ProductsPanel pp) pp.RefreshData();
        if (panel is CategoriesPanel cp) cp.RefreshData();
        if (panel is CustomersPanel csp) csp.RefreshData();
        if (panel is SalesHistoryPanel shp) shp.RefreshData();
    }
}
