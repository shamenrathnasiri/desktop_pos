using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;
using desktop_pos.Models;

namespace desktop_pos.Forms;

public class CategoriesPanel : UserControl
{
    private DataGridView _grid = null!;

    public CategoriesPanel()
    {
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

        var addBtn = ThemeManager.CreateButton("+ Add Category", ThemeManager.Primary, 150, 38);
        addBtn.Location = new Point(0, 6);
        addBtn.Click += (s, e) => ShowCategoryDialog(null);
        topBar.Controls.Add(addBtn);

        this.Controls.Add(topBar);

        // ─── Grid ───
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
            new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Width = 60 },
            new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Category Name" },
            new DataGridViewTextBoxColumn { Name = "Description", HeaderText = "Description" },
            new DataGridViewTextBoxColumn { Name = "Products", HeaderText = "Products", Width = 80 },
            new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Status", Width = 80 },
        });

        _grid.CellDoubleClick += (s, e) =>
        {
            if (e.RowIndex >= 0)
            {
                var id = (int)_grid.Rows[e.RowIndex].Cells["Id"].Value;
                var cat = CategoryRepository.GetById(id);
                if (cat != null) ShowCategoryDialog(cat);
            }
        };

        _grid.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Delete && _grid.SelectedRows.Count > 0)
            {
                var id = (int)_grid.SelectedRows[0].Cells["Id"].Value;
                var name = _grid.SelectedRows[0].Cells["Name"].Value?.ToString();
                if (MessageBox.Show($"Delete category '{name}'?\nCategories with products cannot be deleted.",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    if (!CategoryRepository.Delete(id))
                        MessageBox.Show("Cannot delete: category has products assigned.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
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
        var categories = CategoryRepository.GetAll();
        foreach (var c in categories)
        {
            _grid.Rows.Add(c.Id, c.Name, c.Description, c.ProductCount,
                c.IsActive ? "Active" : "Inactive");
        }
    }

    private void ShowCategoryDialog(Category? existing)
    {
        var isEdit = existing != null;
        var dialog = new Form
        {
            Text = isEdit ? "Edit Category" : "Add Category",
            Size = new Size(420, 320),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = ThemeManager.Surface,
            ForeColor = ThemeManager.TextPrimary,
        };

        var nameLabel = ThemeManager.CreateLabel("Category Name *", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        nameLabel.Location = new Point(30, 25);
        dialog.Controls.Add(nameLabel);
        var nameBox = ThemeManager.CreateTextBox("", 340);
        nameBox.Location = new Point(30, 47);
        nameBox.Text = existing?.Name ?? "";
        dialog.Controls.Add(nameBox);

        var descLabel = ThemeManager.CreateLabel("Description", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        descLabel.Location = new Point(30, 90);
        dialog.Controls.Add(descLabel);
        var descBox = ThemeManager.CreateTextBox("", 340);
        descBox.Location = new Point(30, 112);
        descBox.Text = existing?.Description ?? "";
        dialog.Controls.Add(descBox);

        var activeCheck = new CheckBox
        {
            Text = " Active",
            Font = ThemeManager.BodyFont,
            ForeColor = ThemeManager.TextPrimary,
            Location = new Point(30, 160),
            Checked = existing?.IsActive ?? true,
            AutoSize = true,
        };
        dialog.Controls.Add(activeCheck);

        var saveBtn = ThemeManager.CreateButton(isEdit ? "Update" : "Add Category", ThemeManager.Primary, 340, 42);
        saveBtn.Location = new Point(30, 200);
        saveBtn.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text))
            {
                MessageBox.Show("Category name is required!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var cat = new Category
            {
                Id = existing?.Id ?? 0,
                Name = nameBox.Text.Trim(),
                Description = descBox.Text.Trim(),
                IsActive = activeCheck.Checked,
            };
            if (isEdit) CategoryRepository.Update(cat);
            else CategoryRepository.Create(cat);
            dialog.DialogResult = DialogResult.OK;
            dialog.Close();
        };
        dialog.Controls.Add(saveBtn);

        if (dialog.ShowDialog() == DialogResult.OK) RefreshData();
    }
}
