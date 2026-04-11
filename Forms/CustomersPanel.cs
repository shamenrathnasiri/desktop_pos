using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;
using desktop_pos.Models;
using System.Text.RegularExpressions;

namespace desktop_pos.Forms;

/// <summary>
/// Customer management panel with full CRUD, search, and validation.
/// </summary>
public class CustomersPanel : UserControl
{
    // ─── Form fields ───
    private TextBox _txtName = null!;
    private TextBox _txtEmail = null!;
    private TextBox _txtAddress = null!;
    private TextBox _txtPhone = null!;
    private TextBox _txtSearch = null!;
    private DataGridView _dgvCustomers = null!;
    private Button _btnAdd = null!;
    private Button _btnEdit = null!;
    private Button _btnDelete = null!;
    private Button _btnClear = null!;
    private int _selectedCustomerId = 0;

    public CustomersPanel()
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
        var sectionTitle = ThemeManager.CreateLabel("👥  Customer Information", ThemeManager.TitleFont, ThemeManager.Primary);
        sectionTitle.Location = new Point(25, 15);
        topPanel.Controls.Add(sectionTitle);

        // ─── Row 1: Name + Email ───
        var lblName = ThemeManager.CreateLabel("Name *");
        lblName.Location = new Point(25, 55);
        topPanel.Controls.Add(lblName);

        _txtName = ThemeManager.CreateTextBox("Enter customer name", 280);
        _txtName.Location = new Point(25, 75);
        topPanel.Controls.Add(_txtName);

        var lblEmail = ThemeManager.CreateLabel("Email");
        lblEmail.Location = new Point(325, 55);
        topPanel.Controls.Add(lblEmail);

        _txtEmail = ThemeManager.CreateTextBox("Enter email address", 280);
        _txtEmail.Location = new Point(325, 75);
        topPanel.Controls.Add(_txtEmail);

        // ─── Row 2: Phone + Address ───
        var lblPhone = ThemeManager.CreateLabel("Phone *");
        lblPhone.Location = new Point(25, 115);
        topPanel.Controls.Add(lblPhone);

        _txtPhone = ThemeManager.CreateTextBox("Enter phone number", 280);
        _txtPhone.Location = new Point(25, 135);
        topPanel.Controls.Add(_txtPhone);

        var lblAddress = ThemeManager.CreateLabel("Address");
        lblAddress.Location = new Point(325, 115);
        topPanel.Controls.Add(lblAddress);

        _txtAddress = ThemeManager.CreateTextBox("Enter address", 280);
        _txtAddress.Location = new Point(325, 135);
        topPanel.Controls.Add(_txtAddress);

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

        _txtSearch = ThemeManager.CreateTextBox("🔍  Search by name or phone...", 350);
        _txtSearch.Location = new Point(0, 5);
        _txtSearch.TextChanged += (s, e) => RefreshData();
        searchPanel.Controls.Add(_txtSearch);

        var searchCountLabel = ThemeManager.CreateLabel("", ThemeManager.SmallFont, ThemeManager.TextMuted);
        searchCountLabel.Name = "searchCount";
        searchCountLabel.Location = new Point(360, 14);
        searchPanel.Controls.Add(searchCountLabel);

        bottomPanel.Controls.Add(searchPanel);

        // DataGridView
        _dgvCustomers = new DataGridView { Dock = DockStyle.Fill };
        ThemeManager.StyleDataGridView(_dgvCustomers);

