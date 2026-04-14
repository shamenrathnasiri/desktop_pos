using desktop_pos.Data;
using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;
using desktop_pos.Models;
using System.Drawing.Printing;

namespace desktop_pos.Forms;

/// <summary>
/// Bill/Invoice creation panel. Supports customer selection, adding/removing services,
/// auto-calculation, printing, and saving to database.
/// Fully responsive with proportional SplitContainer and high-contrast UI.
/// </summary>
public class BillPanel : UserControl
{
    // ─── Controls ───
    private ComboBox _cmbCustomer = null!;
    private DataGridView _dgvAvailableServices = null!;
    private DataGridView _dgvBillItems = null!;
    private Label _lblSubtotal = null!;
    private Label _lblTotal = null!;
    private Label _lblBillNumber = null!;
    private Label _lblBillDate = null!;
    private Button _btnAddToBill = null!;
    private Button _btnRemoveFromBill = null!;
    private Button _btnSaveBill = null!;
    private Button _btnPrintBill = null!;
    private Button _btnNewBill = null!;

    // ─── State ───
    private List<BillItem> _currentBillItems = new();
    private string _currentBillNumber = "";
    private Bill? _lastSavedBill = null;

    /// <summary>
    /// Event raised when a bill is saved, so the main form can refresh the dashboard.
    /// </summary>
    public event Action? BillSaved;

    public BillPanel()
    {
        this.BackColor = ThemeManager.Background;
        this.DoubleBuffered = true;
        InitializeUI();
        StartNewBill();
    }

    private void InitializeUI()
    {
        // ═══════════════════════════════════════════════════
        // MAIN LAYOUT: SplitContainer for proportional Left | Right
        // ═══════════════════════════════════════════════════

        var splitter = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            BackColor = ThemeManager.Background,
            SplitterWidth = 15,
            BorderStyle = BorderStyle.None,
            SplitterDistance = 500,
        };
        splitter.Paint += (s, e) =>
        {
            e.Graphics.Clear(ThemeManager.Background);
        };

