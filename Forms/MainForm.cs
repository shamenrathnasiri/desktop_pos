using desktop_pos.Helpers;

namespace desktop_pos.Forms;

/// <summary>
/// Main application form with sidebar navigation and B Graphics branding.
/// Orange/gold theme with dark grey background for a modern, professional look.
/// Fully responsive — adapts to all laptop and desktop screen sizes.
/// </summary>
public class MainForm : Form
{
    private Panel _sidebar = null!;
    private Panel _contentPanel = null!;
    private Panel _headerPanel = null!;
    private Label _headerTitle = null!;
    private Label _dateTimeLabel = null!;
    private StatusStrip _statusBar = null!;
    private ToolStripStatusLabel _statusDateTime = null!;
    private ToolStripStatusLabel _statusUser = null!;
    private int _activeNavIndex = 0;
    private readonly List<NavItem> _navItems = new();
    private readonly List<Panel> _navPanels = new();

    // Panels (lazy loaded)
    private DashboardPanel? _dashboardPanel;
    private CustomersPanel? _customersPanel;
    private ServicesPanel? _servicesPanel;
    private BillPanel? _billPanel;
    private ReportsPanel? _reportsPanel;

    private record NavItem(string Icon, string Label, string Key);

    public MainForm()
    {
        InitializeUI();
        NavigateTo(0);
    }

    private void InitializeUI()
    {
        // ─── Form Settings ───
        this.Text = "B Graphics — Service POS System";
        this.WindowState = FormWindowState.Maximized;
        this.MinimumSize = new Size(1024, 600);
        this.BackColor = ThemeManager.Background;
        this.ForeColor = ThemeManager.TextPrimary;
        this.Font = ThemeManager.BodyFont;
        this.DoubleBuffered = true;
        this.AutoScaleMode = AutoScaleMode.Dpi;

        // Set window icon from logo
        try
        {
            var logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo.png");
            if (File.Exists(logoPath))
            {
                using var bmp = new Bitmap(logoPath);
                this.Icon = Icon.FromHandle(bmp.GetHicon());
            }
        }
        catch { }

        // ─── Status Bar ───
        _statusBar = new StatusStrip
        {
            BackColor = ThemeManager.SidebarBg,
            ForeColor = ThemeManager.TextSecondary,
            SizingGrip = false,
        };

        _statusDateTime = new ToolStripStatusLabel
        {
            Text = DateTime.Now.ToString("dddd, dd MMM yyyy  hh:mm:ss tt"),
            Spring = true,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = ThemeManager.TextSecondary,
            Font = ThemeManager.SmallFont,
        };

        _statusUser = new ToolStripStatusLabel
        {
            Text = "👤 Admin  |  B Graphics POS v1.0",
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = ThemeManager.Primary,
            Font = ThemeManager.SmallBoldFont,
        };

        _statusBar.Items.AddRange(new ToolStripItem[] { _statusDateTime, _statusUser });
        this.Controls.Add(_statusBar);

        // ═══════════════════════════════════════════════════
        //  SIDEBAR (responsive width via Resize event)
        // ═══════════════════════════════════════════════════
        _sidebar = new Panel
        {
            Dock = DockStyle.Left,
            BackColor = ThemeManager.SidebarBg,
        };
        ApplySidebarWidth();

        // ─── Sidebar header with logo ───
        var sidebarHeader = new Panel
        {
            Height = 90,
            Dock = DockStyle.Top,
            BackColor = Color.Transparent,
            Padding = new Padding(15, 0, 15, 0),
        };

        // Logo image
        var logoPicture = new PictureBox
        {
            Size = new Size(45, 45),
            Location = new Point(18, 22),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent,
        };
        var logoImg = ThemeManager.LoadLogo(45, 45);
        if (logoImg != null) logoPicture.Image = logoImg;
        sidebarHeader.Controls.Add(logoPicture);

        // Brand text
        var brandLabel = new Label
        {
            Text = "B Graphics",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = ThemeManager.Primary,
            Location = new Point(68, 22),
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };
        sidebarHeader.Controls.Add(brandLabel);

        var brandSub = new Label
        {
            Text = "SERVICE POS",
            Font = new Font("Segoe UI", 8, FontStyle.Bold),
            ForeColor = ThemeManager.Accent,
            Location = new Point(70, 50),
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };
        sidebarHeader.Controls.Add(brandSub);

        _sidebar.Controls.Add(sidebarHeader);

        // Orange accent line under logo
        var accentLine = new Panel
        {
            Height = 2,
            Dock = DockStyle.Top,
            BackColor = ThemeManager.Primary,
        };
        _sidebar.Controls.Add(accentLine);

        // Navigation items
        _navItems.AddRange(new[]
        {
            new NavItem("📊", "Dashboard", "dashboard"),
            new NavItem("👥", "Customers", "customers"),
            new NavItem("✂️", "Services", "services"),
            new NavItem("🧾", "Create Bill", "bill"),
            new NavItem("📈", "Reports", "reports"),
        });

        var navContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(12, 18, 12, 0),
            AutoScroll = true,
        };