        _dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Width = 60 });
        _dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Name" });
        _dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Email", HeaderText = "Email" });
        _dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Phone", HeaderText = "Phone", Width = 130 });
        _dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Address", HeaderText = "Address" });
        _dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "CreatedDate", HeaderText = "Added On", Width = 120 });

        _dgvCustomers.CellClick += DgvCustomers_CellClick;
        bottomPanel.Controls.Add(_dgvCustomers);

        // Fix Z-order
        bottomPanel.Controls.SetChildIndex(searchPanel, 1);
        bottomPanel.Controls.SetChildIndex(_dgvCustomers, 0);

        this.Controls.Add(bottomPanel);

        // Fix top-level Z-order
        this.Controls.SetChildIndex(topPanel, 2);
        this.Controls.SetChildIndex(spacer, 1);
        this.Controls.SetChildIndex(bottomPanel, 0);
    }

    /// <summary>
    /// Validates form fields. Returns true if valid.
    /// </summary>
    private bool ValidateForm()
    {
        if (string.IsNullOrWhiteSpace(_txtName.Text))
        {
            MessageBox.Show("Customer name is required.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtName.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(_txtPhone.Text))
        {
            MessageBox.Show("Phone number is required.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtPhone.Focus();
            return false;
        }

        // Validate email format if provided
        if (!string.IsNullOrWhiteSpace(_txtEmail.Text))
        {
            var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(_txtEmail.Text, emailPattern))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtEmail.Focus();
                return false;
            }
        }

        // Validate phone - allow digits, spaces, dashes, plus
        var phonePattern = @"^[\d\s\-\+\(\)]{7,20}$";
        if (!Regex.IsMatch(_txtPhone.Text.Trim(), phonePattern))
        {
            MessageBox.Show("Please enter a valid phone number (7-20 digits).", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtPhone.Focus();
            return false;
        }

        return true;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (!ValidateForm()) return;

        try
        {
            CustomerRepository.Add(new Customer
            {
                Name = _txtName.Text.Trim(),
                Email = _txtEmail.Text.Trim(),
                Phone = _txtPhone.Text.Trim(),
                Address = _txtAddress.Text.Trim(),
            });
            MessageBox.Show("Customer added successfully! ✅", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            RefreshData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error adding customer: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (_selectedCustomerId == 0)
        {
            MessageBox.Show("Please select a customer to edit.", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!ValidateForm()) return;

        try
        {
            CustomerRepository.Update(new Customer
            {
                Id = _selectedCustomerId,
                Name = _txtName.Text.Trim(),
                Email = _txtEmail.Text.Trim(),
                Phone = _txtPhone.Text.Trim(),
                Address = _txtAddress.Text.Trim(),
            });
            MessageBox.Show("Customer updated successfully! ✅", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            RefreshData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error updating customer: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedCustomerId == 0) return;

        var result = MessageBox.Show(
            $"Are you sure you want to delete customer \"{_txtName.Text}\"?\nThis action cannot be undone.",
            "Confirm Delete",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (result == DialogResult.Yes)
        {
            try
            {
                CustomerRepository.Delete(_selectedCustomerId);
                MessageBox.Show("Customer deleted successfully! 🗑️", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting customer: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void DgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var row = _dgvCustomers.Rows[e.RowIndex];
        _selectedCustomerId = Convert.ToInt32(row.Cells["Id"].Value);
        _txtName.Text = row.Cells["Name"].Value?.ToString() ?? "";
        _txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
        _txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
        _txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";

        _btnEdit.Enabled = true;
        _btnDelete.Enabled = true;
    }

    private void ClearForm()
    {
        _txtName.Clear();
        _txtEmail.Clear();
        _txtPhone.Clear();
        _txtAddress.Clear();
        _selectedCustomerId = 0;
        _btnEdit.Enabled = false;
        _btnDelete.Enabled = false;
        _dgvCustomers.ClearSelection();
    }

    /// <summary>
    /// Load/reload customers into the DataGrid. Supports search filtering.
    /// </summary>
    public void RefreshData()
    {
        try
        {
            var searchText = _txtSearch?.Text?.Trim() ?? "";
            var customers = string.IsNullOrEmpty(searchText)
                ? CustomerRepository.GetAll()
                : CustomerRepository.Search(searchText);

            _dgvCustomers.Rows.Clear();
            foreach (var c in customers)
            {
                _dgvCustomers.Rows.Add(c.Id, c.Name, c.Email, c.Phone, c.Address, c.CreatedDate.ToString("MMM dd, yyyy"));
            }

            // Update search count
            var countLabel = this.Controls.Find("searchCount", true).FirstOrDefault() as Label;
            if (countLabel != null)
                countLabel.Text = $"{customers.Count} customer(s) found";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Customer refresh error: {ex.Message}");
        }
    }
}
