using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;
using desktop_pos.Models;

namespace desktop_pos.Forms;

/// <summary>
/// Services management panel with full CRUD, search, and price formatting.
/// </summary>
public class ServicesPanel : UserControl
{
    // ─── Form fields ───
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
        // TOP SECTION: Form fields + Action buttons
        // ═══════════════════════════════════════════════════
        var topPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 230,
            BackColor = ThemeManager.Surface,
            Padding = new Padding(25, 20, 25, 15),
        };
        topPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, topPanel.Width, topPanel.Height, 12, 12));
        topPanel.SizeChanged += (s, e) =>
            topPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, topPanel.Width, topPanel.Height, 12, 12));

        // Section title
        var sectionTitle = ThemeManager.CreateLabel("✂️  Service Information", ThemeManager.TitleFont, ThemeManager.Primary);
        sectionTitle.Location = new Point(25, 15);
        topPanel.Controls.Add(sectionTitle);

        // ─── Row 1: Name + Price ───
        var lblName = ThemeManager.CreateLabel("Service Name *");
        lblName.Location = new Point(25, 55);
        topPanel.Controls.Add(lblName);

        _txtName = ThemeManager.CreateTextBox("Enter service name", 300);
        _txtName.Location = new Point(25, 75);
        topPanel.Controls.Add(_txtName);

        var lblPrice = ThemeManager.CreateLabel("Price ($) *");
        lblPrice.Location = new Point(345, 55);
        topPanel.Controls.Add(lblPrice);

        _nudPrice = ThemeManager.CreateNumericUpDown(0, 99999, 2, 180);
        _nudPrice.Location = new Point(345, 75);
        topPanel.Controls.Add(_nudPrice);

        // ─── Row 2: Description ───
        var lblDesc = ThemeManager.CreateLabel("Description");
        lblDesc.Location = new Point(25, 115);
        topPanel.Controls.Add(lblDesc);

        _txtDescription = ThemeManager.CreateTextBox("Enter service description", 500);
        _txtDescription.Location = new Point(25, 135);
        topPanel.Controls.Add(_txtDescription);

        // ─── Action Buttons ───
        _btnAdd = ThemeManager.CreateButton("➕ Add", ThemeManager.Success, 120);
        _btnAdd.Location = new Point(25, 180);
        _btnAdd.Click += BtnAdd_Click;
        topPanel.Controls.Add(_btnAdd);

        _btnEdit = ThemeManager.CreateButton("✏️ Update", ThemeManager.Info, 120);
        _btnEdit.Location = new Point(155, 180);
        _btnEdit.Click += BtnEdit_Click;
        _btnEdit.Enabled = false;
        topPanel.Controls.Add(_btnEdit);

        _btnDelete = ThemeManager.CreateButton("❌ Delete", ThemeManager.Danger, 120);
        _btnDelete.Location = new Point(285, 180);
        _btnDelete.Click += BtnDelete_Click;
        _btnDelete.Enabled = false;
        topPanel.Controls.Add(_btnDelete);

        _btnClear = ThemeManager.CreateButton("🔄 Clear", ThemeManager.Card, 120);
        _btnClear.Location = new Point(415, 180);
        _btnClear.Click += (s, e) => ClearForm();
        topPanel.Controls.Add(_btnClear);

        this.Controls.Add(topPanel);

        // ═══════════════════════════════════════════════════
        // SPACER
        // ═══════════════════════════════════════════════════
        var spacer = new Panel { Dock = DockStyle.Top, Height = 15, BackColor = Color.Transparent };
        this.Controls.Add(spacer);

        // ═══════════════════════════════════════════════════
        // BOTTOM SECTION: Search + DataGrid
        // ═══════════════════════════════════════════════════
        var bottomPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = ThemeManager.Surface,
            Padding = new Padding(25, 15, 25, 15),
        };
        bottomPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, bottomPanel.Width, bottomPanel.Height, 12, 12));
        bottomPanel.SizeChanged += (s, e) =>
            bottomPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, bottomPanel.Width, bottomPanel.Height, 12, 12));

        // Search bar
        var searchPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 45,
            BackColor = Color.Transparent,
        };

        _txtSearch = ThemeManager.CreateTextBox("🔍  Search by service name...", 350);
        _txtSearch.Location = new Point(0, 5);
        _txtSearch.TextChanged += (s, e) => RefreshData();
        searchPanel.Controls.Add(_txtSearch);

        bottomPanel.Controls.Add(searchPanel);

        // DataGridView
        _dgvServices = new DataGridView { Dock = DockStyle.Fill };
        ThemeManager.StyleDataGridView(_dgvServices);

        _dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Width = 60 });
        _dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Service Name" });
        _dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Price", Width = 120 });
        _dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "Description", HeaderText = "Description" });
        _dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "CreatedDate", HeaderText = "Added On", Width = 120 });

        _dgvServices.CellClick += DgvServices_CellClick;
        bottomPanel.Controls.Add(_dgvServices);

        // Fix Z-order
        bottomPanel.Controls.SetChildIndex(searchPanel, 1);
        bottomPanel.Controls.SetChildIndex(_dgvServices, 0);

        this.Controls.Add(bottomPanel);

        // Fix top-level Z-order
        this.Controls.SetChildIndex(topPanel, 2);
        this.Controls.SetChildIndex(spacer, 1);
        this.Controls.SetChildIndex(bottomPanel, 0);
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
            MessageBox.Show("Price must be greater than $0.00.", "Validation Error",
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
            "Confirm Delete",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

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

        // Parse price from currency format
        var priceStr = row.Cells["Price"].Value?.ToString()?.Replace("$", "").Trim() ?? "0";
        if (decimal.TryParse(priceStr, out var price))
            _nudPrice.Value = price;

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

    /// <summary>
    /// Load/reload services into the DataGrid. Supports search filtering.
    /// </summary>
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
                _dgvServices.Rows.Add(s.Id, s.Name, $"${s.Price:N2}", s.Description, s.CreatedDate.ToString("MMM dd, yyyy"));
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Service refresh error: {ex.Message}");
        }
    }
}