        // ═══════════════════════════════════════════════════
        //  LEFT PANEL: Available Services
        // ═══════════════════════════════════════════════════
        var leftPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = ThemeManager.Surface,
            Padding = new Padding(22),
        };
        leftPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, leftPanel.Width, leftPanel.Height, 12, 12));
        leftPanel.SizeChanged += (s, e) =>
            leftPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, leftPanel.Width, leftPanel.Height, 12, 12));

        var svcHeader = ThemeManager.CreateLabel("✂️  Available Services", ThemeManager.TitleFont, ThemeManager.Primary);
        svcHeader.Dock = DockStyle.Top;
        svcHeader.Height = 40;
        svcHeader.TextAlign = ContentAlignment.MiddleLeft;
        leftPanel.Controls.Add(svcHeader);

        var svcHintLabel = ThemeManager.CreateLabel("Select a service and click 'Add to Bill' below", ThemeManager.SmallFont, ThemeManager.TextMuted);
        svcHintLabel.Dock = DockStyle.Top;
        svcHintLabel.Height = 28;
        leftPanel.Controls.Add(svcHintLabel);

        _dgvAvailableServices = new DataGridView { Dock = DockStyle.Fill };
        ThemeManager.StyleDataGridView(_dgvAvailableServices);

        _dgvAvailableServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Width = 50 });
        _dgvAvailableServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Service Name" });
        _dgvAvailableServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Price", Width = 110 });
        _dgvAvailableServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "Description", HeaderText = "Description" });

        leftPanel.Controls.Add(_dgvAvailableServices);

        // Add to bill button at bottom
        _btnAddToBill = ThemeManager.CreateButton("➕  Add to Bill  →", ThemeManager.Primary, 220, 46);
        _btnAddToBill.Dock = DockStyle.Bottom;
        _btnAddToBill.Click += BtnAddToBill_Click;
        leftPanel.Controls.Add(_btnAddToBill);

        splitter.Panel1.Controls.Add(leftPanel);

        // ═══════════════════════════════════════════════════
        //  RIGHT PANEL: Current Bill
        // ═══════════════════════════════════════════════════
        var rightPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = ThemeManager.Surface,
            Padding = new Padding(22),
        };
        rightPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, rightPanel.Width, rightPanel.Height, 12, 12));
        rightPanel.SizeChanged += (s, e) =>
            rightPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, rightPanel.Width, rightPanel.Height, 12, 12));

        // Bill header info
        var billHeaderPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 65,
            BackColor = Color.Transparent,
        };

        _lblBillNumber = ThemeManager.CreateLabel("INV-0000", ThemeManager.SubHeaderFont, ThemeManager.Primary);
        _lblBillNumber.Location = new Point(0, 5);
        billHeaderPanel.Controls.Add(_lblBillNumber);

        _lblBillDate = ThemeManager.CreateLabel(DateTime.Now.ToString("MMM dd, yyyy  hh:mm tt"), ThemeManager.SmallFont, ThemeManager.TextSecondary);
        _lblBillDate.Location = new Point(0, 38);
        billHeaderPanel.Controls.Add(_lblBillDate);

        rightPanel.Controls.Add(billHeaderPanel);

        // Customer selection — responsive
        var custPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = Color.Transparent,
        };

        var lblCust = ThemeManager.CreateLabel("Customer:", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        lblCust.Dock = DockStyle.Top;
        lblCust.Height = 26;
        custPanel.Controls.Add(lblCust);

        _cmbCustomer = ThemeManager.CreateComboBox(370);
        _cmbCustomer.Dock = DockStyle.Top;
        _cmbCustomer.Height = ThemeManager.InputHeight;
        custPanel.Controls.Add(_cmbCustomer);

        custPanel.Controls.SetChildIndex(lblCust, 1);
        custPanel.Controls.SetChildIndex(_cmbCustomer, 0);

        rightPanel.Controls.Add(custPanel);

        // Bill Items Grid heading
        var billItemsLabel = ThemeManager.CreateLabel("🧾  Bill Items", ThemeManager.TitleFont, ThemeManager.Primary);
        billItemsLabel.Dock = DockStyle.Top;
        billItemsLabel.Height = 38;
        billItemsLabel.TextAlign = ContentAlignment.MiddleLeft;
        rightPanel.Controls.Add(billItemsLabel);

        _dgvBillItems = new DataGridView { Dock = DockStyle.Fill };
        ThemeManager.StyleDataGridView(_dgvBillItems);

        _dgvBillItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "ServiceName", HeaderText = "Service" });
        _dgvBillItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Price", Width = 90 });
        _dgvBillItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "Qty", HeaderText = "Qty", Width = 60 });
        _dgvBillItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "LineTotal", HeaderText = "Total", Width = 90 });

        rightPanel.Controls.Add(_dgvBillItems);

        // Remove from bill button
        _btnRemoveFromBill = ThemeManager.CreateButton("❌  Remove Selected", ThemeManager.Danger, 370, 38);
        _btnRemoveFromBill.Dock = DockStyle.Bottom;
        _btnRemoveFromBill.Click += BtnRemoveFromBill_Click;
        rightPanel.Controls.Add(_btnRemoveFromBill);

        // Totals section — clear, large numbers
        var totalsPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 85,
            BackColor = ThemeManager.Card,
            Padding = new Padding(18, 12, 18, 12),
        };
        totalsPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, totalsPanel.Width, totalsPanel.Height, 8, 8));
        totalsPanel.SizeChanged += (s, e) =>
            totalsPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, totalsPanel.Width, totalsPanel.Height, 8, 8));

        // Subtotal row
        var lblSubtotalTitle = ThemeManager.CreateLabel("Subtotal:", ThemeManager.BodyFont, ThemeManager.TextSecondary);
        lblSubtotalTitle.Location = new Point(18, 12);
        totalsPanel.Controls.Add(lblSubtotalTitle);

        _lblSubtotal = ThemeManager.CreateLabel(CurrencyFormatter.Format(0), ThemeManager.BodyBoldFont, ThemeManager.TextPrimary);
        _lblSubtotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _lblSubtotal.Location = new Point(totalsPanel.Width - 120, 12);
        totalsPanel.Controls.Add(_lblSubtotal);

        // Total row — big and bright
        var lblTotalTitle = ThemeManager.CreateLabel("TOTAL:", new Font("Segoe UI", 14, FontStyle.Bold), ThemeManager.Accent);
        lblTotalTitle.Location = new Point(18, 42);
        totalsPanel.Controls.Add(lblTotalTitle);

        _lblTotal = ThemeManager.CreateLabel(CurrencyFormatter.Format(0), new Font("Segoe UI", 18, FontStyle.Bold), ThemeManager.Accent);
        _lblTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _lblTotal.Location = new Point(totalsPanel.Width - 150, 38);
        totalsPanel.Controls.Add(_lblTotal);

        rightPanel.Controls.Add(totalsPanel);

        // Bottom buttons — responsive FlowLayoutPanel
        var bottomBtnPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 55,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 8, 0, 0),
            WrapContents = true,
        };

        _btnSaveBill = ThemeManager.CreateButton("💾  Save Bill", ThemeManager.Success, 130, 42);
        _btnSaveBill.Margin = new Padding(0, 0, 8, 0);
        _btnSaveBill.Click += BtnSaveBill_Click;
        bottomBtnPanel.Controls.Add(_btnSaveBill);

        _btnPrintBill = ThemeManager.CreateButton("🖨️  Print", ThemeManager.Info, 120, 42);
        _btnPrintBill.Margin = new Padding(0, 0, 8, 0);
        _btnPrintBill.Click += BtnPrintBill_Click;
        bottomBtnPanel.Controls.Add(_btnPrintBill);

        _btnNewBill = ThemeManager.CreateButton("📄  New Bill", ThemeManager.Primary, 130, 42);
        _btnNewBill.Margin = new Padding(0, 0, 8, 0);
        _btnNewBill.Click += (s, e) => StartNewBill();
        bottomBtnPanel.Controls.Add(_btnNewBill);

        rightPanel.Controls.Add(bottomBtnPanel);

        splitter.Panel2.Controls.Add(rightPanel);

        // Set initial splitter ratio
        this.Controls.Add(splitter);
        splitter.SplitterDistance = (int)(splitter.Width * 0.55);
        splitter.Resize += (s, e) =>
        {
            if (splitter.Width > 0)
            {
                try { splitter.SplitterDistance = (int)(splitter.Width * 0.55); }
                catch { }
            }
        };

        // Fix Z-order for right panel dock children
        rightPanel.Controls.SetChildIndex(billHeaderPanel, rightPanel.Controls.Count - 1);
        rightPanel.Controls.SetChildIndex(custPanel, rightPanel.Controls.Count - 2);
        rightPanel.Controls.SetChildIndex(billItemsLabel, rightPanel.Controls.Count - 3);
    }

    /// <summary>
    /// Resets the current bill after the database has been cleared.
    /// </summary>
    public void ResetForDatabaseClear()
    {
        StartNewBill();
    }

    /// <summary>
    /// Starts a fresh bill - clears items, generates new bill number.
    /// </summary>
    private void StartNewBill()
    {
        _currentBillItems.Clear();
        _currentBillNumber = DatabaseHelper.GenerateBillNumber();
        _lblBillNumber.Text = _currentBillNumber;
        _lblBillDate.Text = DateTime.Now.ToString("MMM dd, yyyy  hh:mm tt");
        _lastSavedBill = null;
        RefreshBillItemsGrid();
        UpdateTotals();
        LoadCustomers();
        LoadAvailableServices();
    }

    /// <summary>
    /// Load all customers into the dropdown.
    /// </summary>
    private void LoadCustomers()
    {
        _cmbCustomer.Items.Clear();
        var customers = CustomerRepository.GetAll();
        foreach (var c in customers)
        {
            _cmbCustomer.Items.Add(new CustomerComboItem(c.Id, c.Name));
        }
        if (_cmbCustomer.Items.Count > 0)
            _cmbCustomer.SelectedIndex = 0;
    }

    /// <summary>
    /// Load all services into the available services grid.
    /// </summary>
    private void LoadAvailableServices()
    {
        _dgvAvailableServices.Rows.Clear();
        var services = ServiceRepository.GetAll();
        foreach (var s in services)
        {
            _dgvAvailableServices.Rows.Add(s.Id, s.Name, CurrencyFormatter.Format(s.Price), s.Description);
        }
    }

    /// <summary>
    /// Refresh services and customers (called from MainForm on navigation).
    /// </summary>
    public void RefreshData()
    {
        LoadCustomers();
        LoadAvailableServices();
    }

    private void BtnAddToBill_Click(object? sender, EventArgs e)
    {
        if (_dgvAvailableServices.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select a service to add.", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var row = _dgvAvailableServices.SelectedRows[0];
        var serviceId = Convert.ToInt32(row.Cells["Id"].Value);
        var serviceName = row.Cells["Name"].Value?.ToString() ?? "";
        var priceText = row.Cells["Price"].Value?.ToString();
        CurrencyFormatter.TryParse(priceText, out var price);

        // Check if service already in bill – increment quantity
        var existing = _currentBillItems.FirstOrDefault(x => x.ServiceId == serviceId);
        if (existing != null)
        {
            existing.Quantity++;
        }
        else
        {
            _currentBillItems.Add(new BillItem
            {
                ServiceId = serviceId,
                ServiceName = serviceName,
                Price = price,
                Quantity = 1,
            });
        }

        RefreshBillItemsGrid();
        UpdateTotals();
    }

    private void BtnRemoveFromBill_Click(object? sender, EventArgs e)
    {
        if (_dgvBillItems.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select an item to remove.", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var rowIndex = _dgvBillItems.SelectedRows[0].Index;
        if (rowIndex >= 0 && rowIndex < _currentBillItems.Count)
        {
            _currentBillItems.RemoveAt(rowIndex);
            RefreshBillItemsGrid();
            UpdateTotals();
        }
    }

    private void RefreshBillItemsGrid()
    {
        _dgvBillItems.Rows.Clear();
        foreach (var item in _currentBillItems)
        {
            var lineTotal = item.Price * item.Quantity;
            _dgvBillItems.Rows.Add(item.ServiceName, CurrencyFormatter.Format(item.Price), item.Quantity, CurrencyFormatter.Format(lineTotal));
        }
    }

    private void UpdateTotals()
    {
        decimal subtotal = _currentBillItems.Sum(x => x.Price * x.Quantity);
        _lblSubtotal.Text = CurrencyFormatter.Format(subtotal);
        _lblTotal.Text = CurrencyFormatter.Format(subtotal);
    }

    private void BtnSaveBill_Click(object? sender, EventArgs e)
    {
        if (_currentBillItems.Count == 0)
        {
            MessageBox.Show("Please add at least one service to the bill.", "Empty Bill",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_cmbCustomer.SelectedItem is not CustomerComboItem selectedCustomer)
        {
            MessageBox.Show("Please select a customer.", "No Customer",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            decimal subtotal = _currentBillItems.Sum(x => x.Price * x.Quantity);
            var bill = new Bill
            {
                BillNumber = _currentBillNumber,
                CustomerId = selectedCustomer.Id,
                CustomerName = selectedCustomer.Name,
                BillDate = DateTime.Now,
                Subtotal = subtotal,
                Total = subtotal,
                Items = _currentBillItems.Select(x => new BillItem
                {
                    ServiceId = x.ServiceId,
                    ServiceName = x.ServiceName,
                    Price = x.Price,
                    Quantity = x.Quantity,
                }).ToList(),
            };

            var billId = BillRepository.SaveBill(bill);
            bill.Id = billId;
            _lastSavedBill = bill;

            MessageBox.Show($"Bill {_currentBillNumber} saved successfully! ✅\nTotal: {CurrencyFormatter.Format(subtotal)}",
                "Bill Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            BillSaved?.Invoke();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving bill: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnPrintBill_Click(object? sender, EventArgs e)
    {
        if (_currentBillItems.Count == 0 && _lastSavedBill == null)
        {
            MessageBox.Show("No bill to print. Please add items and save first.", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            var printDoc = new PrintDocument();
            printDoc.DocumentName = $"Bill-{_currentBillNumber}";
            printDoc.PrintPage += PrintDoc_PrintPage;

            var preview = new PrintPreviewDialog
            {
                Document = printDoc,
                Width = 600,
                Height = 800,
                Text = $"Print Preview - {_currentBillNumber}",
            };

            preview.ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error preparing print: {ex.Message}", "Print Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PrintDoc_PrintPage(object? sender, PrintPageEventArgs e)
    {
        if (e.Graphics == null) return;

        var g = e.Graphics;
        float y = 40;
        float leftMargin = 50;
        float pageWidth = e.PageBounds.Width - 100;

        var titleFont = new Font("Segoe UI", 18, FontStyle.Bold);
        var headerFont = new Font("Segoe UI", 11, FontStyle.Bold);
        var bodyFont = new Font("Segoe UI", 10);
        var smallFont = new Font("Segoe UI", 9);

        g.DrawString("ABC GRAPHICS — CREATIVITY BEYOND LIMITS!", titleFont, Brushes.Black, leftMargin, y);
        y += 35;
        g.DrawString($"Bill Number: {_currentBillNumber}", headerFont, Brushes.Black, leftMargin, y);
        y += 22;
        g.DrawString($"Date: {DateTime.Now:MMMM dd, yyyy  hh:mm tt}", bodyFont, Brushes.DarkGray, leftMargin, y);
        y += 22;

        var customerName = (_cmbCustomer.SelectedItem as CustomerComboItem)?.Name ?? "Walk-in Customer";
        g.DrawString($"Customer: {customerName}", bodyFont, Brushes.Black, leftMargin, y);
        y += 30;

        g.DrawLine(new Pen(Color.Black, 1.5f), leftMargin, y, leftMargin + pageWidth, y);
        y += 10;

        g.DrawString("Service", headerFont, Brushes.Black, leftMargin, y);
        g.DrawString("Price", headerFont, Brushes.Black, leftMargin + 250, y);
        g.DrawString("Qty", headerFont, Brushes.Black, leftMargin + 350, y);
        g.DrawString("Total", headerFont, Brushes.Black, leftMargin + 420, y);
        y += 25;

        g.DrawLine(Pens.Gray, leftMargin, y, leftMargin + pageWidth, y);
        y += 8;

        var items = _lastSavedBill?.Items ?? _currentBillItems;
        foreach (var item in items)
        {
            var lineTotal = item.Price * item.Quantity;
            g.DrawString(item.ServiceName, bodyFont, Brushes.Black, leftMargin, y);
            g.DrawString(CurrencyFormatter.Format(item.Price), bodyFont, Brushes.Black, leftMargin + 250, y);
            g.DrawString(item.Quantity.ToString(), bodyFont, Brushes.Black, leftMargin + 360, y);
            g.DrawString(CurrencyFormatter.Format(lineTotal), bodyFont, Brushes.Black, leftMargin + 420, y);
            y += 22;
        }

        y += 5;
        g.DrawLine(new Pen(Color.Black, 1.5f), leftMargin, y, leftMargin + pageWidth, y);
        y += 12;

        decimal subtotal = items.Sum(x => x.Price * x.Quantity);
        g.DrawString("Subtotal:", headerFont, Brushes.Black, leftMargin + 300, y);
        g.DrawString(CurrencyFormatter.Format(subtotal), headerFont, Brushes.Black, leftMargin + 420, y);
        y += 28;

        var totalFont = new Font("Segoe UI", 14, FontStyle.Bold);
        g.DrawString("TOTAL:", totalFont, Brushes.Black, leftMargin + 280, y);
        g.DrawString(CurrencyFormatter.Format(subtotal), totalFont, Brushes.Black, leftMargin + 400, y);
        y += 40;

        g.DrawLine(Pens.Gray, leftMargin, y, leftMargin + pageWidth, y);
        y += 15;
        g.DrawString("Thank you for your business!", new Font("Segoe UI", 10, FontStyle.Italic), Brushes.Gray,
            leftMargin + (pageWidth / 2) - 80, y);

        e.HasMorePages = false;
    }

    /// <summary>
    /// Helper class for customer dropdown items.
    /// </summary>
    private class CustomerComboItem
    {
        public int Id { get; }
        public string Name { get; }

        public CustomerComboItem(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public override string ToString() => Name;
    }
}
