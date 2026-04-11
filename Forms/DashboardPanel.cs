using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;

namespace desktop_pos.Forms;

/// <summary>
/// Dashboard panel showing key statistics cards and recent bills.
/// Uses the B Graphics orange/gold color theme with dark grey.
/// </summary>
public class DashboardPanel : UserControl
{
    private Label _totalCustomersValue = null!;
    private Label _totalServicesValue = null!;
    private Label _totalBillsValue = null!;
    private Label _todayRevenueValue = null!;
    private DataGridView _recentBillsGrid = null!;

    public DashboardPanel()
    {
        this.BackColor = ThemeManager.Background;
        this.DoubleBuffered = true;
        InitializeUI();
    }

    private void InitializeUI()
    {
        // ─── Welcome Header ───
        var welcomeLabel = new Label
        {
            Text = "Welcome to B Graphics POS! Here's your business overview.",
            Font = ThemeManager.BodyFont,
            ForeColor = ThemeManager.TextSecondary,
            Dock = DockStyle.Top,
            Height = 35,
            BackColor = Color.Transparent,
        };
        this.Controls.Add(welcomeLabel);

        // ─── Stats Cards Row ───
        var cardsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 140,
            BackColor = Color.Transparent,
            WrapContents = false,
            AutoScroll = false,
            Padding = new Padding(0),
        };

        // Card 1: Total Customers — blue accent
        var (card1, val1) = CreateStatCard("👥  Total Customers", "0", "registered", ThemeManager.Info);
        _totalCustomersValue = val1;

        // Card 2: Total Services — orange accent
        var (card2, val2) = CreateStatCard("✂️  Total Services", "0", "available", ThemeManager.Primary);
        _totalServicesValue = val2;

        // Card 3: Total Bills — gold accent
        var (card3, val3) = CreateStatCard("🧾  Total Bills", "0", "generated", ThemeManager.Accent);
        _totalBillsValue = val3;

        // Card 4: Today's Revenue — green accent
        var (card4, val4) = CreateStatCard("💰  Today's Revenue", "$0.00", "earned today", ThemeManager.Success);
        _todayRevenueValue = val4;

        cardsPanel.Controls.AddRange(new Control[] { card1, card2, card3, card4 });
        this.Controls.Add(cardsPanel);

        // ─── Spacer ───
        var spacer = new Panel { Dock = DockStyle.Top, Height = 20, BackColor = Color.Transparent };
        this.Controls.Add(spacer);

        // ─── Recent Bills Section ───
        var recentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = ThemeManager.Surface,
            Padding = new Padding(20),
        };
        recentPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, recentPanel.Width, recentPanel.Height, 12, 12));
        recentPanel.SizeChanged += (s, e) =>
            recentPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, recentPanel.Width, recentPanel.Height, 12, 12));

        var recentHeader = new Label
        {
            Text = "📋  Recent Bills / Transactions",
            Font = ThemeManager.TitleFont,
            ForeColor = ThemeManager.Primary,
            Dock = DockStyle.Top,
            Height = 40,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };
        recentPanel.Controls.Add(recentHeader);

        _recentBillsGrid = new DataGridView { Dock = DockStyle.Fill };
        ThemeManager.StyleDataGridView(_recentBillsGrid);

        _recentBillsGrid.Columns.Add("BillNumber", "Bill #");
        _recentBillsGrid.Columns.Add("Customer", "Customer");
        _recentBillsGrid.Columns.Add("Date", "Date");
        _recentBillsGrid.Columns.Add("Subtotal", "Subtotal");
        _recentBillsGrid.Columns.Add("Total", "Total");

        recentPanel.Controls.Add(_recentBillsGrid);
        recentPanel.Controls.SetChildIndex(recentHeader, 1);

        this.Controls.Add(recentPanel);

        // Fix Z-order for dock layout
        this.Controls.SetChildIndex(welcomeLabel, 3);
        this.Controls.SetChildIndex(cardsPanel, 2);
        this.Controls.SetChildIndex(spacer, 1);
        this.Controls.SetChildIndex(recentPanel, 0);
    }

    private (Panel card, Label valueLabel) CreateStatCard(string title, string value, string subtitle, Color accentColor)
    {
        var card = new Panel
        {
            Size = new Size(240, 120),
            BackColor = ThemeManager.Card,
            Margin = new Padding(0, 0, 16, 0),
            Padding = new Padding(20, 15, 20, 15),
        };
        card.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, card.Width, card.Height, 12, 12));

        // Accent bar on top (orange/gold theme)
        var accent = new Panel
        {
            Size = new Size(240, 3),
            Location = new Point(0, 0),
            BackColor = accentColor,
        };
        card.Controls.Add(accent);

        var titleLbl = new Label
        {
            Text = title,
            Font = ThemeManager.SmallBoldFont,
            ForeColor = ThemeManager.TextSecondary,
            Location = new Point(20, 18),
            AutoSize = true,
            BackColor = Color.Transparent,
        };
        card.Controls.Add(titleLbl);

        var valueLbl = new Label
        {
            Text = value,
            Font = new Font("Segoe UI", 24, FontStyle.Bold),
            ForeColor = ThemeManager.TextPrimary,
            Location = new Point(18, 42),
            AutoSize = true,
            BackColor = Color.Transparent,
        };
        card.Controls.Add(valueLbl);

        var subtitleLbl = new Label
        {
            Text = subtitle,
            Font = ThemeManager.SmallFont,
            ForeColor = ThemeManager.TextMuted,
            Location = new Point(20, 90),
            AutoSize = true,
            BackColor = Color.Transparent,
        };
        card.Controls.Add(subtitleLbl);

        return (card, valueLbl);
    }

    /// <summary>
    /// Refreshes all dashboard statistics and the recent bills grid.
    /// </summary>
    public void RefreshData()
    {
        try
        {
            _totalCustomersValue.Text = CustomerRepository.GetTotalCount().ToString();
            _totalServicesValue.Text = ServiceRepository.GetTotalCount().ToString();
            _totalBillsValue.Text = BillRepository.GetTotalBillCount().ToString();
            _todayRevenueValue.Text = $"${BillRepository.GetTodayRevenue():N2}";

            // Load recent bills
            _recentBillsGrid.Rows.Clear();
            var recentBills = BillRepository.GetRecentBills(15);
            foreach (var bill in recentBills)
            {
                _recentBillsGrid.Rows.Add(
                    bill.BillNumber,
                    bill.CustomerName,
                    bill.BillDate.ToString("MMM dd, yyyy  hh:mm tt"),
                    $"${bill.Subtotal:N2}",
                    $"${bill.Total:N2}"
                );
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Dashboard refresh error: {ex.Message}");
        }
    }
}
