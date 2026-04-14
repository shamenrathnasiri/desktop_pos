using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;
using desktop_pos.Models;

namespace desktop_pos.Forms;

/// <summary>
/// Services management panel with full CRUD, search, and price formatting.
/// Fully responsive with high-contrast, large readable text.
/// </summary>
public class ServicesPanel : UserControl
{
    private TextBox _txtName = null!;
    private NumericUpDown _nudPrice = null!;
    private TextBox _txtDescription = null!;
    private TextBox _txtSearch = null!;
    private DataGridView _dgvServices = null!;
    private Button _btnAdd = null!;
    private Button _btnEdit = null!;
    private Button _btnDelete = null!;
    private Button _btnClear = null!;
    private int _selectedServiceId = 0;

    public ServicesPanel()
    {
        this.BackColor = ThemeManager.Background;
        this.DoubleBuffered = true;
        InitializeUI();
    }

    private void InitializeUI()
    {
        // ═══════════════════════════════════════════════════
        // TOP SECTION: Form fields using TableLayout
        // ═══════════════════════════════════════════════════
        var topPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 280,
            BackColor = ThemeManager.Surface,
            Padding = new Padding(25, 18, 25, 12),
        };
        topPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, topPanel.Width, topPanel.Height, 12, 12));
        topPanel.SizeChanged += (s, e) =>
            topPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, topPanel.Width, topPanel.Height, 12, 12));

        var sectionTitle = ThemeManager.CreateLabel("✂️  Service Information", ThemeManager.TitleFont, ThemeManager.Primary);
        sectionTitle.Dock = DockStyle.Top;
        sectionTitle.Height = 35;
        topPanel.Controls.Add(sectionTitle);

        // ─── Form Table ───
        var formTable = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 145,
            ColumnCount = 4,
            RowCount = 2,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 8, 0, 0),
        };
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        formTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        formTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        // Row 0: Name + Price
        var namePanel = CreateFieldPanel("Service Name *", out _txtName, "Enter service name");
        formTable.Controls.Add(namePanel, 0, 0);
        formTable.SetColumnSpan(namePanel, 2);

        var pricePanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 15, 8),
        };
        var priceLbl = ThemeManager.CreateLabel("Price (Rs.) *", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        priceLbl.Dock = DockStyle.Top;
        priceLbl.Height = 26;
        _nudPrice = ThemeManager.CreateNumericUpDown(0, 99999, 2, 100);
        _nudPrice.Dock = DockStyle.Top;
        pricePanel.Controls.Add(_nudPrice);
        pricePanel.Controls.Add(priceLbl);
        formTable.Controls.Add(pricePanel, 2, 0);
        formTable.SetColumnSpan(pricePanel, 2);

        // Row 1: Description (full width)
        var descPanel = CreateFieldPanel("Description", out _txtDescription, "Enter service description");
        formTable.Controls.Add(descPanel, 0, 1);
        formTable.SetColumnSpan(descPanel, 4);

        topPanel.Controls.Add(formTable);

        // ─── Action Buttons ───
        var btnFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = Color.Transparent,
            WrapContents = true,
            Padding = new Padding(0, 5, 0, 0),
        };

        _btnAdd = ThemeManager.CreateButton("➕  Add Service", ThemeManager.Success, 150);
        _btnAdd.Click += BtnAdd_Click;
        _btnAdd.Margin = new Padding(0, 0, 10, 0);

        _btnEdit = ThemeManager.CreateButton("✏️  Update", ThemeManager.Info, 135);
        _btnEdit.Click += BtnEdit_Click;
        _btnEdit.Enabled = false;
        _btnEdit.Margin = new Padding(0, 0, 10, 0);

        _btnDelete = ThemeManager.CreateButton("❌  Delete", ThemeManager.Danger, 135);
        _btnDelete.Click += BtnDelete_Click;
        _btnDelete.Enabled = false;
        _btnDelete.Margin = new Padding(0, 0, 10, 0);

        _btnClear = ThemeManager.CreateButton("🔄  Clear", ThemeManager.Card, 120);
        _btnClear.Click += (s, e) => ClearForm();
        _btnClear.Margin = new Padding(0, 0, 10, 0);

        btnFlow.Controls.AddRange(new Control[] { _btnAdd, _btnEdit, _btnDelete, _btnClear });
        topPanel.Controls.Add(btnFlow);

        topPanel.Controls.SetChildIndex(sectionTitle, 2);
        topPanel.Controls.SetChildIndex(formTable, 1);
        topPanel.Controls.SetChildIndex(btnFlow, 0);

        this.Controls.Add(topPanel);

        // ═══════════════════════════════════════════════════
        // SPACER
        // ═══════════════════════════════════════════════════
        var spacer = new Panel { Dock = DockStyle.Top, Height = 15, BackColor = Color.Transparent };
        this.Controls.Add(spacer);

        // ═══════════════════════════════════════════════════
        // BOTTOM: Search + DataGrid
        // ═══════════════════════════════════════════════════
        var bottomPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = ThemeManager.Surface,
            Padding = new Padding(25, 18, 25, 18),
        };
        bottomPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, bottomPanel.Width, bottomPanel.Height, 12, 12));
        bottomPanel.SizeChanged += (s, e) =>
            bottomPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, bottomPanel.Width, bottomPanel.Height, 12, 12));

        // Section header with search
        var searchRow = new Panel
        {
            Dock = DockStyle.Top,
            Height = 55,
            BackColor = Color.Transparent,
        };

        var gridTitle = ThemeManager.CreateLabel("📋  Service List", ThemeManager.TitleFont, ThemeManager.Primary);
        gridTitle.Dock = DockStyle.Left;
        gridTitle.TextAlign = ContentAlignment.MiddleLeft;
        gridTitle.AutoSize = false;
        gridTitle.Width = 200;
        searchRow.Controls.Add(gridTitle);

        _txtSearch = ThemeManager.CreateTextBox("🔍  Search by service name...", 350);
        _txtSearch.Dock = DockStyle.Right;
        _txtSearch.Width = 380;
        _txtSearch.TextChanged += (s, e) => RefreshData();
        searchRow.Controls.Add(_txtSearch);

        bottomPanel.Controls.Add(searchRow);

        _dgvServices = new DataGridView { Dock = DockStyle.Fill };
        ThemeManager.StyleDataGridView(_dgvServices);

        _dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Width = 60 });
        _dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Service Name" });
        _dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Price", Width = 130 });
        _dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "Description", HeaderText = "Description" });
        _dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "CreatedDate", HeaderText = "Added On", Width = 130 });

        _dgvServices.CellClick += DgvServices_CellClick;
        bottomPanel.Controls.Add(_dgvServices);

        bottomPanel.Controls.SetChildIndex(searchRow, 1);
        bottomPanel.Controls.SetChildIndex(_dgvServices, 0);

        this.Controls.Add(bottomPanel);

        this.Controls.SetChildIndex(topPanel, 2);
        this.Controls.SetChildIndex(spacer, 1);
        this.Controls.SetChildIndex(bottomPanel, 0);
    }

    private Panel CreateFieldPanel(string label, out TextBox textBox, string placeholder)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 15, 8),
        };
        var lbl = ThemeManager.CreateLabel(label, ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        lbl.Dock = DockStyle.Top;
        lbl.Height = 26;
        textBox = ThemeManager.CreateTextBox(placeholder, 100);
        textBox.Dock = DockStyle.Top;
        textBox.Height = ThemeManager.InputHeight;
        panel.Controls.Add(textBox);
        panel.Controls.Add(lbl);
        return panel;
    }

    private bool ValidateForm()
    {
        if (string.IsNullOrWhiteSpace(_txtName.Text))
        {
            MessageBox.Show("Service name is required.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtName.Focus();
            return false;
        }
        if (_nudPrice.Value <= 0)
        {
            MessageBox.Show("Price must be greater than Rs. 0.00.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _nudPrice.Focus();
            return false;
        }
        return true;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (!ValidateForm()) return;
        try
        {
            ServiceRepository.Add(new Service
            {
                Name = _txtName.Text.Trim(),
                Price = _nudPrice.Value,
                Description = _txtDescription.Text.Trim(),
            });
            MessageBox.Show("Service added successfully! ✅", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            RefreshData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error adding service: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (_selectedServiceId == 0)
        {
            MessageBox.Show("Please select a service to edit.", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!ValidateForm()) return;
        try
        {
            ServiceRepository.Update(new Service
            {
                Id = _selectedServiceId,
                Name = _txtName.Text.Trim(),
                Price = _nudPrice.Value,
                Description = _txtDescription.Text.Trim(),
            });
            MessageBox.Show("Service updated successfully! ✅", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            RefreshData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error updating service: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedServiceId == 0) return;
        var result = MessageBox.Show(
            $"Are you sure you want to delete service \"{_txtName.Text}\"?\nThis action cannot be undone.",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (result == DialogResult.Yes)
        {
            try
            {
                ServiceRepository.Delete(_selectedServiceId);
                MessageBox.Show("Service deleted successfully! 🗑️", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting service: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void DgvServices_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = _dgvServices.Rows[e.RowIndex];
        _selectedServiceId = Convert.ToInt32(row.Cells["Id"].Value);
        _txtName.Text = row.Cells["Name"].Value?.ToString() ?? "";
        var priceText = row.Cells["Price"].Value?.ToString();
        if (CurrencyFormatter.TryParse(priceText, out var price)) _nudPrice.Value = price;
        _txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
        _btnEdit.Enabled = true;
        _btnDelete.Enabled = true;
    }

    private void ClearForm()
    {
        _txtName.Clear();
        _nudPrice.Value = 0;
        _txtDescription.Clear();
        _selectedServiceId = 0;
        _btnEdit.Enabled = false;
        _btnDelete.Enabled = false;
        _dgvServices.ClearSelection();
    }

    public void RefreshData()
    {
        try
        {
            var searchText = _txtSearch?.Text?.Trim() ?? "";
            var services = string.IsNullOrEmpty(searchText)
                ? ServiceRepository.GetAll()
                : ServiceRepository.Search(searchText);
            _dgvServices.Rows.Clear();
            foreach (var s in services)
            {
                _dgvServices.Rows.Add(s.Id, s.Name, CurrencyFormatter.Format(s.Price), s.Description, s.CreatedDate.ToString("MMM dd, yyyy"));
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Service refresh error: {ex.Message}");
        }
    }
}
