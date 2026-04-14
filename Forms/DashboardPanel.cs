using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;

namespace desktop_pos.Forms;

/// <summary>
/// Dashboard panel showing key statistics cards and recent bills.
/// Fully responsive — cards auto-resize with large, clear values.
/// </summary>
public class DashboardPanel : UserControl
{
    private Label _totalCustomersValue = null!;
    private Label _totalServicesValue = null!;
    private Label _totalBillsValue = null!;
    private Label _todayRevenueValue = null!;
    private Label _weekRevenueValue = null!;
    private Label _monthRevenueValue = null!;
    private Label _averageBillValue = null!;
    private DataGridView _recentBillsGrid = null!;
    private FlowLayoutPanel _cardsPanel = null!;

    public DashboardPanel()
    {
        this.BackColor = ThemeManager.Background;
        this.DoubleBuffered = true;
        InitializeUI();
        this.Resize += (s, e) => ArrangeCards();
    }

    private void InitializeUI()
    {
        // ─── Welcome Header ───
        var welcomeLabel = new Label
        {
            Text = "Welcome to ABC Graphics POS! Here's your business overview.",
            Font = ThemeManager.BodyFont,
            ForeColor = ThemeManager.TextSecondary,
            Dock = DockStyle.Top,
            Height = 40,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };
        this.Controls.Add(welcomeLabel);

        // ─── Stats Cards Row (responsive) ───
        _cardsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 170,
            BackColor = Color.Transparent,
            WrapContents = false,
            AutoScroll = false,
            Padding = new Padding(0),
        };

        var (card1, val1) = CreateStatCard("👥  Total Customers", "0", "registered", ThemeManager.Info);
        _totalCustomersValue = val1;

        var (card2, val2) = CreateStatCard("✂️  Total Services", "0", "available", ThemeManager.Primary);
        _totalServicesValue = val2;

        var (card3, val3) = CreateStatCard("🧾  Total Bills", "0", "generated", ThemeManager.Accent);
        _totalBillsValue = val3;

        var (card4, val4) = CreateStatCard("💰  Today's Revenue", CurrencyFormatter.Format(0), "earned today", ThemeManager.Success);
        _todayRevenueValue = val4;

        var (card5, val5) = CreateStatCard("📅  This Week Revenue", CurrencyFormatter.Format(0), "Monday to today", ThemeManager.Info);
        _weekRevenueValue = val5;

        var (card6, val6) = CreateStatCard("🗓️  This Month Revenue", CurrencyFormatter.Format(0), "month to date", ThemeManager.Warning);
        _monthRevenueValue = val6;

        _cardsPanel.Controls.AddRange(new Control[] { card1, card2, card3, card4, card5, card6 });
        this.Controls.Add(_cardsPanel);

        // ─── Spacer ───
        var spacer = new Panel { Dock = DockStyle.Top, Height = 20, BackColor = Color.Transparent };
        this.Controls.Add(spacer);

