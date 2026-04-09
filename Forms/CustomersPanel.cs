using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;
using desktop_pos.Models;

namespace desktop_pos.Forms;

public class CustomersPanel : UserControl
{
    private DataGridView _grid = null!;
    private TextBox _searchBox = null!;
    private string _currency = "LKR";

    public CustomersPanel()
    {
        _currency = Data.DatabaseHelper.GetSetting("Currency") ?? "LKR";
        this.BackColor = ThemeManager.Background;
        this.DoubleBuffered = true;
        InitializeUI();
    }

    private void InitializeUI()
    {
        var topBar = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.Transparent };

        _searchBox = ThemeManager.CreateSearchBox("Search customers...", 300);
        _searchBox.Location = new Point(0, 6);
        _searchBox.TextChanged += (s, e) => RefreshData();
        topBar.Controls.Add(_searchBox);

        var addBtn = ThemeManager.CreateButton("+ Add Customer", ThemeManager.Primary, 150, 38);
        addBtn.Location = new Point(320, 6);
        addBtn.Click += (s, e) => ShowDialog(null);
        topBar.Controls.Add(addBtn);
        this.Controls.Add(topBar);

        var gridPanel = new Panel { Dock = DockStyle.Fill, BackColor = ThemeManager.Surface, Padding = new Padding(1) };
        _grid = new DataGridView { Dock = DockStyle.Fill };
        ThemeManager.StyleDataGridView(_grid);
        _grid.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Width = 50 },
            new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Name" },
            new DataGridViewTextBoxColumn { Name = "Phone", HeaderText = "Phone", Width = 120 },
            new DataGridViewTextBoxColumn { Name = "Email", HeaderText = "Email", Width = 180 },
            new DataGridViewTextBoxColumn { Name = "Address", HeaderText = "Address" },
            new DataGridViewTextBoxColumn { Name = "Total", HeaderText = "Purchases", Width = 120 },
            new DataGridViewTextBoxColumn { Name = "Since", HeaderText = "Since", Width = 100 },
        });
        _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) { var id = (int)_grid.Rows[e.RowIndex].Cells["Id"].Value; var c = CustomerRepository.GetById(id); if (c != null) ShowDialog(c); } };
        _grid.KeyDown += (s, e) => { if (e.KeyCode == Keys.Delete && _grid.SelectedRows.Count > 0) { var id = (int)_grid.SelectedRows[0].Cells["Id"].Value; if (MessageBox.Show("Delete this customer?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) { CustomerRepository.Delete(id); RefreshData(); } } };
        gridPanel.Controls.Add(_grid);
        this.Controls.Add(gridPanel);
        this.Controls.SetChildIndex(topBar, 1);
        this.Controls.SetChildIndex(gridPanel, 0);
    }

    public void RefreshData()
    {
        _grid.Rows.Clear();
        foreach (var c in CustomerRepository.GetAll(_searchBox?.Text.Trim() ?? ""))
            _grid.Rows.Add(c.Id, c.Name, c.Phone, c.Email, c.Address, $"{_currency} {c.TotalPurchases:N2}", c.CreatedAt.ToString("MMM dd, yyyy"));
    }

    private void ShowDialog(Customer? existing)
    {
        var isEdit = existing != null;
        var dlg = new Form { Text = isEdit ? "Edit Customer" : "Add Customer", Size = new Size(420, 380), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = ThemeManager.Surface, ForeColor = ThemeManager.TextPrimary };
        int y = 20;
        var nameBox = AddField(dlg, "Name *", existing?.Name ?? "", ref y);
        var phoneBox = AddField(dlg, "Phone", existing?.Phone ?? "", ref y);
        var emailBox = AddField(dlg, "Email", existing?.Email ?? "", ref y);
        var addrBox = AddField(dlg, "Address", existing?.Address ?? "", ref y);
        var saveBtn = ThemeManager.CreateButton(isEdit ? "Update" : "Add Customer", ThemeManager.Primary, 340, 42);
        saveBtn.Location = new Point(30, y + 5);
        saveBtn.Click += (s, e) => { if (string.IsNullOrWhiteSpace(nameBox.Text)) { MessageBox.Show("Name is required!"); return; } var c = new Customer { Id = existing?.Id ?? 0, Name = nameBox.Text.Trim(), Phone = phoneBox.Text.Trim(), Email = emailBox.Text.Trim(), Address = addrBox.Text.Trim() }; if (isEdit) CustomerRepository.Update(c); else CustomerRepository.Create(c); dlg.DialogResult = DialogResult.OK; dlg.Close(); };
        dlg.Controls.Add(saveBtn);
        if (dlg.ShowDialog() == DialogResult.OK) RefreshData();
    }

    private TextBox AddField(Form dlg, string label, string value, ref int y)
    {
        var lbl = ThemeManager.CreateLabel(label, ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        lbl.Location = new Point(30, y); dlg.Controls.Add(lbl);
        var box = ThemeManager.CreateTextBox("", 340);
        box.Location = new Point(30, y + 22); box.Text = value; dlg.Controls.Add(box);
        y += 60; return box;
    }
}