        var navLabel = new Label
        {
            Text = "  NAVIGATION",
            Font = new Font("Segoe UI", 8, FontStyle.Bold),
            ForeColor = ThemeManager.TextMuted,
            Height = 30,
            Dock = DockStyle.Top,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };
        navContainer.Controls.Add(navLabel);

        // Build nav items from bottom to top (DockStyle.Top stacking order)
        for (int i = _navItems.Count - 1; i >= 0; i--)
        {
            var idx = i;
            var item = _navItems[i];
            var navPanel = CreateNavButton(item.Icon, item.Label, idx);
            navContainer.Controls.Add(navPanel);
            _navPanels.Insert(0, navPanel);
        }

        _sidebar.Controls.Add(navContainer);

        // Sidebar footer
        var sidebarFooter = new Panel
        {
            Height = 55,
            Dock = DockStyle.Bottom,
            BackColor = Color.FromArgb(15, 255, 165, 0),
            Padding = new Padding(16, 0, 10, 0),
        };

        var footerLabel = new Label
        {
            Text = "💼 B Graphics POS",
            Font = ThemeManager.SmallBoldFont,
            ForeColor = ThemeManager.PrimaryLight,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };
        sidebarFooter.Controls.Add(footerLabel);

        var footerSep = new Panel { Height = 1, Dock = DockStyle.Top, BackColor = ThemeManager.Border };
        sidebarFooter.Controls.Add(footerSep);
        _sidebar.Controls.Add(sidebarFooter);

        this.Controls.Add(_sidebar);

        // ═══════════════════════════════════════════════════
        //  RIGHT SIDE (header + content)
        // ═══════════════════════════════════════════════════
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
            BackColor = ThemeManager.HeaderBg,
            Padding = new Padding(25, 0, 25, 0),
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

        _dateTimeLabel = new Label
        {
            Text = DateTime.Now.ToString("dddd, dd MMM yyyy  hh:mm tt"),
            Font = ThemeManager.BodyFont,
            ForeColor = ThemeManager.TextSecondary,
            Dock = DockStyle.Right,
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleRight,
            BackColor = Color.Transparent,
        };
        _headerPanel.Controls.Add(_dateTimeLabel);

        // Orange bottom accent on header
        var headerAccent = new Panel { Height = 2, Dock = DockStyle.Bottom, BackColor = ThemeManager.Primary };
        _headerPanel.Controls.Add(headerAccent);

        rightPanel.Controls.Add(_headerPanel);

