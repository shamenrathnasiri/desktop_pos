using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;
using desktop_pos.Models;

namespace desktop_pos.Forms;

public class ProductsPanel : UserControl
{
    private DataGridView _grid = null!;
    private TextBox _searchBox = null!;
    private string _currency = "LKR";

    public ProductsPanel()
    {
        _currency = Data.DatabaseHelper.GetSetting("Currency") ?? "LKR";
        this.BackColor = ThemeManager.Background;
        this.DoubleBuffered = true;
        InitializeUI();
    }

    private void InitializeUI()
    {
        // ─── Top Bar ───
        var topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 50,
            BackColor = Color.Transparent,
        };

        _searchBox = ThemeManager.CreateSearchBox("🔍 Search products...", 300);
        _searchBox.Location = new Point(0, 6);
        _searchBox.TextChanged += (s, e) => RefreshData();
        topBar.Controls.Add(_searchBox);

        var addBtn = ThemeManager.CreateButton("+ Add Product", ThemeManager.Primary, 140, 38);
        addBtn.Location = new Point(320, 6);
        addBtn.Click += (s, e) => ShowProductDialog(null);
        topBar.Controls.Add(addBtn);

        this.Controls.Add(topBar);

        // ─── Grid Panel ───
        var gridPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = ThemeManager.Surface,
            Padding = new Padding(1),
        };
        gridPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, gridPanel.Width, gridPanel.Height, 12, 12));
        gridPanel.SizeChanged += (s, e) =>
            gridPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, gridPanel.Width, gridPanel.Height, 12, 12));

        _grid = new DataGridView { Dock = DockStyle.Fill };
        ThemeManager.StyleDataGridView(_grid);

        _grid.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Width = 50 },
            new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Product Name" },
            new DataGridViewTextBoxColumn { Name = "Barcode", HeaderText = "Barcode", Width = 100 },
            new DataGridViewTextBoxColumn { Name = "Category", HeaderText = "Category", Width = 100 },
            new DataGridViewTextBoxColumn { Name = "CostPrice", HeaderText = "Cost Price", Width = 100 },
            new DataGridViewTextBoxColumn { Name = "SellingPrice", HeaderText = "Sell Price", Width = 100 },
            new DataGridViewTextBoxColumn { Name = "Stock", HeaderText = "Stock", Width = 70 },
            new DataGridViewTextBoxColumn { Name = "Unit", HeaderText = "Unit", Width = 60 },
            new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Status", Width = 70 },
        });

        _grid.CellDoubleClick += (s, e) =>
        {
            if (e.RowIndex >= 0)
            {
                var id = (int)_grid.Rows[e.RowIndex].Cells["Id"].Value;
                var product = ProductRepository.GetById(id);
                if (product != null) ShowProductDialog(product);
            }
        };

        _grid.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Delete && _grid.SelectedRows.Count > 0)
            {
                var id = (int)_grid.SelectedRows[0].Cells["Id"].Value;
                var name = _grid.SelectedRows[0].Cells["Name"].Value?.ToString();
                if (MessageBox.Show($"Delete product '{name}'?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    ProductRepository.Delete(id);
                    RefreshData();
                }
            }
        };

        gridPanel.Controls.Add(_grid);
        this.Controls.Add(gridPanel);

        this.Controls.SetChildIndex(topBar, 1);
        this.Controls.SetChildIndex(gridPanel, 0);
    }

    public void RefreshData()
    {
        _grid.Rows.Clear();
        var search = _searchBox?.Text.Trim() ?? "";
        var products = ProductRepository.GetAll(search);

        foreach (var p in products)
        {
            var rowIndex = _grid.Rows.Add(
                p.Id, p.Name, p.Barcode, p.CategoryName,
                $"{_currency} {p.CostPrice:N2}", $"{_currency} {p.SellingPrice:N2}",
                p.StockQuantity, p.Unit,
                p.IsActive ? "Active" : "Inactive"
            );

            if (p.StockQuantity <= 0)
                _grid.Rows[rowIndex].Cells["Stock"].Style.ForeColor = ThemeManager.Danger;
            else if (p.StockQuantity <= 10)
                _grid.Rows[rowIndex].Cells["Stock"].Style.ForeColor = ThemeManager.Warning;
        }
    }

    private void ShowProductDialog(Product? existing)
    {
        var isEdit = existing != null;
        var dialog = new Form
        {
            Text = isEdit ? "Edit Product" : "Add Product",
            Size = new Size(450, 520),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = ThemeManager.Surface,
            ForeColor = ThemeManager.TextPrimary,
        };

        int y = 20;
        var nameLabel = ThemeManager.CreateLabel("Product Name *", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        nameLabel.Location = new Point(30, y);
        dialog.Controls.Add(nameLabel);
        var nameBox = ThemeManager.CreateTextBox("", 370);
        nameBox.Location = new Point(30, y + 22);
        nameBox.Text = existing?.Name ?? "";
        dialog.Controls.Add(nameBox);

        y += 60;
        var barcodeLabel = ThemeManager.CreateLabel("Barcode", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        barcodeLabel.Location = new Point(30, y);
        dialog.Controls.Add(barcodeLabel);
        var barcodeBox = ThemeManager.CreateTextBox("", 370);
        barcodeBox.Location = new Point(30, y + 22);
        barcodeBox.Text = existing?.Barcode ?? "";
        dialog.Controls.Add(barcodeBox);

        y += 60;
        var catLabel = ThemeManager.CreateLabel("Category", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        catLabel.Location = new Point(30, y);
        dialog.Controls.Add(catLabel);
        var catBox = ThemeManager.CreateComboBox(370);
        catBox.Location = new Point(30, y + 22);
        var categories = CategoryRepository.GetAll(true);
        catBox.Items.Add("-- None --");
        foreach (var c in categories) catBox.Items.Add(c);
        catBox.DisplayMember = "Name";
        catBox.SelectedIndex = 0;
        if (existing != null)
        {
            for (int i = 1; i < catBox.Items.Count; i++)
            {
                if (catBox.Items[i] is Category c && c.Id == existing.CategoryId)
                { catBox.SelectedIndex = i; break; }
            }
        }
        dialog.Controls.Add(catBox);

        y += 60;
        var costLabel = ThemeManager.CreateLabel("Cost Price", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        costLabel.Location = new Point(30, y);
        dialog.Controls.Add(costLabel);
        var costBox = ThemeManager.CreateNumericUpDown(0, 9999999, 2, 175);
        costBox.Location = new Point(30, y + 22);
        costBox.Value = existing?.CostPrice ?? 0;
        dialog.Controls.Add(costBox);

        var sellLabel = ThemeManager.CreateLabel("Selling Price", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        sellLabel.Location = new Point(225, y);
        dialog.Controls.Add(sellLabel);
        var sellBox = ThemeManager.CreateNumericUpDown(0, 9999999, 2, 175);
        sellBox.Location = new Point(225, y + 22);
        sellBox.Value = existing?.SellingPrice ?? 0;
        dialog.Controls.Add(sellBox);

        y += 60;
        var stockLabel = ThemeManager.CreateLabel("Stock Quantity", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        stockLabel.Location = new Point(30, y);
        dialog.Controls.Add(stockLabel);
        var stockBox = ThemeManager.CreateNumericUpDown(0, 999999, 0, 175);
        stockBox.Location = new Point(30, y + 22);
        stockBox.Value = existing?.StockQuantity ?? 0;
        dialog.Controls.Add(stockBox);

        var unitLabel = ThemeManager.CreateLabel("Unit", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        unitLabel.Location = new Point(225, y);
        dialog.Controls.Add(unitLabel);
        var unitBox = ThemeManager.CreateTextBox("", 175);
        unitBox.Location = new Point(225, y + 22);
        unitBox.Text = existing?.Unit ?? "pcs";
        dialog.Controls.Add(unitBox);

        y += 60;
        var activeCheck = new CheckBox
        {
            Text = " Active",
            Font = ThemeManager.BodyFont,
            ForeColor = ThemeManager.TextPrimary,
            Location = new Point(30, y),
            Checked = existing?.IsActive ?? true,
            AutoSize = true,
        };
        dialog.Controls.Add(activeCheck);

        y += 40;
        var saveBtn = ThemeManager.CreateButton(isEdit ? "Update Product" : "Add Product", ThemeManager.Primary, 370, 42);
        saveBtn.Location = new Point(30, y);
        saveBtn.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text))
            {
                MessageBox.Show("Product name is required!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var product = new Product
            {
                Id = existing?.Id ?? 0,
                Name = nameBox.Text.Trim(),
                Barcode = barcodeBox.Text.Trim(),
                CategoryId = catBox.SelectedItem is Category sc ? sc.Id : 0,
                CostPrice = costBox.Value,
                SellingPrice = sellBox.Value,
                StockQuantity = (int)stockBox.Value,
                Unit = unitBox.Text.Trim(),
                IsActive = activeCheck.Checked,
            };
            if (isEdit) ProductRepository.Update(product);
            else ProductRepository.Create(product);
            dialog.DialogResult = DialogResult.OK;
            dialog.Close();
        };
        dialog.Controls.Add(saveBtn);

        if (dialog.ShowDialog() == DialogResult.OK) RefreshData();
    }
}
