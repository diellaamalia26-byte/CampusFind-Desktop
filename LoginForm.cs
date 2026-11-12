namespace CampusFind;

public class LoginForm : Form
{
    const string PinSatpam = "satpam123"; // ganti sesuai kebutuhan

    static Font F11 => new("Segoe UI", 11f);
    readonly TextBox txtNama = new() { Font = F11, BorderStyle = BorderStyle.FixedSingle, PlaceholderText = "Nama lengkap", Dock = DockStyle.Fill };
    readonly TextBox txtKey = new() { Font = F11, BorderStyle = BorderStyle.FixedSingle, Dock = DockStyle.Fill };
    readonly Label lblKey = Theme.Caption("NIM / No. identitas");
    readonly Label lblNote = new() { Text = "ID dipakai untuk mengenali laporan milik Anda.", AutoSize = true, ForeColor = Theme.Muted,
        Font = new Font("Segoe UI", 8.5f), MaximumSize = new Size(Theme.S(360), 0), Margin = new Padding(0, Theme.S(4), 0, 0) };
    readonly Button btnCivitas = Theme.MakeButton("🎓  Mahasiswa", Theme.Primary);
    readonly Button btnSatpam = Theme.MakeButton("🛡  Satpam", Theme.Primary);
    readonly Button btnMasuk = Theme.MakeButton("Masuk", Theme.Primary);
    bool satpam;

    public bool IsSatpam => satpam;
    public string UserName => txtNama.Text.Trim();
    public string UserId => satpam ? "satpam:" + UserName.ToLower() : txtKey.Text.Trim();

    public LoginForm()
    {
        Text = "CampusFind - Masuk";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        BackColor = Color.White; Font = Theme.Base;
        AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink;   // ukuran jendela mengikuti isi
        Shown += (s, e) => Theme.FitToScreen(this, true);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, RowCount = 1 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Theme.S(290)));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        // ---- kiri: branding ----
        var left = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
            BackColor = Theme.Primary, Margin = Padding.Empty, Padding = new Padding(Theme.S(28), Theme.S(50), Theme.S(20), Theme.S(20)) };
        Color soft = Color.FromArgb(200, 215, 245);
        left.Controls.Add(new Label { Text = "🔍", Font = new Font("Segoe UI Emoji", 34f), ForeColor = Color.White, AutoSize = true });
        left.Controls.Add(new Label { Text = "CampusFind", Font = new Font("Segoe UI Semibold", 22f), ForeColor = Color.White, AutoSize = true, Margin = new Padding(3, Theme.S(8), 3, 0) });
        left.Controls.Add(new Label { Text = "Lost & Found Kampus", Font = new Font("Segoe UI", 11f), ForeColor = soft, AutoSize = true, Margin = new Padding(3, Theme.S(2), 3, Theme.S(16)) });
        left.Controls.Add(new Label { Text = "Laporkan barang hilang dan cek barang temuan yang dititipkan di pos satpam.",
            ForeColor = soft, AutoSize = true, MaximumSize = new Size(Theme.S(235), 0) });
        left.Controls.Add(new Label { Text = "© 2026 CampusFind", Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(160, 185, 230),
            AutoSize = true, Margin = new Padding(3, Theme.S(40), 3, 0) });

        // ---- kanan: form ----
        var right = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1,
            Margin = Padding.Empty, Padding = new Padding(Theme.S(40), Theme.S(32), Theme.S(40), Theme.S(32)), MinimumSize = new Size(Theme.S(450), 0) };
        right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        void R(Control c) { right.RowStyles.Add(new RowStyle(SizeType.AutoSize)); right.Controls.Add(c); }

        R(new Label { Text = "Selamat datang", Font = new Font("Segoe UI Semibold", 18f), ForeColor = Theme.Text, AutoSize = true, Margin = new Padding(0, 0, 0, Theme.S(2)) });
        R(new Label { Text = "Masuk untuk melanjutkan", ForeColor = Theme.Muted, AutoSize = true });

        var cap1 = Theme.Caption("Masuk sebagai"); cap1.Margin = new Padding(0, Theme.S(22), 0, Theme.S(4)); R(cap1);
        var roles = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, Margin = Padding.Empty };
        roles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        roles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        foreach (var b in new[] { btnCivitas, btnSatpam }) { b.Dock = DockStyle.Fill; b.FlatAppearance.BorderColor = Theme.Border; }
        btnCivitas.Margin = new Padding(0, 0, Theme.S(4), 0);
        btnSatpam.Margin = new Padding(Theme.S(4), 0, 0, 0);
        roles.Controls.Add(btnCivitas, 0, 0);
        roles.Controls.Add(btnSatpam, 1, 0);
        R(roles);
        btnCivitas.Click += (s, e) => { SetRole(false); txtNama.Focus(); };
        btnSatpam.Click += (s, e) => { SetRole(true); txtKey.Focus(); };

        var cap2 = Theme.Caption("Nama lengkap"); cap2.Margin = new Padding(0, Theme.S(18), 0, Theme.S(4)); R(cap2);
        txtNama.Margin = Padding.Empty; R(txtNama);
        lblKey.Margin = new Padding(0, Theme.S(14), 0, Theme.S(4)); R(lblKey);
        txtKey.Margin = Padding.Empty; R(txtKey);
        R(lblNote);

        btnMasuk.Dock = DockStyle.Fill; btnMasuk.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        btnMasuk.MinimumSize = new Size(0, Theme.S(46)); btnMasuk.Margin = new Padding(0, Theme.S(22), 0, 0);
        btnMasuk.Click += (s, e) =>
        {
            if (UserName == "") { Info("Nama lengkap wajib diisi."); return; }
            if (satpam && txtKey.Text != PinSatpam) { Info("PIN satpam salah."); return; }
            if (!satpam && txtKey.Text.Trim() == "") { Info("NIM / No. identitas wajib diisi."); return; }
            DialogResult = DialogResult.OK;
        };
        R(btnMasuk);

        root.Controls.Add(left, 0, 0);
        root.Controls.Add(right, 1, 0);
        AcceptButton = btnMasuk;
        Controls.Add(root);
        SetRole(false);
    }

    static void Info(string msg) => MessageBox.Show(msg, "CampusFind", MessageBoxButtons.OK, MessageBoxIcon.Information);

    void SetRole(bool isSatpam)
    {
        satpam = isSatpam;
        Style(btnCivitas, !satpam);
        Style(btnSatpam, satpam);
        lblKey.Text = satpam ? "PIN Satpam" : "NIM / No. identitas";
        txtKey.UseSystemPasswordChar = satpam;
        txtKey.PlaceholderText = satpam ? "PIN dari pos satpam" : "Contoh: 2021001234";
        txtKey.Text = "";
        lblNote.Visible = !satpam;
    }

    static void Style(Button b, bool active)
    {
        b.BackColor = active ? Theme.Primary : Color.White;
        b.ForeColor = active ? Color.White : Theme.Text;
        b.FlatAppearance.BorderSize = active ? 0 : 1;
        b.FlatAppearance.MouseOverBackColor = active ? Theme.PrimaryDark : Theme.PrimaryLight;
    }
}