        // Content panel
        _contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = ThemeManager.Background,
            Padding = new Padding(20),
        };
        rightPanel.Controls.Add(_contentPanel);

        // Fix Z-order: content first (Fill), then header (Top)
        rightPanel.Controls.SetChildIndex(_headerPanel, 1);
        rightPanel.Controls.SetChildIndex(_contentPanel, 0);

        this.Controls.Add(rightPanel);

        // ─── Respond to form resize for sidebar ───
        this.Resize += (s, e) => ApplySidebarWidth();

        // ─── Timer for date/time updates ───
        var timer = new System.Windows.Forms.Timer();
        timer.Interval = 1000;
        timer.Tick += (s, e) =>
        {
            var now = DateTime.Now;
            _dateTimeLabel.Text = now.ToString("dddd, dd MMM yyyy  hh:mm tt");
            _statusDateTime.Text = now.ToString("dddd, dd MMM yyyy  hh:mm:ss tt");
        };
        timer.Start();
    }

    /// <summary>
    /// Dynamically adjusts sidebar width based on the form's client width.
    /// Narrower on smaller screens, standard on wider ones.
    /// </summary>
    private void ApplySidebarWidth()
    {
        int clientW = this.ClientSize.Width;
        int sidebarW;

        if (clientW < 1100)
            sidebarW = 200;
        else if (clientW < 1400)
            sidebarW = 230;
        else
            sidebarW = ThemeManager.SidebarWidth; // 250

        _sidebar.Width = sidebarW;

        // Re-apply nav button rounded regions with new width
        foreach (var navPanel in _navPanels)
        {
            navPanel.Region = Region.FromHrgn(
                ThemeManager.CreateRoundRectRgn(0, 0, sidebarW - 24, 46, 10, 10));
        }
    }

    private Panel CreateNavButton(string icon, string label, int index)
    {
        var panel = new Panel
        {
            Height = 46,
            Dock = DockStyle.Top,
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 2, 0, 2),
            Tag = index,
        };
        panel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, _sidebar.Width - 24, 46, 10, 10));

        var iconLbl = new Label
        {
            Text = icon,
            Font = new Font("Segoe UI Emoji", 12),
            Size = new Size(38, 46),
            Location = new Point(12, 0),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
        };

        var textLbl = new Label
        {
            Text = label,
            Font = ThemeManager.SidebarFont,
            ForeColor = ThemeManager.TextSecondary,
            Location = new Point(52, 0),
            Size = new Size(160, 46),
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
        };

        // Active indicator bar (orange when active)
        var indicator = new Panel
        {
            Width = 3,
            Height = 30,
            Location = new Point(0, 8),
            BackColor = Color.Transparent,
        };
        indicator.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, 3, 30, 2, 2));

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
                panel.BackColor = Color.FromArgb(20, 245, 124, 0); // subtle orange glow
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

            // Active: orange tinted background
            navPanel.BackColor = isActive
                ? Color.FromArgb(35, ThemeManager.Primary.R, ThemeManager.Primary.G, ThemeManager.Primary.B)
                : Color.Transparent;

            // Orange indicator bar
            var indicator = navPanel.Controls[0] as Panel;
            if (indicator != null)
                indicator.BackColor = isActive ? ThemeManager.Primary : Color.Transparent;

            // Text color: white when active, grey otherwise
            var textLabel = navPanel.Controls[2] as Label;
            if (textLabel != null)
            {
                textLabel.ForeColor = isActive ? ThemeManager.Accent : ThemeManager.TextSecondary;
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
            1 => _customersPanel ??= new CustomersPanel(),
            2 => _servicesPanel ??= new ServicesPanel(),
            3 => GetOrCreateBillPanel(),
            4 => _reportsPanel ??= new ReportsPanel(),
            _ => new Panel(),
        };

        panel.Dock = DockStyle.Fill;
        _contentPanel.Controls.Add(panel);
        _contentPanel.ResumeLayout(true);

        // Refresh data when navigating
        if (panel is DashboardPanel dp) dp.RefreshData();
        if (panel is CustomersPanel cp) cp.RefreshData();
        if (panel is ServicesPanel sp) sp.RefreshData();
        if (panel is BillPanel bp) bp.RefreshData();
        if (panel is ReportsPanel rp) rp.RefreshData();
    }

    /// <summary>
    /// Creates the bill panel and wires up the BillSaved event to refresh the dashboard.
    /// </summary>
    private BillPanel GetOrCreateBillPanel()
    {
        if (_billPanel == null)
        {
            _billPanel = new BillPanel();
            _billPanel.BillSaved += () =>
            {
                _dashboardPanel?.RefreshData();
            };
        }
        return _billPanel;
    }
}
