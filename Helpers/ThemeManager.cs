namespace desktop_pos.Helpers;

/// <summary>
/// Centralized theme/styling manager — B Graphics orange/gold + dark grey theme.
/// Provides colors, fonts, and factory methods for creating consistently styled
/// WinForms controls with a modern, clearly visible professional UI.
/// Includes DPI-aware scaling for full responsiveness across laptops and desktops.
/// </summary>
public static class ThemeManager
{
    // ═══════════════════════════════════════════════════════════
    //  COLOR PALETTE — Orange/Gold Gradient + Dark Grey
    // ═══════════════════════════════════════════════════════════

    // ─── Core Dark Grey Colors ───
    public static readonly Color Background = ColorTranslator.FromHtml("#1A1A1A");     // Main background
    public static readonly Color Surface = ColorTranslator.FromHtml("#242424");         // Cards, panels
    public static readonly Color Card = ColorTranslator.FromHtml("#2E2E2E");            // Elevated cards
    public static readonly Color CardHover = ColorTranslator.FromHtml("#383838");       // Hover state

    // ─── Orange/Gold Accent Colors (from logo) ───
    public static readonly Color Primary = ColorTranslator.FromHtml("#F57C00");         // Orange (main)
    public static readonly Color PrimaryDark = ColorTranslator.FromHtml("#E65100");     // Deep orange
    public static readonly Color PrimaryLight = ColorTranslator.FromHtml("#FFB74D");    // Light orange
    public static readonly Color Accent = ColorTranslator.FromHtml("#FFC107");          // Gold/amber
    public static readonly Color AccentLight = ColorTranslator.FromHtml("#FFD54F");     // Light gold

    // ─── Status Colors ───
    public static readonly Color Success = ColorTranslator.FromHtml("#66BB6A");         // Bright green
    public static readonly Color Warning = ColorTranslator.FromHtml("#FFA726");         // Amber
    public static readonly Color Danger = ColorTranslator.FromHtml("#EF5350");          // Red
    public static readonly Color Info = ColorTranslator.FromHtml("#42A5F5");            // Blue

    // ─── Text Colors (high contrast) ───
    public static readonly Color TextPrimary = ColorTranslator.FromHtml("#F5F5F5");     // Bright white
    public static readonly Color TextSecondary = ColorTranslator.FromHtml("#BDBDBD");   // Light grey
    public static readonly Color TextMuted = ColorTranslator.FromHtml("#757575");       // Muted grey
    public static readonly Color TextOnAccent = ColorTranslator.FromHtml("#1A1A1A");    // Dark text on orange

    // ─── UI Component Colors ───
    public static readonly Color Border = ColorTranslator.FromHtml("#3A3A3A");          // Subtle border
    public static readonly Color SidebarBg = ColorTranslator.FromHtml("#141414");       // Sidebar
    public static readonly Color InputBg = ColorTranslator.FromHtml("#2A2A2A");         // Input field bg
    public static readonly Color InputBorder = ColorTranslator.FromHtml("#444444");     // Input border
    public static readonly Color HeaderBg = ColorTranslator.FromHtml("#1E1E1E");        // Header bar

    // ─── Fonts (clear, modern) ───
    public static readonly Font HeaderFont = new("Segoe UI", 22, FontStyle.Bold);
    public static readonly Font SubHeaderFont = new("Segoe UI", 15, FontStyle.Bold);
    public static readonly Font TitleFont = new("Segoe UI", 12, FontStyle.Bold);
    public static readonly Font BodyFont = new("Segoe UI", 10, FontStyle.Regular);
    public static readonly Font BodyBoldFont = new("Segoe UI", 10, FontStyle.Bold);
    public static readonly Font SmallFont = new("Segoe UI", 9, FontStyle.Regular);
    public static readonly Font SmallBoldFont = new("Segoe UI", 9, FontStyle.Bold);
    public static readonly Font ButtonFont = new("Segoe UI Semibold", 10, FontStyle.Bold);
    public static readonly Font BigNumberFont = new("Segoe UI", 28, FontStyle.Bold);
    public static readonly Font SidebarFont = new("Segoe UI", 10, FontStyle.Regular);
    public static readonly Font SidebarActiveFont = new("Segoe UI Semibold", 10, FontStyle.Bold);

    // ─── Base Sizing (at 96 DPI / 100% scale) ───
    public const int SidebarWidth = 250;
    public const int CardRadius = 12;
    public const int ButtonRadius = 8;
    public const int InputHeight = 40;
    public const int ButtonHeight = 40;

    // ═══════════════════════════════════════════════════════════
    //  DPI / SCALING HELPERS
    // ═══════════════════════════════════════════════════════════

    /// <summary>
    /// Returns the current DPI scale factor relative to 96 DPI.
    /// e.g., 1.0 at 100%, 1.25 at 125%, 1.5 at 150%.
    /// </summary>
    public static float GetDpiScale()
    {
        using var g = Graphics.FromHwnd(IntPtr.Zero);
        return g.DpiX / 96f;
    }

    /// <summary>
    /// Scales an integer value by the current DPI factor.
    /// </summary>
    public static int ScaleInt(int value)
    {
        return (int)(value * GetDpiScale());
    }

    /// <summary>
    /// Scales a Size value by the current DPI factor.
    /// </summary>
    public static Size ScaleSize(int width, int height)
    {
        var s = GetDpiScale();
        return new Size((int)(width * s), (int)(height * s));
    }

