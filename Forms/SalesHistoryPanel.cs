using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;
using desktop_pos.Models;

namespace desktop_pos.Forms;

public class SalesHistoryPanel : UserControl
{
    private DataGridView _grid = null!;
    private TextBox _searchBox = null!;
    private DateTimePicker _fromDate = null!;
    private DateTimePicker _toDate = null!;
    private string _currency = "LKR";

    public SalesHistoryPanel()
    {
        _currency = Data.DatabaseHelper.GetSetting("Currency") ?? "LKR";
        this.BackColor = ThemeManager.Background;
        this.DoubleBuffered = true;
        InitializeUI();
    }

    private void InitializeUI()
    {
        var topBar = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.Transparent };

        _searchBox = ThemeManager.CreateSearchBox("Search invoice...", 200);
        _searchBox.Location = new Point(0, 6);
        _searchBox.TextChanged += (s, e) => RefreshData();
        topBar.Controls.Add(_searchBox);

        var fromLbl = ThemeManager.CreateLabel("From:", ThemeManager.SmallFont, ThemeManager.TextSecondary);
        fromLbl.Location = new Point(215, 12); topBar.Controls.Add(fromLbl);
        _fromDate = new DateTimePicker { Location = new Point(255, 8), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) };
        _fromDate.ValueChanged += (s, e) => RefreshData();
        topBar.Controls.Add(_fromDate);

        var toLbl = ThemeManager.CreateLabel("To:", ThemeManager.SmallFont, ThemeManager.TextSecondary);
        toLbl.Location = new Point(395, 12); topBar.Controls.Add(toLbl);
        _toDate = new DateTimePicker { Location = new Point(420, 8), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
        _toDate.ValueChanged += (s, e) => RefreshData();
        topBar.Controls.Add(_toDate);

        this.Controls.Add(topBar);

        var gridPanel = new Panel { Dock = DockStyle.Fill, BackColor = ThemeManager.Surface, Padding = new Padding(1) };
        _grid = new DataGridView { Dock = DockStyle.Fill };
        ThemeManager.StyleDataGridView(_grid);
        _grid.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Width = 50 },
            new DataGridViewTextBoxColumn { Name = "Invoice", HeaderText = "Invoice #", Width = 160 },
            new DataGridViewTextBoxColumn { Name = "Customer", HeaderText = "Customer" },
            new DataGridViewTextBoxColumn { Name = "Items", HeaderText = "Items", Width = 60 },
            new DataGridViewTextBoxColumn { Name = "SubTotal", HeaderText = "Subtotal", Width = 110 },
            new DataGridViewTextBoxColumn { Name = "Discount", HeaderText = "Discount", Width = 90 },
            new DataGridViewTextBoxColumn { Name = "Total", HeaderText = "Total", Width = 110 },
            new DataGridViewTextBoxColumn { Name = "Payment", HeaderText = "Payment", Width = 80 },
            new DataGridViewTextBoxColumn { Name = "Cashier", HeaderText = "Cashier", Width = 100 },
            new DataGridViewTextBoxColumn { Name = "Date", HeaderText = "Date", Width = 140 },
        });
        _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ShowSaleDetail((int)_grid.Rows[e.RowIndex].Cells["Id"].Value); };
        gridPanel.Controls.Add(_grid);
        this.Controls.Add(gridPanel);
        this.Controls.SetChildIndex(topBar, 1);
        this.Controls.SetChildIndex(gridPanel, 0);
    }

    public void RefreshData()
    {
        _grid.Rows.Clear();
        var sales = SaleRepository.GetAll(_fromDate?.Value, _toDate?.Value, _searchBox?.Text.Trim() ?? "");
        foreach (var s in sales)
        {
            _grid.Rows.Add(s.Id, s.InvoiceNumber, s.CustomerName ?? "Walk-in", "-",
                $"{_currency} {s.SubTotal:N2}", s.DiscountAmount > 0 ? $"-{_currency} {s.DiscountAmount:N2}" : "-",
                $"{_currency} {s.TotalAmount:N2}", s.PaymentMethod, s.UserName, s.SaleDate.ToString("MMM dd, hh:mm tt"));
        }
    }

    private void ShowSaleDetail(int saleId)
    {
        var sale = SaleRepository.GetById(saleId);
        if (sale == null) return;

        var dlg = new Form { Text = $"Sale Detail - {sale.InvoiceNumber}", Size = new Size(550, 500), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = ThemeManager.Surface, ForeColor = ThemeManager.TextPrimary };

        var info = $"Invoice: {sale.InvoiceNumber}\nDate: {sale.SaleDate:g}\nCustomer: {sale.CustomerName ?? "Walk-in"}\nCashier: {sale.UserName}\nPayment: {sale.PaymentMethod}\n";
        var infoLbl = new Label { Text = info, Font = ThemeManager.BodyFont, ForeColor = ThemeManager.TextSecondary, Location = new Point(20, 15), AutoSize = true, BackColor = Color.Transparent };
        dlg.Controls.Add(infoLbl);

        var itemsGrid = new DataGridView { Location = new Point(20, 130), Size = new Size(495, 220) };
        ThemeManager.StyleDataGridView(itemsGrid);
        itemsGrid.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { Name = "Product", HeaderText = "Product" },
            new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Unit Price", Width = 100 },
            new DataGridViewTextBoxColumn { Name = "Qty", HeaderText = "Qty", Width = 50 },
            new DataGridViewTextBoxColumn { Name = "Total", HeaderText = "Total", Width = 100 },
        });
        foreach (var item in sale.Items)
            itemsGrid.Rows.Add(item.ProductName, $"{_currency} {item.UnitPrice:N2}", item.Quantity, $"{_currency} {item.Total:N2}");
        dlg.Controls.Add(itemsGrid);

        var totals = $"Subtotal: {_currency} {sale.SubTotal:N2}\nDiscount: -{_currency} {sale.DiscountAmount:N2}\nTax: {_currency} {sale.TaxAmount:N2}\nTotal: {_currency} {sale.TotalAmount:N2}\nPaid: {_currency} {sale.PaidAmount:N2}\nChange: {_currency} {sale.ChangeAmount:N2}";
        var totalsLbl = new Label { Text = totals, Font = ThemeManager.BodyBoldFont, ForeColor = ThemeManager.Accent, Location = new Point(20, 360), AutoSize = true, BackColor = Color.Transparent };
        dlg.Controls.Add(totalsLbl);

        dlg.ShowDialog();
    }
}
