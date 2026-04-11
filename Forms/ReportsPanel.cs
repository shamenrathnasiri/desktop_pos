using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;
using desktop_pos.Models;
using System.Drawing.Printing;
using System.Text;

namespace desktop_pos.Forms;

/// <summary>
/// Reports panel with date range filtering, summary stats, CSV export, and print.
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
        // TOP SECTION: Date pickers + buttons + summary cards
        // ═══════════════════════════════════════════════════
        var topPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 150,
            BackColor = ThemeManager.Surface,
            Padding = new Padding(25, 15, 25, 15),
        };
        topPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, topPanel.Width, topPanel.Height, 12, 12));
        topPanel.SizeChanged += (s, e) =>
            topPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, topPanel.Width, topPanel.Height, 12, 12));

        // Section title
        var sectionTitle = ThemeManager.CreateLabel("📊  Sales Report", ThemeManager.TitleFont, ThemeManager.Primary);
        sectionTitle.Location = new Point(25, 12);
        topPanel.Controls.Add(sectionTitle);

        // ─── Date pickers row ───
        var lblFrom = ThemeManager.CreateLabel("From Date:");
        lblFrom.Location = new Point(25, 50);
        topPanel.Controls.Add(lblFrom);

        _dtpFrom = ThemeManager.CreateDatePicker(180);
        _dtpFrom.Location = new Point(25, 70);
        _dtpFrom.Value = DateTime.Today.AddMonths(-1);
        topPanel.Controls.Add(_dtpFrom);

        var lblTo = ThemeManager.CreateLabel("To Date:");
        lblTo.Location = new Point(225, 50);
        topPanel.Controls.Add(lblTo);

        _dtpTo = ThemeManager.CreateDatePicker(180);
        _dtpTo.Location = new Point(225, 70);
        _dtpTo.Value = DateTime.Today;
        topPanel.Controls.Add(_dtpTo);

        _btnGenerate = ThemeManager.CreateButton("🔍 Generate", ThemeManager.Primary, 140);
        _btnGenerate.Location = new Point(430, 68);
        _btnGenerate.Click += BtnGenerate_Click;
        topPanel.Controls.Add(_btnGenerate);

        _btnExportCsv = ThemeManager.CreateButton("📥 Export CSV", ThemeManager.Success, 140);
        _btnExportCsv.Location = new Point(580, 68);
        _btnExportCsv.Click += BtnExportCsv_Click;
        topPanel.Controls.Add(_btnExportCsv);

        _btnPrint = ThemeManager.CreateButton("🖨️ Print Report", ThemeManager.Info, 140);
        _btnPrint.Location = new Point(730, 68);
        _btnPrint.Click += BtnPrint_Click;
        topPanel.Controls.Add(_btnPrint);

        // ─── Summary cards ───
        var summaryCard1 = new Panel
        {
            Size = new Size(180, 40),
            Location = new Point(25, 105),
            BackColor = ThemeManager.Card,
        };
        summaryCard1.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, 180, 40, 8, 8));

        var billsIcon = ThemeManager.CreateLabel("🧾 Total Bills:", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        billsIcon.Location = new Point(10, 10);
        summaryCard1.Controls.Add(billsIcon);

        _lblTotalBills = ThemeManager.CreateLabel("0", ThemeManager.BodyBoldFont, ThemeManager.Warning);
        _lblTotalBills.Location = new Point(130, 9);
        summaryCard1.Controls.Add(_lblTotalBills);

        topPanel.Controls.Add(summaryCard1);

        var summaryCard2 = new Panel
        {
            Size = new Size(220, 40),
            Location = new Point(220, 105),
            BackColor = ThemeManager.Card,
        };
        summaryCard2.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, 220, 40, 8, 8));

        var revIcon = ThemeManager.CreateLabel("💰 Total Revenue:", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        revIcon.Location = new Point(10, 10);
        summaryCard2.Controls.Add(revIcon);

        _lblTotalRevenue = ThemeManager.CreateLabel("$0.00", ThemeManager.BodyBoldFont, ThemeManager.Accent);
        _lblTotalRevenue.Location = new Point(145, 9);
        summaryCard2.Controls.Add(_lblTotalRevenue);

        topPanel.Controls.Add(summaryCard2);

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
            Padding = new Padding(25, 15, 25, 15),
        };
        bottomPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, bottomPanel.Width, bottomPanel.Height, 12, 12));
        bottomPanel.SizeChanged += (s, e) =>
            bottomPanel.Region = Region.FromHrgn(ThemeManager.CreateRoundRectRgn(0, 0, bottomPanel.Width, bottomPanel.Height, 12, 12));

        _dgvReport = new DataGridView { Dock = DockStyle.Fill };
        ThemeManager.StyleDataGridView(_dgvReport);

        _dgvReport.Columns.Add(new DataGridViewTextBoxColumn { Name = "BillNumber", HeaderText = "Bill #", Width = 120 });
        _dgvReport.Columns.Add(new DataGridViewTextBoxColumn { Name = "Customer", HeaderText = "Customer Name" });
        _dgvReport.Columns.Add(new DataGridViewTextBoxColumn { Name = "Date", HeaderText = "Date", Width = 170 });
        _dgvReport.Columns.Add(new DataGridViewTextBoxColumn { Name = "Subtotal", HeaderText = "Subtotal", Width = 110 });
        _dgvReport.Columns.Add(new DataGridViewTextBoxColumn { Name = "Total", HeaderText = "Total", Width = 110 });

        bottomPanel.Controls.Add(_dgvReport);

        this.Controls.Add(bottomPanel);

        // Fix Z-order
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
                    $"${bill.Subtotal:N2}",
                    $"${bill.Total:N2}"
                );
            }

            _lblTotalBills.Text = _reportBills.Count.ToString();
            _lblTotalRevenue.Text = $"${totalRevenue:N2}";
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

                // Append summary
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

        // Title
        g.DrawString("B GRAPHICS — SALES REPORT", titleFont, Brushes.Black, leftMargin, y);
        y += 30;
        g.DrawString($"Period: {_dtpFrom.Value:MMM dd, yyyy} — {_dtpTo.Value:MMM dd, yyyy}", bodyFont, Brushes.Gray, leftMargin, y);
        y += 20;
        g.DrawString($"Generated: {DateTime.Now:MMM dd, yyyy hh:mm tt}", bodyFont, Brushes.Gray, leftMargin, y);
        y += 25;

        // Separator
        g.DrawLine(new Pen(Color.Black, 1.5f), leftMargin, y, leftMargin + pageWidth, y);
        y += 10;

        // Column headers
        g.DrawString("Bill #", headerFont, Brushes.Black, leftMargin, y);
        g.DrawString("Customer", headerFont, Brushes.Black, leftMargin + 100, y);
        g.DrawString("Date", headerFont, Brushes.Black, leftMargin + 300, y);
        g.DrawString("Total", headerFont, Brushes.Black, leftMargin + 450, y);
        y += 22;
        g.DrawLine(Pens.Gray, leftMargin, y, leftMargin + pageWidth, y);
        y += 8;

        // Data rows
        foreach (var bill in _reportBills)
        {
            if (y > e.PageBounds.Height - 80) break; // Don't overflow page

            g.DrawString(bill.BillNumber, bodyFont, Brushes.Black, leftMargin, y);
            g.DrawString(bill.CustomerName, bodyFont, Brushes.Black, leftMargin + 100, y);
            g.DrawString(bill.BillDate.ToString("MMM dd, yyyy"), bodyFont, Brushes.Black, leftMargin + 300, y);
            g.DrawString($"${bill.Total:N2}", bodyFont, Brushes.Black, leftMargin + 450, y);
            y += 20;
        }

        // Summary
        y += 10;
        g.DrawLine(new Pen(Color.Black, 1.5f), leftMargin, y, leftMargin + pageWidth, y);
        y += 12;

        g.DrawString($"Total Bills: {_reportBills.Count}", headerFont, Brushes.Black, leftMargin, y);
        y += 22;
        var totalRevenue = _reportBills.Sum(b => b.Total);
        g.DrawString($"Total Revenue: ${totalRevenue:N2}", new Font("Segoe UI", 12, FontStyle.Bold), Brushes.Black, leftMargin, y);

        e.HasMorePages = false;
    }
}