    /// <summary>
    /// Returns the sidebar width scaled for the current DPI.
    /// </summary>
    public static int ScaledSidebarWidth => ScaleInt(SidebarWidth);

    /// <summary>
    /// Returns the input height scaled for the current DPI.
    /// </summary>
    public static int ScaledInputHeight => ScaleInt(InputHeight);

    /// <summary>
    /// Returns the button height scaled for the current DPI.
    /// </summary>
    public static int ScaledButtonHeight => ScaleInt(ButtonHeight);

    // ─── Win32 Rounded Corner Support ───
    [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
    public static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

    // ═══════════════════════════════════════════════════════════
    //  FACTORY METHODS
    // ═══════════════════════════════════════════════════════════

    public static void StyleForm(Form form)
    {
        form.BackColor = Background;
        form.ForeColor = TextPrimary;
        form.Font = BodyFont;
    }

    public static Button CreateButton(string text, Color bgColor, int width = 130, int height = 40)
    {
        var btn = new Button
        {
            Text = text,
            Size = new Size(width, height),
            FlatStyle = FlatStyle.Flat,
            BackColor = bgColor,
            ForeColor = TextPrimary,
            Font = ButtonFont,
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(bgColor, 0.15f);
        btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(bgColor, 0.1f);
        btn.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, btn.Width, btn.Height, ButtonRadius, ButtonRadius));
        btn.SizeChanged += (s, e) =>
        {
            btn.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, btn.Width, btn.Height, ButtonRadius, ButtonRadius));
        };
        return btn;
    }

    public static TextBox CreateTextBox(string placeholder = "", int width = 250)
    {
        var txt = new TextBox
        {
            Size = new Size(width, InputHeight),
            BackColor = InputBg,
            ForeColor = TextPrimary,
            Font = BodyFont,
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = placeholder,
        };
        return txt;
    }

    public static Label CreateLabel(string text, Font? font = null, Color? color = null)
    {
        return new Label
        {
            Text = text,
            Font = font ?? BodyFont,
            ForeColor = color ?? TextPrimary,
            AutoSize = true,
            BackColor = Color.Transparent,
        };
    }

    public static Panel CreateCard(int width = 280, int height = 140)
    {
        var panel = new Panel
        {
            Size = new Size(width, height),
            BackColor = Card,
            Padding = new Padding(20),
        };
        panel.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, panel.Width, panel.Height, CardRadius, CardRadius));
        panel.SizeChanged += (s, e) =>
        {
            panel.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, panel.Width, panel.Height, CardRadius, CardRadius));
        };
        return panel;
    }

    public static void StyleDataGridView(DataGridView dgv)
    {
        dgv.BackgroundColor = Surface;
        dgv.GridColor = Border;
        dgv.BorderStyle = BorderStyle.None;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.RowHeadersVisible = false;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.ReadOnly = true;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.Font = BodyFont;
        dgv.RowTemplate.Height = 44;
        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersHeight = 48;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = ColorTranslator.FromHtml("#242424"),
            ForeColor = TextPrimary,
            SelectionBackColor = ColorTranslator.FromHtml("#3D3000"),   // Dark gold selection
            SelectionForeColor = Accent,
            Font = BodyFont,
            Padding = new Padding(10, 5, 10, 5),
        };

        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = ColorTranslator.FromHtml("#2A2A2A"),
            ForeColor = TextPrimary,
            SelectionBackColor = ColorTranslator.FromHtml("#3D3000"),
            SelectionForeColor = Accent,
            Font = BodyFont,
            Padding = new Padding(10, 5, 10, 5),
        };

        dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = ColorTranslator.FromHtml("#1A1A1A"),
            ForeColor = Primary,                                       // Orange header text
            Font = SmallBoldFont,
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(10, 5, 10, 5),
        };
    }

    public static ComboBox CreateComboBox(int width = 250)
    {
        var cmb = new ComboBox
        {
            Size = new Size(width, InputHeight),
            BackColor = InputBg,
            ForeColor = TextPrimary,
            Font = BodyFont,
            FlatStyle = FlatStyle.Flat,
            DropDownStyle = ComboBoxStyle.DropDownList,
        };
        return cmb;
    }

    public static NumericUpDown CreateNumericUpDown(decimal min = 0, decimal max = 999999, int decimalPlaces = 2, int width = 150)
    {
        var nud = new NumericUpDown
        {
            Size = new Size(width, InputHeight),
            BackColor = InputBg,
            ForeColor = TextPrimary,
            Font = BodyFont,
            Minimum = min,
            Maximum = max,
            DecimalPlaces = decimalPlaces,
            BorderStyle = BorderStyle.FixedSingle,
        };
        return nud;
    }

    public static DateTimePicker CreateDatePicker(int width = 200)
    {
        var dtp = new DateTimePicker
        {
            Size = new Size(width, InputHeight),
            Font = BodyFont,
            Format = DateTimePickerFormat.Short,
            CalendarForeColor = TextPrimary,
            CalendarMonthBackground = InputBg,
        };
        return dtp;
    }

    /// <summary>
    /// Loads the B Graphics logo from the Assets folder.
    /// Returns null if not found.
    /// </summary>
    public static Image? LoadLogo(int width = 40, int height = 40)
    {
        try
        {
            var logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo.png");
            if (File.Exists(logoPath))
            {
                var img = Image.FromFile(logoPath);
                return new Bitmap(img, new Size(width, height));
            }
        }
        catch { }
        return null;
    }
}
