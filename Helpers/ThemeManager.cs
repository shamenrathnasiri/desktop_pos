namespace desktop_pos.Helpers;

public static class ThemeManager
{
    // ─── Core Colors ───
    public static readonly Color Background = ColorTranslator.FromHtml("#1A1A2E");
    public static readonly Color Surface = ColorTranslator.FromHtml("#232340");
    public static readonly Color Card = ColorTranslator.FromHtml("#2D2D4A");
    public static readonly Color CardHover = ColorTranslator.FromHtml("#383860");

    // ─── Accent Colors ───
    public static readonly Color Primary = ColorTranslator.FromHtml("#7C5CFC");
    public static readonly Color PrimaryDark = ColorTranslator.FromHtml("#5A3FD4");
    public static readonly Color PrimaryLight = ColorTranslator.FromHtml("#9B85FF");
    public static readonly Color Accent = ColorTranslator.FromHtml("#00D4AA");

    // ─── Status Colors ───
    public static readonly Color Success = ColorTranslator.FromHtml("#4CAF50");
    public static readonly Color Warning = ColorTranslator.FromHtml("#FF9800");
    public static readonly Color Danger = ColorTranslator.FromHtml("#F44336");
    public static readonly Color Info = ColorTranslator.FromHtml("#2196F3");

    // ─── Text Colors ───
    public static readonly Color TextPrimary = Color.White;
    public static readonly Color TextSecondary = ColorTranslator.FromHtml("#A0A0B8");
    public static readonly Color TextMuted = ColorTranslator.FromHtml("#6B6B80");

    // ─── UI Component Colors ───
    public static readonly Color Border = ColorTranslator.FromHtml("#3A3A55");
    public static readonly Color SidebarBg = ColorTranslator.FromHtml("#141428");
    public static readonly Color InputBg = ColorTranslator.FromHtml("#252540");
    public static readonly Color InputBorder = ColorTranslator.FromHtml("#3E3E5E");
    public static readonly Color ScrollbarBg = ColorTranslator.FromHtml("#2A2A45");

    // ─── Fonts ───
    public static readonly Font HeaderFont = new("Segoe UI", 22, FontStyle.Bold);
    public static readonly Font SubHeaderFont = new("Segoe UI", 15, FontStyle.Bold);
    public static readonly Font TitleFont = new("Segoe UI", 12, FontStyle.Bold);
    public static readonly Font BodyFont = new("Segoe UI", 10, FontStyle.Regular);
    public static readonly Font BodyBoldFont = new("Segoe UI", 10, FontStyle.Bold);
    public static readonly Font SmallFont = new("Segoe UI", 9, FontStyle.Regular);
    public static readonly Font SmallBoldFont = new("Segoe UI", 9, FontStyle.Bold);
    public static readonly Font ButtonFont = new("Segoe UI Semibold", 10, FontStyle.Bold);
    public static readonly Font BigNumberFont = new("Segoe UI", 28, FontStyle.Bold);
    public static readonly Font MonoFont = new("Cascadia Code", 11, FontStyle.Regular);
    public static readonly Font SidebarFont = new("Segoe UI", 10, FontStyle.Regular);
    public static readonly Font SidebarActiveFont = new("Segoe UI Semibold", 10, FontStyle.Bold);

    // ─── Sizing ───
    public const int SidebarWidth = 240;
    public const int CardRadius = 12;
    public const int ButtonRadius = 8;
    public const int InputHeight = 40;
    public const int ButtonHeight = 38;

    // ─── Style Methods ───

    public static void StyleForm(Form form)
    {
        form.BackColor = Background;
        form.ForeColor = TextPrimary;
        form.Font = BodyFont;
    }

    public static Button CreateButton(string text, Color bgColor, int width = 120, int height = 38)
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

    public static TextBox CreateSearchBox(string placeholder = "Search...", int width = 300)
    {
        var txt = CreateTextBox(placeholder, width);
        txt.Font = BodyFont;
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
        dgv.RowTemplate.Height = 45;
        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersHeight = 48;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Surface,
            ForeColor = TextPrimary,
            SelectionBackColor = PrimaryDark,
            SelectionForeColor = TextPrimary,
            Font = BodyFont,
            Padding = new Padding(8, 4, 8, 4),
        };

        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Card,
            ForeColor = TextPrimary,
            SelectionBackColor = PrimaryDark,
            SelectionForeColor = TextPrimary,
            Font = BodyFont,
            Padding = new Padding(8, 4, 8, 4),
        };

        dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = ColorTranslator.FromHtml("#1E1E38"),
            ForeColor = TextSecondary,
            Font = SmallBoldFont,
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(8, 4, 8, 4),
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

    // ─── Win32 Rounded Corner Support ───
    [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
    public static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);
}
