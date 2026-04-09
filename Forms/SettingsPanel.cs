using desktop_pos.Data;
using desktop_pos.Data.Repositories;
using desktop_pos.Helpers;
using desktop_pos.Models;

namespace desktop_pos.Forms;

public class SettingsPanel : UserControl
{
    private readonly User _currentUser;
    private TextBox _storeNameBox = null!;
    private TextBox _storeAddrBox = null!;
    private TextBox _storePhoneBox = null!;
    private NumericUpDown _taxRateBox = null!;
    private TextBox _currencyBox = null!;
    private TextBox _receiptFooterBox = null!;

    public SettingsPanel(User user)
    {
        _currentUser = user;
        this.BackColor = ThemeManager.Background;
        this.DoubleBuffered = true;
        InitializeUI();
        LoadSettings();
    }

    private void InitializeUI()
    {
        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.Transparent };

        // Store Settings Card
        var storeCard = ThemeManager.CreateCard(600, 320);
        storeCard.Location = new Point(0, 0);
        storeCard.BackColor = ThemeManager.Surface;

        var storeTitle = ThemeManager.CreateLabel("Store Settings", ThemeManager.TitleFont, ThemeManager.Primary);
        storeTitle.Location = new Point(20, 15); storeCard.Controls.Add(storeTitle);

        int y = 50;
        var snLbl = ThemeManager.CreateLabel("Store Name", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        snLbl.Location = new Point(20, y); storeCard.Controls.Add(snLbl);
        _storeNameBox = ThemeManager.CreateTextBox("", 540);
        _storeNameBox.Location = new Point(20, y + 20); storeCard.Controls.Add(_storeNameBox);

        y += 55;
        var saLbl = ThemeManager.CreateLabel("Address", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        saLbl.Location = new Point(20, y); storeCard.Controls.Add(saLbl);
        _storeAddrBox = ThemeManager.CreateTextBox("", 540);
        _storeAddrBox.Location = new Point(20, y + 20); storeCard.Controls.Add(_storeAddrBox);

        y += 55;
        var spLbl = ThemeManager.CreateLabel("Phone", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        spLbl.Location = new Point(20, y); storeCard.Controls.Add(spLbl);
        _storePhoneBox = ThemeManager.CreateTextBox("", 260);
        _storePhoneBox.Location = new Point(20, y + 20); storeCard.Controls.Add(_storePhoneBox);

        var curLbl = ThemeManager.CreateLabel("Currency", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        curLbl.Location = new Point(300, y); storeCard.Controls.Add(curLbl);
        _currencyBox = ThemeManager.CreateTextBox("", 260);
        _currencyBox.Location = new Point(300, y + 20); storeCard.Controls.Add(_currencyBox);

        y += 55;
        var trLbl = ThemeManager.CreateLabel("Tax Rate (%)", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        trLbl.Location = new Point(20, y); storeCard.Controls.Add(trLbl);
        _taxRateBox = ThemeManager.CreateNumericUpDown(0, 100, 2, 120);
        _taxRateBox.Location = new Point(20, y + 20); storeCard.Controls.Add(_taxRateBox);

        var rfLbl = ThemeManager.CreateLabel("Receipt Footer", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        rfLbl.Location = new Point(200, y); storeCard.Controls.Add(rfLbl);
        _receiptFooterBox = ThemeManager.CreateTextBox("", 360);
        _receiptFooterBox.Location = new Point(200, y + 20); storeCard.Controls.Add(_receiptFooterBox);

        scroll.Controls.Add(storeCard);

        // Save button
        var saveBtn = ThemeManager.CreateButton("Save Settings", ThemeManager.Success, 160, 42);
        saveBtn.Location = new Point(0, 335);
        saveBtn.Click += (s, e) => SaveSettings();
        scroll.Controls.Add(saveBtn);

        // Password Card
        var passCard = ThemeManager.CreateCard(600, 160);
        passCard.Location = new Point(0, 400);
        passCard.BackColor = ThemeManager.Surface;

        var passTitle = ThemeManager.CreateLabel("Change Password", ThemeManager.TitleFont, ThemeManager.Primary);
        passTitle.Location = new Point(20, 15); passCard.Controls.Add(passTitle);

        var npLbl = ThemeManager.CreateLabel("New Password", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        npLbl.Location = new Point(20, 50); passCard.Controls.Add(npLbl);
        var newPassBox = ThemeManager.CreateTextBox("", 260);
        newPassBox.Location = new Point(20, 72); newPassBox.UseSystemPasswordChar = true;
        passCard.Controls.Add(newPassBox);

        var cpLbl = ThemeManager.CreateLabel("Confirm Password", ThemeManager.SmallBoldFont, ThemeManager.TextSecondary);
        cpLbl.Location = new Point(300, 50); passCard.Controls.Add(cpLbl);
        var confPassBox = ThemeManager.CreateTextBox("", 260);
        confPassBox.Location = new Point(300, 72); confPassBox.UseSystemPasswordChar = true;
        passCard.Controls.Add(confPassBox);

        var changePwBtn = ThemeManager.CreateButton("Change Password", ThemeManager.Warning, 160, 36);
        changePwBtn.Location = new Point(20, 112);
        changePwBtn.Click += (s, e) =>
        {
            if (string.IsNullOrEmpty(newPassBox.Text) || newPassBox.Text.Length < 4) { MessageBox.Show("Password must be at least 4 characters."); return; }
            if (newPassBox.Text != confPassBox.Text) { MessageBox.Show("Passwords do not match!"); return; }
            UserRepository.ChangePassword(_currentUser.Id, newPassBox.Text);
            MessageBox.Show("Password changed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            newPassBox.Clear(); confPassBox.Clear();
        };
        passCard.Controls.Add(changePwBtn);
        scroll.Controls.Add(passCard);

        this.Controls.Add(scroll);
    }

    private void LoadSettings()
    {
        _storeNameBox.Text = DatabaseHelper.GetSetting("StoreName") ?? "";
        _storeAddrBox.Text = DatabaseHelper.GetSetting("StoreAddress") ?? "";
        _storePhoneBox.Text = DatabaseHelper.GetSetting("StorePhone") ?? "";
        _currencyBox.Text = DatabaseHelper.GetSetting("Currency") ?? "LKR";
        _receiptFooterBox.Text = DatabaseHelper.GetSetting("ReceiptFooter") ?? "";
        decimal.TryParse(DatabaseHelper.GetSetting("TaxRate") ?? "0", out var tax);
        _taxRateBox.Value = tax;
    }

    private void SaveSettings()
    {
        DatabaseHelper.SetSetting("StoreName", _storeNameBox.Text.Trim());
        DatabaseHelper.SetSetting("StoreAddress", _storeAddrBox.Text.Trim());
        DatabaseHelper.SetSetting("StorePhone", _storePhoneBox.Text.Trim());
        DatabaseHelper.SetSetting("Currency", _currencyBox.Text.Trim());
        DatabaseHelper.SetSetting("TaxRate", _taxRateBox.Value.ToString());
        DatabaseHelper.SetSetting("ReceiptFooter", _receiptFooterBox.Text.Trim());
        MessageBox.Show("Settings saved successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
