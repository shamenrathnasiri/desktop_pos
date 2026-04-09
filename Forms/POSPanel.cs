using desktop_pos.Data;
using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;
using desktop_pos.Models;

namespace desktop_pos.Forms;

public class POSPanel : UserControl
{
    private readonly User _currentUser;
    private FlowLayoutPanel _productGrid = null!;
    private Panel _cartPanel = null!;
    private Panel _cartItemsContainer = null!;
    private TextBox _searchBox = null!;
    private ComboBox _categoryFilter = null!;
    private Label _subtotalLabel = null!;
    private Label _taxLabel = null!;
    private Label _totalLabel = null!;
    private Label _itemCountLabel = null!;
    private NumericUpDown _discountInput = null!;
    private readonly List<CartItem> _cartItems = new();
    private string _currency = "LKR";
    private decimal _taxRate = 0;

    public POSPanel(User user)
    {
        _currentUser = user;
        _currency = DatabaseHelper.GetSetting("Currency") ?? "LKR";
        decimal.TryParse(DatabaseHelper.GetSetting("TaxRate") ?? "0", out _taxRate);
        this.BackColor = ThemeManager.Background;
        this.DoubleBuffered = true;
        InitializeUI();
        LoadProducts();
    }

    private void InitializeUI()
    {
        // ═══════════════════════════════════════
        // LEFT SIDE - Products Grid (65%)
        // ═══════════════════════════════════════
        var leftPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = ThemeManager.Background,
            Padding = new Padding(0, 0, 10, 0),
        };

