using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;
using desktop_pos.Models;
using System.Drawing.Printing;
using System.Text;

namespace desktop_pos.Forms;

/// <summary>
/// Reports panel with date range filtering, summary stats, CSV export, and print.
/// Fully responsive with FlowLayoutPanel and high-contrast for readability.
/// </summary>
public class ReportsPanel : UserControl
{
    // ─── Controls ───
    private DateTimePicker _dtpFrom = null!;
    private DateTimePicker _dtpTo = null!;
    private DataGridView _dgvReport = null!;
    private Label _lblTotalBills = null!;
    private Label _lblTotalRevenue = null!;
    private Button _btnGenerate = null!;
    private Button _btnExportCsv = null!;
    private Button _btnPrint = null!;

    // ─── State ───
    private List<Bill> _reportBills = new();

    public ReportsPanel()
    {
        this.BackColor = ThemeManager.Background;
        this.DoubleBuffered = true;
        InitializeUI();
    }

    private void InitializeUI()
    {
        // ═══════════════════════════════════════════════════
        // TOP SECTION: Date pickers + buttons + summary
        // ═══════════════════════════════════════════════════
        var topPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 175,
            BackColor = ThemeManager.Surface,
            Padding = new Padding(25, 18, 25, 15),
        };
        topPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, topPanel.Width, topPanel.Height, 12, 12));
        topPanel.SizeChanged += (s, e) =>
            topPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, topPanel.Width, topPanel.Height, 12, 12));

        // Section title
        var sectionTitle = ThemeManager.CreateLabel("📊  Sales Report", ThemeManager.TitleFont, ThemeManager.Primary);
        sectionTitle.Dock = DockStyle.Top;
        sectionTitle.Height = 35;
        topPanel.Controls.Add(sectionTitle);

        // ─── Controls row — FlowLayoutPanel for responsive wrapping ───
        var controlsFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 75,
            BackColor = Color.Transparent,
            WrapContents = true,
            Padding = new Padding(0, 5, 0, 0),
        };

        // From date
        var fromPanel = new Panel { Size = new Size(220, 60), Margin = new Padding(0, 0, 12, 0) };
        var lblFrom = ThemeManager.CreateLabel("From Date:", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        lblFrom.Location = new Point(0, 0);
        fromPanel.Controls.Add(lblFrom);
        _dtpFrom = ThemeManager.CreateDatePicker(210);
        _dtpFrom.Location = new Point(0, 24);
        _dtpFrom.Value = DateTime.Today.AddMonths(-1);
        fromPanel.Controls.Add(_dtpFrom);
        controlsFlow.Controls.Add(fromPanel);

        // To date
        var toPanel = new Panel { Size = new Size(220, 60), Margin = new Padding(0, 0, 12, 0) };
        var lblTo = ThemeManager.CreateLabel("To Date:", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        lblTo.Location = new Point(0, 0);
        toPanel.Controls.Add(lblTo);
        _dtpTo = ThemeManager.CreateDatePicker(210);
        _dtpTo.Location = new Point(0, 24);
        _dtpTo.Value = DateTime.Today;
        toPanel.Controls.Add(_dtpTo);
        controlsFlow.Controls.Add(toPanel);

        // Buttons
        _btnGenerate = ThemeManager.CreateButton("🔍  Generate", ThemeManager.Primary, 140);
        _btnGenerate.Margin = new Padding(0, 22, 10, 0);
        _btnGenerate.Click += BtnGenerate_Click;
        controlsFlow.Controls.Add(_btnGenerate);

        _btnExportCsv = ThemeManager.CreateButton("📥  Export CSV", ThemeManager.Success, 140);
        _btnExportCsv.Margin = new Padding(0, 22, 10, 0);
        _btnExportCsv.Click += BtnExportCsv_Click;
        controlsFlow.Controls.Add(_btnExportCsv);

        _btnPrint = ThemeManager.CreateButton("🖨️  Print Report", ThemeManager.Info, 145);
        _btnPrint.Margin = new Padding(0, 22, 10, 0);
        _btnPrint.Click += BtnPrint_Click;
        controlsFlow.Controls.Add(_btnPrint);

        topPanel.Controls.Add(controlsFlow);

        // ─── Summary cards row ───
        var summaryFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 50,
            BackColor = Color.Transparent,
            WrapContents = true,
            Padding = new Padding(0, 5, 0, 0),
        };

        var summaryCard1 = new Panel
        {
            Size = new Size(210, 42),
            BackColor = ThemeManager.Card,
            Margin = new Padding(0, 0, 15, 0),
        };
        summaryCard1.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, 210, 42, 8, 8));
        summaryCard1.SizeChanged += (s, e) =>
            summaryCard1.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, summaryCard1.Width, summaryCard1.Height, 8, 8));

        var billsIcon = ThemeManager.CreateLabel("🧾  Total Bills:", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        billsIcon.Location = new Point(12, 10);
        summaryCard1.Controls.Add(billsIcon);

        _lblTotalBills = ThemeManager.CreateLabel("0", ThemeManager.BodyBoldFont, ThemeManager.Warning);
        _lblTotalBills.Location = new Point(145, 10);
        summaryCard1.Controls.Add(_lblTotalBills);

        summaryFlow.Controls.Add(summaryCard1);

        var summaryCard2 = new Panel
        {
            Size = new Size(250, 42),
            BackColor = ThemeManager.Card,
            Margin = new Padding(0, 0, 15, 0),
        };
        summaryCard2.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, 250, 42, 8, 8));
        summaryCard2.SizeChanged += (s, e) =>
            summaryCard2.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, summaryCard2.Width, summaryCard2.Height, 8, 8));

        var revIcon = ThemeManager.CreateLabel("💰  Total Revenue:", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        revIcon.Location = new Point(12, 10);
        summaryCard2.Controls.Add(revIcon);

        _lblTotalRevenue = ThemeManager.CreateLabel(CurrencyFormatter.Format(0), ThemeManager.BodyBoldFont, ThemeManager.Accent);
        _lblTotalRevenue.Location = new Point(165, 10);
        summaryCard2.Controls.Add(_lblTotalRevenue);

        summaryFlow.Controls.Add(summaryCard2);

        topPanel.Controls.Add(summaryFlow);

        topPanel.Controls.SetChildIndex(sectionTitle, 2);
        topPanel.Controls.SetChildIndex(controlsFlow, 1);
        topPanel.Controls.SetChildIndex(summaryFlow, 0);

        this.Controls.Add(topPanel);

        // ═══════════════════════════════════════════════════
        // SPACER
        // ═══════════════════════════════════════════════════
        var spacer = new Panel { Dock = DockStyle.Top, Height = 15, BackColor = Color.Transparent };
        this.Controls.Add(spacer);

        // ═══════════════════════════════════════════════════
        // BOTTOM SECTION: DataGrid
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

        var gridTitle = ThemeManager.CreateLabel("📋  Report Results", ThemeManager.TitleFont, ThemeManager.Primary);
        gridTitle.Dock = DockStyle.Top;
        gridTitle.Height = 40;
        gridTitle.TextAlign = ContentAlignment.MiddleLeft;
        bottomPanel.Controls.Add(gridTitle);

        _dgvReport = new DataGridView { Dock = DockStyle.Fill };
        ThemeManager.StyleDataGridView(_dgvReport);

        _dgvReport.Columns.Add(new DataGridViewTextBoxColumn { Name = "BillNumber", HeaderText = "Bill #", Width = 130 });
        _dgvReport.Columns.Add(new DataGridViewTextBoxColumn { Name = "Customer", HeaderText = "Customer Name" });
        _dgvReport.Columns.Add(new DataGridViewTextBoxColumn { Name = "Date", HeaderText = "Date", Width = 180 });
        _dgvReport.Columns.Add(new DataGridViewTextBoxColumn { Name = "Subtotal", HeaderText = "Subtotal", Width = 120 });
        _dgvReport.Columns.Add(new DataGridViewTextBoxColumn { Name = "Total", HeaderText = "Total", Width = 120 });

        bottomPanel.Controls.Add(_dgvReport);

        bottomPanel.Controls.SetChildIndex(gridTitle, 1);
        bottomPanel.Controls.SetChildIndex(_dgvReport, 0);

        this.Controls.Add(bottomPanel);

        this.Controls.SetChildIndex(topPanel, 2);
        this.Controls.SetChildIndex(spacer, 1);
        this.Controls.SetChildIndex(bottomPanel, 0);
    }

    private void BtnGenerate_Click(object? sender, EventArgs e)
    {
        GenerateReport();
    }

    /// <summary>
    /// Generates the report for the selected date range.
    /// </summary>
    public void GenerateReport()
    {
        try
        {
            _reportBills = BillRepository.GetBillsByDateRange(_dtpFrom.Value, _dtpTo.Value);
            var totalRevenue = BillRepository.GetRevenueByDateRange(_dtpFrom.Value, _dtpTo.Value);

            _dgvReport.Rows.Clear();
            foreach (var bill in _reportBills)
            {
                _dgvReport.Rows.Add(
                    bill.BillNumber,
                    bill.CustomerName,
                    bill.BillDate.ToString("MMM dd, yyyy  hh:mm tt"),
                    CurrencyFormatter.Format(bill.Subtotal),
                    CurrencyFormatter.Format(bill.Total)
                );
            }

            _lblTotalBills.Text = _reportBills.Count.ToString();
            _lblTotalRevenue.Text = CurrencyFormatter.Format(totalRevenue);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error generating report: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Refresh data when navigating to this tab.
    /// </summary>
    public void RefreshData()
    {
        GenerateReport();
    }

    private void BtnExportCsv_Click(object? sender, EventArgs e)
    {
        if (_reportBills.Count == 0)
        {
            MessageBox.Show("No data to export. Please generate a report first.", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var saveDialog = new SaveFileDialog
        {
            Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
            FileName = $"SalesReport_{_dtpFrom.Value:yyyyMMdd}_{_dtpTo.Value:yyyyMMdd}.csv",
            Title = "Export Report to CSV",
        };

        if (saveDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("Bill Number,Customer Name,Date,Subtotal,Total");

                foreach (var bill in _reportBills)
                {
                    sb.AppendLine($"\"{bill.BillNumber}\",\"{bill.CustomerName}\",\"{bill.BillDate:yyyy-MM-dd HH:mm}\",{bill.Subtotal:F2},{bill.Total:F2}");
                }

                sb.AppendLine();
                sb.AppendLine($"Total Bills:,{_reportBills.Count}");
                sb.AppendLine($"Total Revenue:,{_reportBills.Sum(b => b.Total):F2}");

                File.WriteAllText(saveDialog.FileName, sb.ToString());
                MessageBox.Show($"Report exported successfully to:\n{saveDialog.FileName} ✅", "Export Complete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting CSV: {ex.Message}", "Export Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BtnPrint_Click(object? sender, EventArgs e)
    {
        if (_reportBills.Count == 0)
        {
            MessageBox.Show("No data to print. Please generate a report first.", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            var printDoc = new PrintDocument();
            printDoc.DocumentName = $"SalesReport_{_dtpFrom.Value:yyyyMMdd}_{_dtpTo.Value:yyyyMMdd}";
            printDoc.PrintPage += PrintReport_PrintPage;

            var preview = new PrintPreviewDialog
            {
                Document = printDoc,
                Width = 800,
                Height = 900,
                Text = "Print Preview - Sales Report",
            };
            preview.ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error preparing print: {ex.Message}", "Print Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PrintReport_PrintPage(object? sender, PrintPageEventArgs e)
    {
        if (e.Graphics == null) return;

        var g = e.Graphics;
        float y = 40;
        float leftMargin = 50;
        float pageWidth = e.PageBounds.Width - 100;

        var titleFont = new Font("Segoe UI", 16, FontStyle.Bold);
        var headerFont = new Font("Segoe UI", 10, FontStyle.Bold);
        var bodyFont = new Font("Segoe UI", 9);

        g.DrawString("ABC GRAPHICS — SALES REPORT", titleFont, Brushes.Black, leftMargin, y);
        y += 30;
        g.DrawString($"Period: {_dtpFrom.Value:MMM dd, yyyy} — {_dtpTo.Value:MMM dd, yyyy}", bodyFont, Brushes.Gray, leftMargin, y);
        y += 20;
        g.DrawString($"Generated: {DateTime.Now:MMM dd, yyyy hh:mm tt}", bodyFont, Brushes.Gray, leftMargin, y);
        y += 25;

        g.DrawLine(new Pen(Color.Black, 1.5f), leftMargin, y, leftMargin + pageWidth, y);
        y += 10;

        g.DrawString("Bill #", headerFont, Brushes.Black, leftMargin, y);
        g.DrawString("Customer", headerFont, Brushes.Black, leftMargin + 100, y);
        g.DrawString("Date", headerFont, Brushes.Black, leftMargin + 300, y);
        g.DrawString("Total", headerFont, Brushes.Black, leftMargin + 450, y);
        y += 22;
        g.DrawLine(Pens.Gray, leftMargin, y, leftMargin + pageWidth, y);
        y += 8;

        foreach (var bill in _reportBills)
        {
            if (y > e.PageBounds.Height - 80) break;

            g.DrawString(bill.BillNumber, bodyFont, Brushes.Black, leftMargin, y);
            g.DrawString(bill.CustomerName, bodyFont, Brushes.Black, leftMargin + 100, y);
            g.DrawString(bill.BillDate.ToString("MMM dd, yyyy"), bodyFont, Brushes.Black, leftMargin + 300, y);
            g.DrawString(CurrencyFormatter.Format(bill.Total), bodyFont, Brushes.Black, leftMargin + 450, y);
            y += 20;
        }

        y += 10;
        g.DrawLine(new Pen(Color.Black, 1.5f), leftMargin, y, leftMargin + pageWidth, y);
        y += 12;

        g.DrawString($"Total Bills: {_reportBills.Count}", headerFont, Brushes.Black, leftMargin, y);
        y += 22;
        var totalRevenue = _reportBills.Sum(b => b.Total);
        g.DrawString($"Total Revenue: {CurrencyFormatter.Format(totalRevenue)}", new Font("Segoe UI", 12, FontStyle.Bold), Brushes.Black, leftMargin, y);

        e.HasMorePages = false;
    }
}
