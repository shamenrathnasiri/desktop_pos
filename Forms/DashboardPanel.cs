using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;

namespace desktop_pos.Forms;

public class DashboardPanel : UserControl
{
    private Label _todaySalesValue = null!;
    private Label _todayRevenueValue = null!;
    private Label _totalProductsValue = null!;
    private Label _lowStockValue = null!;
    private DataGridView _recentSalesGrid = null!;
    private string _currency = "LKR";

    public DashboardPanel()
    {
        this.BackColor = ThemeManager.Background;
        this.DoubleBuffered = true;
        _currency = Data.DatabaseHelper.GetSetting("Currency") ?? "LKR";
        InitializeUI();
    }

    private void InitializeUI()
    {
        // ─── Welcome Header ───
        var welcomeLabel = new Label
        {
            Text = "Welcome back! Here's your store overview.",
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

        // Card 1: Today's Sales
        var (card1, val1) = CreateStatCard("Today's Sales", "0", "transactions", ThemeManager.Primary);
        _todaySalesValue = val1;

        // Card 2: Today's Revenue
        var (card2, val2) = CreateStatCard("Today's Revenue", $"{_currency} 0.00", "earned today", ThemeManager.Accent);
        _todayRevenueValue = val2;

        // Card 3: Total Products
        var (card3, val3) = CreateStatCard("Total Products", "0", "active items", ThemeManager.Info);
        _totalProductsValue = val3;

        // Card 4: Low Stock
        var (card4, val4) = CreateStatCard("Low Stock", "0", "items need restock", ThemeManager.Warning);
        _lowStockValue = val4;

        cardsPanel.Controls.AddRange(new Control[] { card1, card2, card3, card4 });
        this.Controls.Add(cardsPanel);

        // ─── Spacer ───
        var spacer = new Panel { Dock = DockStyle.Top, Height = 20, BackColor = Color.Transparent };
        this.Controls.Add(spacer);

        // ─── Recent Sales Section ───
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
            Text = "📋  Recent Sales",
            Font = ThemeManager.TitleFont,
            ForeColor = ThemeManager.TextPrimary,
            Dock = DockStyle.Top,
            Height = 40,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };
        recentPanel.Controls.Add(recentHeader);

        _recentSalesGrid = new DataGridView { Dock = DockStyle.Fill };
        ThemeManager.StyleDataGridView(_recentSalesGrid);

        _recentSalesGrid.Columns.Add("Invoice", "Invoice #");
        _recentSalesGrid.Columns.Add("Customer", "Customer");
        _recentSalesGrid.Columns.Add("Items", "Items");
        _recentSalesGrid.Columns.Add("Total", "Total");
        _recentSalesGrid.Columns.Add("Payment", "Payment");
        _recentSalesGrid.Columns.Add("Date", "Date");

        _recentSalesGrid.Columns["Items"]!.Width = 60;
        _recentSalesGrid.Columns["Payment"]!.Width = 80;

        recentPanel.Controls.Add(_recentSalesGrid);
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

        // Accent bar on top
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

    public void RefreshData()
    {
        try
        {
            _todaySalesValue.Text = SaleRepository.GetTodaySalesCount().ToString();
            _todayRevenueValue.Text = $"{_currency} {SaleRepository.GetTodayRevenue():N2}";
            _totalProductsValue.Text = ProductRepository.GetTotalCount().ToString();

            var lowStock = ProductRepository.GetLowStockCount();
            var outOfStock = ProductRepository.GetOutOfStockCount();
            _lowStockValue.Text = (lowStock + outOfStock).ToString();

            // Load recent sales
            _recentSalesGrid.Rows.Clear();
            var recentSales = SaleRepository.GetRecentSales(10);
            foreach (var sale in recentSales)
            {
                _recentSalesGrid.Rows.Add(
                    sale.InvoiceNumber,
                    sale.CustomerName ?? "Walk-in",
                    sale.Items.Count > 0 ? sale.Items.Count.ToString() : "-",
                    $"{_currency} {sale.TotalAmount:N2}",
                    sale.PaymentMethod,
                    sale.SaleDate.ToString("MMM dd, hh:mm tt")
                );
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Dashboard refresh error: {ex.Message}");
        }
    }
}