        // Search + Filter bar
        var searchBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 50,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 0, 10),
        };

        _searchBox = ThemeManager.CreateSearchBox("🔍 Search products or scan barcode...", 350);
        _searchBox.Location = new Point(0, 5);
        _searchBox.TextChanged += (s, e) => LoadProducts();
        _searchBox.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                var barcode = _searchBox.Text.Trim();
                if (!string.IsNullOrEmpty(barcode))
                {
                    var product = ProductRepository.GetByBarcode(barcode);
                    if (product != null)
                    {
                        AddToCart(product);
                        _searchBox.Clear();
                    }
                }
            }
        };
        searchBar.Controls.Add(_searchBox);

        _categoryFilter = ThemeManager.CreateComboBox(180);
        _categoryFilter.Location = new Point(360, 5);
        _categoryFilter.SelectedIndexChanged += (s, e) => LoadProducts();
        searchBar.Controls.Add(_categoryFilter);

        leftPanel.Controls.Add(searchBar);

        // Products grid
        _productGrid = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.Transparent,
            WrapContents = true,
            Padding = new Padding(0),
        };
        leftPanel.Controls.Add(_productGrid);
        leftPanel.Controls.SetChildIndex(searchBar, 1);
        leftPanel.Controls.SetChildIndex(_productGrid, 0);

        this.Controls.Add(leftPanel);

        // ═══════════════════════════════════════
        // RIGHT SIDE - Cart (35%)
        // ═══════════════════════════════════════
        _cartPanel = new Panel
        {
            Dock = DockStyle.Right,
            Width = 380,
            BackColor = ThemeManager.Surface,
            Padding = new Padding(0),
        };
        _cartPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, _cartPanel.Width, _cartPanel.Height, 12, 12));
        _cartPanel.SizeChanged += (s, e) =>
            _cartPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, _cartPanel.Width, _cartPanel.Height, 12, 12));

        // Cart Header
        var cartHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 55,
            BackColor = Color.Transparent,
            Padding = new Padding(20, 0, 20, 0),
        };

        var cartTitle = new Label
        {
            Text = "🛒  Shopping Cart",
            Font = ThemeManager.TitleFont,
            ForeColor = ThemeManager.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
        };
        cartHeader.Controls.Add(cartTitle);

        _itemCountLabel = new Label
        {
            Text = "0 items",
            Font = ThemeManager.SmallFont,
            ForeColor = ThemeManager.TextMuted,
            Dock = DockStyle.Right,
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleRight,
            BackColor = Color.Transparent,
        };
        cartHeader.Controls.Add(_itemCountLabel);

        var clearBtn = new Label
        {
            Text = "Clear",
            Font = ThemeManager.SmallBoldFont,
            ForeColor = ThemeManager.Danger,
            Dock = DockStyle.Right,
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand,
            BackColor = Color.Transparent,
            Padding = new Padding(8, 0, 8, 0),
        };
        clearBtn.Click += (s, e) => ClearCart();
        cartHeader.Controls.Add(clearBtn);

        _cartPanel.Controls.Add(cartHeader);

        var headerSep = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = ThemeManager.Border };
        _cartPanel.Controls.Add(headerSep);

        // Cart items scrollable area
        _cartItemsContainer = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.Transparent,
            Padding = new Padding(10, 5, 10, 5),
        };
        _cartPanel.Controls.Add(_cartItemsContainer);

        // ─── Bottom: Totals + Actions ───
        var bottomPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 260,
            BackColor = ThemeManager.Card,
            Padding = new Padding(20, 15, 20, 15),
        };

        var bottomSep = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = ThemeManager.Border };
        bottomPanel.Controls.Add(bottomSep);

        // Discount row
        var discountRow = new Panel { Dock = DockStyle.Top, Height = 35, BackColor = Color.Transparent };
        var discLabel = ThemeManager.CreateLabel("Discount %", ThemeManager.SmallFont, ThemeManager.TextSecondary);
        discLabel.Dock = DockStyle.Left;
        discLabel.TextAlign = ContentAlignment.MiddleLeft;
        discountRow.Controls.Add(discLabel);

        _discountInput = ThemeManager.CreateNumericUpDown(0, 100, 1, 80);
        _discountInput.Dock = DockStyle.Right;
        _discountInput.ValueChanged += (s, e) => UpdateTotals();
        discountRow.Controls.Add(_discountInput);
        bottomPanel.Controls.Add(discountRow);

        // Subtotal row
        var subRow = new Panel { Dock = DockStyle.Top, Height = 30, BackColor = Color.Transparent };
        var subLabel = ThemeManager.CreateLabel("Subtotal", ThemeManager.BodyFont, ThemeManager.TextSecondary);
        subLabel.Dock = DockStyle.Left; subLabel.TextAlign = ContentAlignment.MiddleLeft;
        subRow.Controls.Add(subLabel);
        _subtotalLabel = ThemeManager.CreateLabel($"{_currency} 0.00", ThemeManager.BodyBoldFont, ThemeManager.TextPrimary);
        _subtotalLabel.Dock = DockStyle.Right; _subtotalLabel.TextAlign = ContentAlignment.MiddleRight;
        subRow.Controls.Add(_subtotalLabel);
        bottomPanel.Controls.Add(subRow);

        // Tax row
        var taxRow = new Panel { Dock = DockStyle.Top, Height = 30, BackColor = Color.Transparent };
        var taxLabel = ThemeManager.CreateLabel($"Tax ({_taxRate}%)", ThemeManager.BodyFont, ThemeManager.TextSecondary);
        taxLabel.Dock = DockStyle.Left; taxLabel.TextAlign = ContentAlignment.MiddleLeft;
        taxRow.Controls.Add(taxLabel);
        _taxLabel = ThemeManager.CreateLabel($"{_currency} 0.00", ThemeManager.BodyBoldFont, ThemeManager.TextPrimary);
        _taxLabel.Dock = DockStyle.Right; _taxLabel.TextAlign = ContentAlignment.MiddleRight;
        taxRow.Controls.Add(_taxLabel);
        bottomPanel.Controls.Add(taxRow);

        // Total row 
        var totalSep = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = ThemeManager.Border };
        bottomPanel.Controls.Add(totalSep);

        var totalRow = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Color.Transparent };
        var totLabel = ThemeManager.CreateLabel("TOTAL", ThemeManager.TitleFont, ThemeManager.Accent);
        totLabel.Dock = DockStyle.Left; totLabel.TextAlign = ContentAlignment.MiddleLeft;
        totalRow.Controls.Add(totLabel);
        _totalLabel = ThemeManager.CreateLabel($"{_currency} 0.00", new Font("Segoe UI", 16, FontStyle.Bold), ThemeManager.Accent);
        _totalLabel.Dock = DockStyle.Right; _totalLabel.TextAlign = ContentAlignment.MiddleRight;
        totalRow.Controls.Add(_totalLabel);
        bottomPanel.Controls.Add(totalRow);

        // Payment buttons
        var btnRow = new Panel { Dock = DockStyle.Bottom, Height = 50, BackColor = Color.Transparent };
        var cashBtn = ThemeManager.CreateButton("💵  Pay Cash", ThemeManager.Success, 160, 44);
        cashBtn.Dock = DockStyle.Left;
        cashBtn.Click += (s, e) => ProcessPayment("Cash");
        btnRow.Controls.Add(cashBtn);

        var cardBtn = ThemeManager.CreateButton("💳  Pay Card", ThemeManager.Info, 160, 44);
        cardBtn.Dock = DockStyle.Right;
        cardBtn.Click += (s, e) => ProcessPayment("Card");
        btnRow.Controls.Add(cardBtn);
        bottomPanel.Controls.Add(btnRow);

        _cartPanel.Controls.Add(bottomPanel);

        // Fix Z-order
        _cartPanel.Controls.SetChildIndex(cartHeader, 4);
        _cartPanel.Controls.SetChildIndex(headerSep, 3);
        _cartPanel.Controls.SetChildIndex(_cartItemsContainer, 1);
        _cartPanel.Controls.SetChildIndex(bottomPanel, 0);

        this.Controls.Add(_cartPanel);

        // Load category filter
        LoadCategories();
    }

    private void LoadCategories()
    {
        _categoryFilter.Items.Clear();
        _categoryFilter.Items.Add("All Categories");
        var categories = CategoryRepository.GetAll(true);
        foreach (var cat in categories)
            _categoryFilter.Items.Add(cat);
        _categoryFilter.DisplayMember = "Name";
        _categoryFilter.SelectedIndex = 0;
    }

    private void LoadProducts()
    {
        _productGrid.SuspendLayout();
        _productGrid.Controls.Clear();

        var search = _searchBox.Text.Trim();
        int? catId = null;
        if (_categoryFilter.SelectedIndex > 0 && _categoryFilter.SelectedItem is Category cat)
            catId = cat.Id;

        var products = ProductRepository.GetAll(search, catId, true);

        foreach (var product in products)
        {
            var card = CreateProductCard(product);
            _productGrid.Controls.Add(card);
        }

        if (products.Count == 0)
        {
            var emptyLabel = ThemeManager.CreateLabel("No products found", ThemeManager.BodyFont, ThemeManager.TextMuted);
            emptyLabel.Size = new Size(300, 100);
            emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
            _productGrid.Controls.Add(emptyLabel);
        }

        _productGrid.ResumeLayout(true);
    }

    private Panel CreateProductCard(Product product)
    {
        var card = new Panel
        {
            Size = new Size(170, 120),
            BackColor = ThemeManager.Card,
            Margin = new Padding(5),
            Cursor = Cursors.Hand,
            Tag = product,
            Padding = new Padding(12),
        };
        card.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, card.Width, card.Height, 10, 10));

        var nameLabel = new Label
        {
            Text = product.Name,
            Font = ThemeManager.BodyBoldFont,
            ForeColor = ThemeManager.TextPrimary,
            Location = new Point(12, 12),
            Size = new Size(146, 36),
            BackColor = Color.Transparent,
        };

        var priceLabel = new Label
        {
            Text = $"{_currency} {product.SellingPrice:N2}",
            Font = ThemeManager.TitleFont,
            ForeColor = ThemeManager.Accent,
            Location = new Point(12, 55),
            AutoSize = true,
            BackColor = Color.Transparent,
        };

        var stockColor = product.StockQuantity <= 0 ? ThemeManager.Danger :
                         product.StockQuantity <= 10 ? ThemeManager.Warning : ThemeManager.Success;
        var stockLabel = new Label
        {
            Text = product.StockQuantity <= 0 ? "Out of stock" : $"Stock: {product.StockQuantity}",
            Font = ThemeManager.SmallFont,
            ForeColor = stockColor,
            Location = new Point(12, 88),
            AutoSize = true,
            BackColor = Color.Transparent,
        };

        card.Controls.AddRange(new Control[] { nameLabel, priceLabel, stockLabel });

        // Click handlers
        void OnClick(object? s, EventArgs e)
        {
            if (product.StockQuantity <= 0)
            {
                MessageBox.Show("This product is out of stock!", "Out of Stock",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AddToCart(product);
        }

        card.Click += OnClick;
        nameLabel.Click += OnClick;
        priceLabel.Click += OnClick;
        stockLabel.Click += OnClick;
        nameLabel.Cursor = Cursors.Hand;
        priceLabel.Cursor = Cursors.Hand;
        stockLabel.Cursor = Cursors.Hand;

        // Hover
        void OnEnter(object? s, EventArgs e) => card.BackColor = ThemeManager.CardHover;
        void OnLeave(object? s, EventArgs e) => card.BackColor = ThemeManager.Card;
        card.MouseEnter += OnEnter; card.MouseLeave += OnLeave;
        nameLabel.MouseEnter += OnEnter; nameLabel.MouseLeave += OnLeave;
        priceLabel.MouseEnter += OnEnter; priceLabel.MouseLeave += OnLeave;
        stockLabel.MouseEnter += OnEnter; stockLabel.MouseLeave += OnLeave;

        return card;
    }

    private void AddToCart(Product product)
    {
        var existing = _cartItems.FirstOrDefault(c => c.ProductId == product.Id);
        if (existing != null)
        {
            if (existing.Quantity >= product.StockQuantity)
            {
                MessageBox.Show("Cannot add more than available stock!", "Stock Limit",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            existing.Quantity++;
        }
        else
        {
            _cartItems.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.SellingPrice,
                Quantity = 1,
                MaxStock = product.StockQuantity,
            });
        }
        RefreshCart();
    }

    private void RefreshCart()
    {
        _cartItemsContainer.SuspendLayout();
        _cartItemsContainer.Controls.Clear();

        if (_cartItems.Count == 0)
        {
            var emptyLabel = ThemeManager.CreateLabel("Cart is empty", ThemeManager.BodyFont, ThemeManager.TextMuted);
            emptyLabel.Size = new Size(340, 60);
            emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
            emptyLabel.Dock = DockStyle.Top;
            _cartItemsContainer.Controls.Add(emptyLabel);
        }
        else
        {
            for (int i = _cartItems.Count - 1; i >= 0; i--)
            {
                var item = _cartItems[i];
                var row = CreateCartItemRow(item, i);
                row.Dock = DockStyle.Top;
                _cartItemsContainer.Controls.Add(row);
            }
        }

        _cartItemsContainer.ResumeLayout(true);
        _itemCountLabel.Text = $"{_cartItems.Sum(c => c.Quantity)} items";
        UpdateTotals();
    }

    private Panel CreateCartItemRow(CartItem item, int index)
    {
        var row = new Panel
        {
            Height = 70,
            BackColor = Color.Transparent,
            Padding = new Padding(5, 5, 5, 5),
        };

        var nameLabel = new Label
        {
            Text = item.ProductName,
            Font = ThemeManager.BodyBoldFont,
            ForeColor = ThemeManager.TextPrimary,
            Location = new Point(5, 8),
            Size = new Size(200, 20),
            BackColor = Color.Transparent,
        };
        row.Controls.Add(nameLabel);

        var priceLabel = new Label
        {
            Text = $"{_currency} {item.UnitPrice:N2} × {item.Quantity} = {_currency} {item.Total:N2}",
            Font = ThemeManager.SmallFont,
            ForeColor = ThemeManager.TextSecondary,
            Location = new Point(5, 32),
            AutoSize = true,
            BackColor = Color.Transparent,
        };
        row.Controls.Add(priceLabel);

        // Quantity controls
        var minusBtn = new Button
        {
            Text = "−",
            Size = new Size(28, 28),
            FlatStyle = FlatStyle.Flat,
            BackColor = ThemeManager.Card,
            ForeColor = ThemeManager.TextPrimary,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Location = new Point(245, 8),
            Cursor = Cursors.Hand,
        };
        minusBtn.FlatAppearance.BorderSize = 0;
        minusBtn.Click += (s, e) =>
        {
            if (item.Quantity > 1) { item.Quantity--; RefreshCart(); }
            else { _cartItems.RemoveAt(index); RefreshCart(); }
        };
        row.Controls.Add(minusBtn);

        var qtyLabel = new Label
        {
            Text = item.Quantity.ToString(),
            Font = ThemeManager.BodyBoldFont,
            ForeColor = ThemeManager.TextPrimary,
            Size = new Size(30, 28),
            Location = new Point(275, 8),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
        };
        row.Controls.Add(qtyLabel);

        var plusBtn = new Button
        {
            Text = "+",
            Size = new Size(28, 28),
            FlatStyle = FlatStyle.Flat,
            BackColor = ThemeManager.Primary,
            ForeColor = ThemeManager.TextPrimary,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Location = new Point(307, 8),
            Cursor = Cursors.Hand,
        };
        plusBtn.FlatAppearance.BorderSize = 0;
        plusBtn.Click += (s, e) =>
        {
            if (item.Quantity < item.MaxStock) { item.Quantity++; RefreshCart(); }
        };
        row.Controls.Add(plusBtn);

        // Remove button
        var removeBtn = new Label
        {
            Text = "✕",
            Font = ThemeManager.SmallFont,
            ForeColor = ThemeManager.Danger,
            Size = new Size(20, 20),
            Location = new Point(340, 12),
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand,
            BackColor = Color.Transparent,
        };
        removeBtn.Click += (s, e) => { _cartItems.RemoveAt(index); RefreshCart(); };
        row.Controls.Add(removeBtn);

        // Bottom separator
        var sep = new Panel
        {
            Height = 1,
            Dock = DockStyle.Bottom,
            BackColor = ThemeManager.Border,
        };
        row.Controls.Add(sep);

        return row;
    }

    private void UpdateTotals()
    {
        var subtotal = _cartItems.Sum(c => c.Total);
        var discountPercent = _discountInput.Value;
        var discountAmount = subtotal * (discountPercent / 100);
        var afterDiscount = subtotal - discountAmount;
        var taxAmount = afterDiscount * (_taxRate / 100);
        var total = afterDiscount + taxAmount;

        _subtotalLabel.Text = $"{_currency} {subtotal:N2}";
        _taxLabel.Text = $"{_currency} {taxAmount:N2}";
        _totalLabel.Text = $"{_currency} {total:N2}";
    }

    private void ClearCart()
    {
        if (_cartItems.Count == 0) return;
        if (MessageBox.Show("Clear all items from cart?", "Clear Cart",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            _cartItems.Clear();
            _discountInput.Value = 0;
            RefreshCart();
        }
    }

    private void ProcessPayment(string method)
    {
        if (_cartItems.Count == 0)
        {
            MessageBox.Show("Cart is empty!", "No Items", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var subtotal = _cartItems.Sum(c => c.Total);
        var discountPercent = _discountInput.Value;
        var discountAmount = subtotal * (discountPercent / 100);
        var afterDiscount = subtotal - discountAmount;
        var taxAmount = afterDiscount * (_taxRate / 100);
        var total = afterDiscount + taxAmount;

        decimal paidAmount = total;
        decimal changeAmount = 0;

        if (method == "Cash")
        {
            var payDialog = new Form
            {
                Text = "Cash Payment",
                Size = new Size(350, 260),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = ThemeManager.Surface,
                ForeColor = ThemeManager.TextPrimary,
            };

            var totalLbl = ThemeManager.CreateLabel($"Total: {_currency} {total:N2}", ThemeManager.SubHeaderFont, ThemeManager.Accent);
            totalLbl.Location = new Point(30, 20);
            payDialog.Controls.Add(totalLbl);

            var amtLabel = ThemeManager.CreateLabel("Amount Received:", ThemeManager.BodyFont, ThemeManager.TextSecondary);
            amtLabel.Location = new Point(30, 65);
            payDialog.Controls.Add(amtLabel);

            var amtInput = ThemeManager.CreateNumericUpDown(0, 9999999, 2, 260);
            amtInput.Location = new Point(30, 90);
            amtInput.Value = Math.Ceiling(total / 10) * 10; // Round up to nearest 10
            amtInput.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            amtInput.Height = 40;
            payDialog.Controls.Add(amtInput);

            var changeLbl = ThemeManager.CreateLabel($"Change: {_currency} {(amtInput.Value - total):N2}", ThemeManager.TitleFont, ThemeManager.Success);
            changeLbl.Location = new Point(30, 140);
            payDialog.Controls.Add(changeLbl);

            amtInput.ValueChanged += (s, e) =>
                changeLbl.Text = $"Change: {_currency} {(amtInput.Value - total):N2}";

            var confirmBtn = ThemeManager.CreateButton("✓ Confirm Payment", ThemeManager.Success, 260, 42);
            confirmBtn.Location = new Point(30, 175);
            confirmBtn.Click += (s, e) =>
            {
                if (amtInput.Value < total)
                {
                    MessageBox.Show("Amount received is less than total!", "Insufficient",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                payDialog.Tag = amtInput.Value;
                payDialog.DialogResult = DialogResult.OK;
                payDialog.Close();
            };
            payDialog.Controls.Add(confirmBtn);

            if (payDialog.ShowDialog() != DialogResult.OK) return;
            paidAmount = (decimal)payDialog.Tag;
            changeAmount = paidAmount - total;
        }

        // Create sale
        try
        {
            var sale = new Sale
            {
                InvoiceNumber = DatabaseHelper.GenerateInvoiceNumber(),
                UserId = _currentUser.Id,
                SubTotal = subtotal,
                DiscountPercent = discountPercent,
                DiscountAmount = discountAmount,
                TaxPercent = _taxRate,
                TaxAmount = taxAmount,
                TotalAmount = total,
                PaidAmount = paidAmount,
                ChangeAmount = changeAmount,
                PaymentMethod = method,
                Items = _cartItems.Select(c => new SaleItem
                {
                    ProductId = c.ProductId,
                    ProductName = c.ProductName,
                    UnitPrice = c.UnitPrice,
                    Quantity = c.Quantity,
                    Discount = c.Discount,
                    Total = c.Total,
                }).ToList(),
            };

            SaleRepository.CreateSale(sale);

            var msg = method == "Cash"
                ? $"Payment successful!\n\nInvoice: {sale.InvoiceNumber}\nTotal: {_currency} {total:N2}\nPaid: {_currency} {paidAmount:N2}\nChange: {_currency} {changeAmount:N2}"
                : $"Card payment successful!\n\nInvoice: {sale.InvoiceNumber}\nTotal: {_currency} {total:N2}";

            MessageBox.Show(msg, "Sale Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _cartItems.Clear();
            _discountInput.Value = 0;
            RefreshCart();
            LoadProducts(); // Refresh stock
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error processing sale: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
