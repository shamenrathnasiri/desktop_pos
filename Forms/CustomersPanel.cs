using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;
using desktop_pos.Models;
using System.Text.RegularExpressions;

namespace desktop_pos.Forms;

/// <summary>
/// Customer management panel with full CRUD, search, and validation.
/// Fully responsive and high-contrast with large readable text.
/// </summary>
public class CustomersPanel : UserControl
{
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
        // TOP SECTION: Form fields using TableLayoutPanel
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

        // Section title
        var sectionTitle = ThemeManager.CreateLabel("👥  Customer Information", ThemeManager.TitleFont, ThemeManager.Primary);
        sectionTitle.Dock = DockStyle.Top;
        sectionTitle.Height = 35;
        topPanel.Controls.Add(sectionTitle);

        // ─── Form fields in TableLayoutPanel for responsive layout ───
        var formTable = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 145,
            ColumnCount = 4,
            RowCount = 2,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 8, 0, 0),
        };
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        formTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        formTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        // Row 0: Name + Email
        var namePanel = CreateFieldPanel("Name *", out _txtName, "Enter customer name");
        formTable.Controls.Add(namePanel, 0, 0);
        formTable.SetColumnSpan(namePanel, 2);

        var emailPanel = CreateFieldPanel("Email", out _txtEmail, "Enter email address");
        formTable.Controls.Add(emailPanel, 2, 0);
        formTable.SetColumnSpan(emailPanel, 2);

        // Row 1: Phone + Address
        var phonePanel = CreateFieldPanel("Phone *", out _txtPhone, "Enter phone number");
        formTable.Controls.Add(phonePanel, 0, 1);
        formTable.SetColumnSpan(phonePanel, 2);

        var addressPanel = CreateFieldPanel("Address", out _txtAddress, "Enter address");
        formTable.Controls.Add(addressPanel, 2, 1);
        formTable.SetColumnSpan(addressPanel, 2);

        topPanel.Controls.Add(formTable);

        // ─── Action Buttons (FlowLayout for responsive wrapping) ───
        var btnFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = Color.Transparent,
            WrapContents = true,
            Padding = new Padding(0, 5, 0, 0),
        };

        _btnAdd = ThemeManager.CreateButton("➕  Add Customer", ThemeManager.Success, 155);
        _btnAdd.Click += BtnAdd_Click;

        _btnEdit = ThemeManager.CreateButton("✏️  Update", ThemeManager.Info, 135);
        _btnEdit.Click += BtnEdit_Click;
        _btnEdit.Enabled = false;

        _btnDelete = ThemeManager.CreateButton("❌  Delete", ThemeManager.Danger, 135);
        _btnDelete.Click += BtnDelete_Click;
        _btnDelete.Enabled = false;

        _btnClear = ThemeManager.CreateButton("🔄  Clear", ThemeManager.Card, 120);
        _btnClear.Click += (s, e) => ClearForm();

        _btnAdd.Margin = new Padding(0, 0, 10, 0);
        _btnEdit.Margin = new Padding(0, 0, 10, 0);
        _btnDelete.Margin = new Padding(0, 0, 10, 0);
        _btnClear.Margin = new Padding(0, 0, 10, 0);

        btnFlow.Controls.AddRange(new Control[] { _btnAdd, _btnEdit, _btnDelete, _btnClear });
        topPanel.Controls.Add(btnFlow);

        // Fix Z-order inside topPanel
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
        // BOTTOM SECTION: Search + DataGrid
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

        var gridTitle = ThemeManager.CreateLabel("📋  Customer List", ThemeManager.TitleFont, ThemeManager.Primary);
        gridTitle.Dock = DockStyle.Left;
        gridTitle.TextAlign = ContentAlignment.MiddleLeft;
        gridTitle.AutoSize = false;
        gridTitle.Width = 200;
        searchRow.Controls.Add(gridTitle);

        _txtSearch = ThemeManager.CreateTextBox("🔍  Search by name or phone...", 350);
        _txtSearch.Dock = DockStyle.Right;
        _txtSearch.Width = 380;
        _txtSearch.TextChanged += (s, e) => RefreshData();
        searchRow.Controls.Add(_txtSearch);

        bottomPanel.Controls.Add(searchRow);

        // DataGridView fills remaining space
        _dgvCustomers = new DataGridView { Dock = DockStyle.Fill };
        ThemeManager.StyleDataGridView(_dgvCustomers);

        _dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Width = 60 });
        _dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Name" });
        _dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Email", HeaderText = "Email" });
        _dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Phone", HeaderText = "Phone", Width = 140 });
        _dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Address", HeaderText = "Address" });
        _dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "CreatedDate", HeaderText = "Added On", Width = 130 });

        _dgvCustomers.CellClick += DgvCustomers_CellClick;
        bottomPanel.Controls.Add(_dgvCustomers);

        bottomPanel.Controls.SetChildIndex(searchRow, 1);
        bottomPanel.Controls.SetChildIndex(_dgvCustomers, 0);

        this.Controls.Add(bottomPanel);

        this.Controls.SetChildIndex(topPanel, 2);
        this.Controls.SetChildIndex(spacer, 1);
        this.Controls.SetChildIndex(bottomPanel, 0);
    }

    /// <summary>
    /// Creates a label + textbox panel for use inside a TableLayoutPanel.
    /// </summary>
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
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Customer refresh error: {ex.Message}");
        }
    }
}