        // ─── Recent Bills Section ───
        var recentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = ThemeManager.Surface,
            Padding = new Padding(22),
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
            Height = 45,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };
        recentPanel.Controls.Add(recentHeader);

        var revenueSummary = new Panel
        {
            Dock = DockStyle.Top,
            Height = 42,
            BackColor = Color.Transparent,
        };

        var avgTitle = ThemeManager.CreateLabel("Average Bill Value:", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        avgTitle.Location = new Point(0, 10);
        revenueSummary.Controls.Add(avgTitle);

        _averageBillValue = ThemeManager.CreateLabel(CurrencyFormatter.Format(0), ThemeManager.SmallBoldFont, ThemeManager.Accent);
        _averageBillValue.Location = new Point(145, 10);
        revenueSummary.Controls.Add(_averageBillValue);

        recentPanel.Controls.Add(revenueSummary);

        _recentBillsGrid = new DataGridView { Dock = DockStyle.Fill };
        ThemeManager.StyleDataGridView(_recentBillsGrid);

        _recentBillsGrid.Columns.Add("BillNumber", "Bill #");
        _recentBillsGrid.Columns.Add("Customer", "Customer");
        _recentBillsGrid.Columns.Add("Date", "Date");
        _recentBillsGrid.Columns.Add("Subtotal", "Subtotal");
        _recentBillsGrid.Columns.Add("Total", "Total");

        recentPanel.Controls.Add(_recentBillsGrid);
        recentPanel.Controls.SetChildIndex(recentHeader, 2);
        recentPanel.Controls.SetChildIndex(revenueSummary, 1);

        this.Controls.Add(recentPanel);

        // Fix Z-order
        this.Controls.SetChildIndex(welcomeLabel, 3);
        this.Controls.SetChildIndex(_cardsPanel, 2);
        this.Controls.SetChildIndex(spacer, 1);
        this.Controls.SetChildIndex(recentPanel, 0);
    }

    /// <summary>
    /// Dynamically sizes stat cards to fill available width equally.
    /// Also repositions internal labels proportionally.
    /// </summary>
    private void ArrangeCards()
    {
        if (_cardsPanel == null || _cardsPanel.Controls.Count == 0) return;
        int gap = 18;
        int count = _cardsPanel.Controls.Count;
        int totalGaps = (count - 1) * gap;
        int cardWidth = (_cardsPanel.ClientSize.Width - totalGaps) / count;
        if (cardWidth < 150) cardWidth = 150;

        int cardHeight = _cardsPanel.ClientSize.Height - 10;
        if (cardHeight < 100) cardHeight = 100;

        foreach (Control c in _cardsPanel.Controls)
        {
            c.Size = new Size(cardWidth, cardHeight);
            c.Margin = new Padding(0, 0, gap, 0);

            // Re-apply rounded corners
            c.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, c.Width, c.Height, 12, 12));

            // Reposition the accent bar width
            if (c.Controls.Count >= 4)
            {
                // accent bar (last in Controls since we added it first)
                var accent = c.Controls[c.Controls.Count - 1];
                if (accent is Panel accentPanel && accentPanel.Height <= 6)
                {
                    accentPanel.Width = cardWidth;
                }

                // Reposition subtitle label to bottom of card
                var subtitleLbl = c.Controls[0]; // first added = last in Z-order
                if (subtitleLbl is Label stl)
                {
                    stl.Location = new Point(22, cardHeight - 32);
                }
            }
        }

        // Remove margin from last card
        _cardsPanel.Controls[count - 1].Margin = new Padding(0);
    }

    private (Panel card, Label valueLabel) CreateStatCard(string title, string value, string subtitle, Color accentColor)
    {
        var card = new Panel
        {
            Size = new Size(260, 140),
            BackColor = ThemeManager.Card,
            Margin = new Padding(0, 0, 18, 0),
        };
        card.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, card.Width, card.Height, 12, 12));

        // Thicker accent bar at top for visibility
        var accent = new Panel
        {
            Size = new Size(card.Width, 5),
            Location = new Point(0, 0),
            BackColor = accentColor,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
        };
        card.Controls.Add(accent);

        var titleLbl = new Label
        {
            Text = title,
            Font = ThemeManager.SmallBoldFont,
            ForeColor = ThemeManager.TextSecondary,
            Location = new Point(22, 20),
            AutoSize = true,
            BackColor = Color.Transparent,
        };
        card.Controls.Add(titleLbl);

        var valueLbl = new Label
        {
            Text = value,
            Font = new Font("Segoe UI", 28, FontStyle.Bold),
            ForeColor = ThemeManager.TextPrimary,
            Location = new Point(20, 48),
            AutoSize = true,
            BackColor = Color.Transparent,
        };
        card.Controls.Add(valueLbl);

        var subtitleLbl = new Label
        {
            Text = subtitle,
            Font = ThemeManager.SmallFont,
            ForeColor = ThemeManager.TextMuted,
            Location = new Point(22, 108),
            AutoSize = true,
            BackColor = Color.Transparent,
        };
        card.Controls.Add(subtitleLbl);

        return (card, valueLbl);
    }

    public void RefreshData()
    {
        try
        {
            _totalCustomersValue.Text = CustomerRepository.GetTotalCount().ToString();
            _totalServicesValue.Text = ServiceRepository.GetTotalCount().ToString();
            _totalBillsValue.Text = BillRepository.GetTotalBillCount().ToString();

            var today = DateTime.Today;
            var dayOffset = ((int)today.DayOfWeek + 6) % 7;
            var weekStart = today.AddDays(-dayOffset);
            var monthStart = new DateTime(today.Year, today.Month, 1);

            _todayRevenueValue.Text = CurrencyFormatter.Format(BillRepository.GetTodayRevenue());
            _weekRevenueValue.Text = CurrencyFormatter.Format(BillRepository.GetRevenueByDateRange(weekStart, today));
            _monthRevenueValue.Text = CurrencyFormatter.Format(BillRepository.GetRevenueByDateRange(monthStart, today));
            _averageBillValue.Text = CurrencyFormatter.Format(BillRepository.GetAverageBillValue());

            _recentBillsGrid.Rows.Clear();
            var recentBills = BillRepository.GetRecentBills(15);
            foreach (var bill in recentBills)
            {
                _recentBillsGrid.Rows.Add(
                    bill.BillNumber,
                    bill.CustomerName,
                    bill.BillDate.ToString("MMM dd, yyyy  hh:mm tt"),
                    CurrencyFormatter.Format(bill.Subtotal),
                    CurrencyFormatter.Format(bill.Total)
                );
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Dashboard refresh error: {ex.Message}");
        }
    }
}
