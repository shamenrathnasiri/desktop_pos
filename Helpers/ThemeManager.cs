namespace desktop_pos.Helpers;

/// <summary>
/// Centralized theme/styling manager — B Graphics orange/gold + dark grey theme.
/// Provides colors, fonts, and factory methods for creating consistently styled
/// WinForms controls with a modern, clearly visible professional UI.
/// High-contrast, large readable fonts for excellent visibility.
/// </summary>
public static class ThemeManager
{
    // ═══════════════════════════════════════════════════════════
    //  COLOR PALETTE — Orange/Gold Gradient + Dark Grey
    //  High Contrast for maximum readability
    // ═══════════════════════════════════════════════════════════

    // ─── Core Dark Grey Colors ───
    public static readonly Color Background = ColorTranslator.FromHtml("#1E1E1E");     // Main background
    public static readonly Color Surface = ColorTranslator.FromHtml("#282828");         // Cards, panels
    public static readonly Color Card = ColorTranslator.FromHtml("#333333");            // Elevated cards
    public static readonly Color CardHover = ColorTranslator.FromHtml("#3E3E3E");       // Hover state

    // ─── Orange/Gold Accent Colors (from logo) ───
    public static readonly Color Primary = ColorTranslator.FromHtml("#FF8C00");         // Bright orange (main)
    public static readonly Color PrimaryDark = ColorTranslator.FromHtml("#E65100");     // Deep orange
    public static readonly Color PrimaryLight = ColorTranslator.FromHtml("#FFB74D");    // Light orange
    public static readonly Color Accent = ColorTranslator.FromHtml("#FFD54F");          // Bright gold/amber
    public static readonly Color AccentLight = ColorTranslator.FromHtml("#FFE082");     // Light gold

    // ─── Status Colors (brighter for visibility) ───
    public static readonly Color Success = ColorTranslator.FromHtml("#4CAF50");         // Green
    public static readonly Color Warning = ColorTranslator.FromHtml("#FFB300");         // Amber
    public static readonly Color Danger = ColorTranslator.FromHtml("#F44336");          // Red
    public static readonly Color Info = ColorTranslator.FromHtml("#2196F3");            // Blue

    // ─── Text Colors (HIGH CONTRAST for readability) ───
    public static readonly Color TextPrimary = ColorTranslator.FromHtml("#FFFFFF");     // Pure white
    public static readonly Color TextSecondary = ColorTranslator.FromHtml("#D0D0D0");   // Light grey
    public static readonly Color TextMuted = ColorTranslator.FromHtml("#999999");       // Medium grey (brighter)
    public static readonly Color TextOnAccent = ColorTranslator.FromHtml("#1A1A1A");    // Dark text on orange

    // ─── UI Component Colors (better contrast) ───
    public static readonly Color Border = ColorTranslator.FromHtml("#505050");          // Visible border
    public static readonly Color SidebarBg = ColorTranslator.FromHtml("#141414");       // Sidebar
    public static readonly Color InputBg = ColorTranslator.FromHtml("#1A1A1A");         // Input field bg (darker)
    public static readonly Color InputBorder = ColorTranslator.FromHtml("#666666");     // Visible input border
    public static readonly Color HeaderBg = ColorTranslator.FromHtml("#1E1E1E");        // Header bar

    // ─── Fonts (LARGER, clear, modern) ───
    public static readonly Font HeaderFont = new("Segoe UI", 24, FontStyle.Bold);
    public static readonly Font SubHeaderFont = new("Segoe UI", 16, FontStyle.Bold);
    public static readonly Font TitleFont = new("Segoe UI", 13, FontStyle.Bold);
    public static readonly Font BodyFont = new("Segoe UI", 11, FontStyle.Regular);
    public static readonly Font BodyBoldFont = new("Segoe UI", 11, FontStyle.Bold);
    public static readonly Font SmallFont = new("Segoe UI", 10, FontStyle.Regular);
    public static readonly Font SmallBoldFont = new("Segoe UI", 10, FontStyle.Bold);
    public static readonly Font ButtonFont = new("Segoe UI Semibold", 11, FontStyle.Bold);
    public static readonly Font BigNumberFont = new("Segoe UI", 32, FontStyle.Bold);
    public static readonly Font SidebarFont = new("Segoe UI", 11, FontStyle.Regular);
    public static readonly Font SidebarActiveFont = new("Segoe UI Semibold", 11, FontStyle.Bold);

    // ─── Sizing ───
    public const int SidebarWidth = 260;
    public const int CardRadius = 12;
    public const int ButtonRadius = 8;
    public const int InputHeight = 42;
    public const int ButtonHeight = 44;

    // ─── Win32 Rounded Corner Support ───
    [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
    public static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

    // ═══════════════════════════════════════════════════════════
    //  DPI / SCALING HELPERS
    // ═══════════════════════════════════════════════════════════

    /// <summary>
    /// Returns the current DPI scale factor relative to 96 DPI.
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

    // ═══════════════════════════════════════════════════════════
    //  FACTORY METHODS
    // ═══════════════════════════════════════════════════════════

    public static void StyleForm(Form form)
    {
        form.BackColor = Background;
        form.ForeColor = TextPrimary;
        form.Font = BodyFont;
    }

    public static Button CreateButton(string text, Color bgColor, int width = 140, int height = 44)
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
        dgv.RowTemplate.Height = 48;
        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersHeight = 52;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = ColorTranslator.FromHtml("#282828"),
            ForeColor = TextPrimary,
            SelectionBackColor = ColorTranslator.FromHtml("#4A3500"),   // Warm gold selection
            SelectionForeColor = Accent,
            Font = BodyFont,
            Padding = new Padding(12, 6, 12, 6),
        };

        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = ColorTranslator.FromHtml("#303030"),
            ForeColor = TextPrimary,
            SelectionBackColor = ColorTranslator.FromHtml("#4A3500"),
            SelectionForeColor = Accent,
            Font = BodyFont,
            Padding = new Padding(12, 6, 12, 6),
        };

        dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = ColorTranslator.FromHtml("#1A1A1A"),
            ForeColor = Primary,                                       // Bright orange header text
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(12, 6, 12, 6),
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
