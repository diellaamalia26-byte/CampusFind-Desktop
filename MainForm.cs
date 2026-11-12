using Microsoft.VisualBasic;

namespace CampusFind;

public class MainForm : Form
{
    readonly bool isSatpam;
    readonly string user, userId;
    readonly List<Item> items = ItemRepository.Load();
    public bool LoggedOut { get; private set; }

    readonly TextBox txtCari = new() { PlaceholderText = "Cari nama barang, kategori, atau lokasi...", Font = Theme.Base, BorderStyle = BorderStyle.FixedSingle };
    readonly ComboBox cmbJenis = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.Base, FlatStyle = FlatStyle.Flat };
    readonly ComboBox cmbStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.Base, FlatStyle = FlatStyle.Flat };
    readonly DataGridView grid = new() { Dock = DockStyle.Fill };
    readonly Label lblEmpty = new()
    {
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleCenter,
        BackColor = Color.White,
        ForeColor = Theme.Muted,
        Font = new Font("Segoe UI", 12f)
    };

    readonly StatCard cTotal = new() { Title = "Total", Accent = Theme.Primary };
    readonly StatCard cLost = new() { Title = "Hilang", Accent = Theme.Lost };
    readonly StatCard cFound = new() { Title = "Ditemukan", Accent = Theme.Found };
    readonly StatCard cDone = new() { Title = "Selesai", Accent = Theme.Muted };
    readonly StatCard cPending = new() { Title = "Menunggu", Accent = Theme.Amber };

    static bool Done(Item i) => i.Status == "Sudah Diklaim";
    static string StatusText(Item i) =>
        i.Persetujuan == "Menunggu" ? "⏳ Menunggu" :
        i.Persetujuan == "Ditolak" ? "✖ Ditolak" :
        i.Jenis == "Hilang" ? (Done(i) ? "Sudah Kembali" : "Belum Kembali") : (Done(i) ? "Sudah Diklaim" : "Belum Diklaim");

    IEnumerable<Item> VisibleItems() => items.Where(i => i.TerlihatOleh(isSatpam, userId));

    public MainForm(bool isSatpam, string user, string userId)
    {
        this.isSatpam = isSatpam; this.user = user; this.userId = userId;
        Text = "CampusFind - Barang Hilang & Ditemukan";
        Size = new Size(Theme.S(1120), Theme.S(700));
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Bg; Font = Theme.Base;
        Shown += (s, e) => { Theme.FitToScreen(this, true); RefreshGrid(); };   // tabel diisi setelah jendela siap

        // ---- header ----
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 4,
            BackColor = Theme.Primary,
            Padding = new Padding(Theme.S(20), Theme.S(12), Theme.S(20), Theme.S(12))
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var lblLogo = new Label
        {
            Text = "🔍 CampusFind",
            Font = new Font("Segoe UI Semibold", 18f),
            ForeColor = Color.White,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = Padding.Empty
        };
        var lblUser = new Label
        {
            Text = isSatpam ? $"🛡 Satpam  •  {user}" : $"🎓 {user}  •  ID {userId}",
            Font = Theme.Bold,
            ForeColor = Color.FromArgb(220, 230, 250),
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 0, Theme.S(16), 0)
        };
        var btnLogout = Theme.MakeButton("Keluar", Theme.PrimaryDark);
        btnLogout.Anchor = AnchorStyles.Left; btnLogout.Margin = Padding.Empty;
        btnLogout.Click += (s, e) => { LoggedOut = true; Close(); };
        header.Controls.Add(lblLogo, 0, 0);
        header.Controls.Add(lblUser, 2, 0);
        header.Controls.Add(btnLogout, 3, 0);

        // ---- kartu ringkasan ----
        var stats = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 5,
            Padding = new Padding(Theme.S(10), Theme.S(10), Theme.S(10), 0)
        };
        for (int i = 0; i < 5; i++) stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
        int col = 0;
        foreach (var c in new[] { cTotal, cLost, cFound, cDone, cPending }) stats.Controls.Add(c, col++, 0);

        // ---- baris 1: pencarian & filter ----
        cmbJenis.Items.AddRange(new object[] { "Semua Jenis", "Hilang", "Ditemukan" });
        cmbStatus.Items.AddRange(new object[] { "Semua Status", "Menunggu Persetujuan", "Belum Selesai", "Sudah Selesai" });
        cmbJenis.SelectedIndex = cmbStatus.SelectedIndex = 0;
        cmbJenis.Width = Theme.S(150); cmbStatus.Width = Theme.S(220);
        txtCari.Dock = DockStyle.Fill; txtCari.Margin = new Padding(0, 0, Theme.S(8), 0);
        cmbJenis.Anchor = AnchorStyles.Left; cmbJenis.Margin = new Padding(0, 0, Theme.S(8), 0);
        cmbStatus.Anchor = AnchorStyles.Left; cmbStatus.Margin = Padding.Empty;
        var filters = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 3, Margin = Padding.Empty };
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        filters.Controls.Add(txtCari, 0, 0); filters.Controls.Add(cmbJenis, 1, 0); filters.Controls.Add(cmbStatus, 2, 0);

        // ---- baris 2: tombol aksi ----
        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Margin = new Padding(0, Theme.S(10), 0, 0)
        };
        var btnTambah = Theme.MakeButton("＋  Tambah Laporan", Theme.Primary);
        btnTambah.Click += (s, e) => Tambah();
        actions.Controls.Add(btnTambah);
        if (isSatpam)
        {
            var btnSetuju = Theme.MakeButton("✅  Setujui", Color.FromArgb(5, 150, 105));
            var btnTolak = Theme.MakeButton("⛔  Tolak", Theme.Amber);
            var btnKlaim = Theme.MakeButton("🤝  Serah Terima", Theme.Found);
            var btnUbah = Theme.MakeButton("Ubah", Color.White, Theme.Text, true);
            var btnHapus = Theme.MakeButton("Hapus", Theme.Danger);
            var btnBersih = Theme.MakeButton("🧹  Bersihkan Selesai", Color.White, Theme.Text, true);
            btnBersih.Click += (s, e) => BersihkanSelesai();
            btnSetuju.Click += (s, e) => Setujui();
            btnTolak.Click += (s, e) => Tolak();
            btnKlaim.Click += (s, e) => Klaim();
            btnUbah.Click += (s, e) => Ubah();
            btnHapus.Click += (s, e) => Hapus();
            actions.Controls.AddRange(new Control[] { btnSetuju, btnTolak, btnKlaim, btnUbah, btnHapus, btnBersih });
        }
        else
        {
            var btnAjukan = Theme.MakeButton("🙋  Ini Barang Saya", Theme.Found);
            btnAjukan.Click += (s, e) => AjukanKlaim();
            var btnHapusSaya = Theme.MakeButton("🗑  Hapus Laporan Saya", Color.White, Theme.Text, true);
            btnHapusSaya.Click += (s, e) => Hapus();
            actions.Controls.AddRange(new Control[] { btnAjukan, btnHapusSaya });
        }

        var bar = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Theme.Bg,
            Padding = new Padding(Theme.S(16), Theme.S(12), Theme.S(16), Theme.S(2))
        };
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bar.Controls.Add(filters, 0, 0);
        bar.Controls.Add(actions, 0, 1);

        txtCari.TextChanged += (s, e) => RefreshGrid();
        cmbJenis.SelectedIndexChanged += (s, e) => RefreshGrid();
        cmbStatus.SelectedIndexChanged += (s, e) => RefreshGrid();

        // ---- tabel ----
        StyleGrid();
        grid.CellFormatting += Grid_CellFormatting;
        grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Detail(); };
        var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.S(16), Theme.S(4), Theme.S(16), Theme.S(8)), BackColor = Theme.Bg };
        gridHost.Controls.Add(grid);
        gridHost.Controls.Add(lblEmpty);

        var footer = new Label
        {
            Dock = DockStyle.Bottom,
            AutoSize = true,
            ForeColor = Theme.Muted,
            Padding = new Padding(Theme.S(18), Theme.S(4), 0, Theme.S(8)),
            Text = isSatpam ? "Laporan baru harus disetujui dulu  •  Klik dua kali untuk detail"
                            : "Klik dua kali untuk detail  •  🔒 Detail rahasia hanya untuk pelapor & satpam"
        };

        // urutan penting untuk docking: Fill dulu, header terakhir (paling atas)
        Controls.Add(gridHost);
        Controls.Add(footer);
        Controls.Add(bar);
        Controls.Add(stats);
        Controls.Add(header);
    }

    void StyleGrid()
    {
        grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false; grid.MultiSelect = false; grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;          // tinggi baris mengikuti isi
        grid.BackgroundColor = Color.White; grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Color.FromArgb(235, 238, 244); grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.PrimaryLight;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Primary;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.PrimaryLight;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Primary;
        grid.ColumnHeadersDefaultCellStyle.Font = Theme.Bold;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(Theme.S(8), Theme.S(10), Theme.S(4), Theme.S(10));
        grid.DefaultCellStyle.Padding = new Padding(Theme.S(8), Theme.S(8), Theme.S(6), Theme.S(8));
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;               // teks panjang turun baris, tidak terpotong
        grid.DefaultCellStyle.ForeColor = Theme.Text;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 227, 252);
        grid.DefaultCellStyle.SelectionForeColor = Theme.Text;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253);
    }

    void RefreshGrid()
    {
        var vis = VisibleItems().ToList();
        var q = vis.AsEnumerable();
        var cari = txtCari.Text.Trim().ToLower();
        // detail rahasia sengaja TIDAK ikut dicari
        if (cari != "") q = q.Where(i => i.Nama.ToLower().Contains(cari) || i.Lokasi.ToLower().Contains(cari) || i.Kategori.ToLower().Contains(cari));
        if (cmbJenis.SelectedIndex > 0) q = q.Where(i => i.Jenis == (string)cmbJenis.SelectedItem);
        if (cmbStatus.SelectedIndex == 1) q = q.Where(i => i.Persetujuan == "Menunggu");
        if (cmbStatus.SelectedIndex == 2) q = q.Where(i => i.Persetujuan == "Disetujui" && !Done(i));
        if (cmbStatus.SelectedIndex == 3) q = q.Where(i => Done(i));

        var list = q.OrderByDescending(i => i.Tanggal).ThenByDescending(i => i.Id).Select(i => new
        {
            i.Id,
            i.Jenis,
            Barang = (i.FotoTerlihat(isSatpam, userId) ? "📷 " : "") + i.Nama,
            i.Kategori,
            i.Lokasi,
            Tanggal = i.Tanggal.ToString("dd/MM/yyyy"),
            i.Pelapor,
            Status = StatusText(i),
            i.Persetujuan,
            Selesai = Done(i)
        }).ToList();

        grid.DataSource = list;
        foreach (var n in new[] { "Id", "Persetujuan", "Selesai" }) if (grid.Columns[n] != null) grid.Columns[n].Visible = false;

        // kolom pendek: lebar mengikuti isi (tidak terpotong). Kolom teks: mengisi sisa ruang.
        void Auto(string n, string head, bool bold = false)
        {
            var c = grid.Columns[n]; if (c == null) return;
            c.HeaderText = head; c.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            if (bold) c.DefaultCellStyle.Font = Theme.Bold;
        }
        void Fill(string n, string head, float weight)
        {
            var c = grid.Columns[n]; if (c == null) return;
            c.HeaderText = head; c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; c.FillWeight = weight;
        }
        Auto("Jenis", "Jenis", true); Fill("Barang", "Nama Barang", 150); Auto("Kategori", "Kategori");
        Fill("Lokasi", "Lokasi", 110); Auto("Tanggal", "Tanggal"); Fill("Pelapor", "Pelapor", 90); Auto("Status", "Status", true);

        bool kosong = list.Count == 0;
        grid.Visible = !kosong;
        lblEmpty.Visible = kosong;
        lblEmpty.Text = vis.Count == 0
            ? "📭  Belum ada laporan\n\nKlik “Tambah Laporan” untuk melaporkan barang hilang atau barang yang Anda temukan."
            : "🔎  Tidak ada laporan yang cocok dengan pencarian atau filter.";

        cTotal.Value = vis.Count.ToString();
        cLost.Value = vis.Count(i => i.Jenis == "Hilang" && i.Persetujuan == "Disetujui" && !Done(i)).ToString();
        cFound.Value = vis.Count(i => i.Jenis == "Ditemukan" && i.Persetujuan == "Disetujui" && !Done(i)).ToString();
        cDone.Value = vis.Count(i => Done(i)).ToString();
        cPending.Value = vis.Count(i => i.Persetujuan == "Menunggu").ToString();
    }

    void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = grid.Rows[e.RowIndex];
        var done = Convert.ToBoolean(row.Cells["Selesai"].Value);
        var pers = row.Cells["Persetujuan"].Value?.ToString();
        var col = grid.Columns[e.ColumnIndex].Name;
        e.CellStyle.ForeColor = done || pers == "Ditolak" ? Theme.Muted : Theme.Text;
        if (col == "Jenis") e.CellStyle.ForeColor = done ? Theme.Muted : (e.Value?.ToString() == "Hilang" ? Theme.Lost : Theme.Found);
        else if (col == "Status") e.CellStyle.ForeColor = done ? Theme.Muted : pers == "Ditolak" ? Theme.Danger : Theme.Amber;
    }

    static void Msg(string text, MessageBoxIcon icon = MessageBoxIcon.Information) =>
        MessageBox.Show(text, "CampusFind", MessageBoxButtons.OK, icon);

    Item Selected()
    {
        if (grid.CurrentRow == null || !grid.Visible) { Msg("Pilih satu laporan dulu."); return null; }
        int id = (int)grid.CurrentRow.Cells["Id"].Value;
        return items.First(i => i.Id == id);
    }

    void Tambah()
    {
        var it = new Item { Pelapor = user, DibuatOleh = userId, Jenis = isSatpam ? "Ditemukan" : "Hilang" };
        using var f = new ItemForm(it, isSatpam);
        if (f.ShowDialog(this) != DialogResult.OK) return;
        it.Id = ItemRepository.NextId(items);
        it.Persetujuan = isSatpam ? "Disetujui" : "Menunggu";     // laporan mahasiswa harus disetujui satpam
        if (isSatpam) it.DisetujuiOleh = user;
        items.Add(it); ItemRepository.Save(items); RefreshGrid();
        if (!isSatpam) Msg("Laporan terkirim dan menunggu persetujuan satpam.\nSetelah disetujui, laporan akan tampil di daftar.");
    }

    void Ubah()
    {
        var it = Selected(); if (it == null) return;
        using var f = new ItemForm(it, true);
        if (f.ShowDialog(this) == DialogResult.OK) { ItemRepository.Save(items); RefreshGrid(); }
    }

    void Setujui()
    {
        var it = Selected(); if (it == null) return;
        if (it.Persetujuan == "Disetujui") { Msg("Laporan ini sudah disetujui."); return; }
        it.Persetujuan = "Disetujui"; it.AlasanDitolak = ""; it.DisetujuiOleh = user;
        ItemRepository.Save(items); RefreshGrid();
    }

    void Tolak()
    {
        var it = Selected(); if (it == null) return;
        if (Done(it)) { Msg("Laporan yang sudah selesai tidak bisa ditolak."); return; }
        var alasan = Interaction.InputBox("Alasan penolakan (mis. data tidak jelas, duplikat, atau diduga laporan palsu):", "Tolak Laporan", "");
        if (string.IsNullOrWhiteSpace(alasan)) return;
        it.Persetujuan = "Ditolak"; it.AlasanDitolak = alasan.Trim(); it.DisetujuiOleh = user;
        ItemRepository.Save(items); RefreshGrid();
    }

    void Klaim()
    {
        var it = Selected(); if (it == null) return;
        if (it.Persetujuan != "Disetujui") { Msg("Setujui laporan ini terlebih dahulu."); return; }
        if (Done(it)) { Msg("Laporan ini sudah selesai."); return; }

        if (it.Jenis == "Hilang")
        {
            if (MessageBox.Show($"Tandai laporan \"{it.Nama}\" sebagai SUDAH KEMBALI ke pemilik?", "Konfirmasi",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            it.Status = "Sudah Diklaim"; it.KlaimNama = it.Pelapor; it.DiklaimOleh = it.Pelapor;
            it.KlaimPetugas = user; it.KlaimTanggal = DateTime.Now;
        }
        else
        {
            using var f = new ClaimForm(it, user);   // verifikasi identitas + jawaban pertanyaan
            var r = f.ShowDialog(this);
            if (r != DialogResult.OK && r != DialogResult.No) return;   // No = pengajuan ditolak satpam
        }
        ItemRepository.Save(items); RefreshGrid();
    }

    void AjukanKlaim()
    {
        var it = Selected(); if (it == null) return;
        if (it.Jenis != "Ditemukan" || it.Persetujuan != "Disetujui" || Done(it))
        { Msg("Pengajuan klaim hanya untuk barang temuan yang masih tersedia di pos satpam."); return; }
        if (string.Equals(it.DibuatOleh, userId, StringComparison.OrdinalIgnoreCase))
        { Msg("Anda tidak dapat mengajukan klaim atas laporan Anda sendiri."); return; }
        if (it.PengajuanKlaim.Any(p => p.Status == "Menunggu" && string.Equals(p.PengajuId, userId, StringComparison.OrdinalIgnoreCase)))
        { Msg("Anda sudah mengajukan klaim untuk barang ini. Tunggu verifikasi satpam."); return; }

        // batasi percobaan klaim: 3 pengajuan ditolak dalam 24 jam -> harus datang langsung ke pos
        int gagal = items.SelectMany(x => x.PengajuanKlaim).Count(p => p.Status == "Ditolak"
            && string.Equals(p.PengajuId, userId, StringComparison.OrdinalIgnoreCase) && p.Waktu > DateTime.Now.AddHours(-24));
        if (gagal >= 3) { Msg("Terlalu banyak pengajuan Anda yang ditolak dalam 24 jam terakhir.\nSilakan datang langsung ke pos satpam."); return; }

        using var f = new ClaimRequestForm(it, user, userId);
        if (f.ShowDialog(this) != DialogResult.OK) return;
        ItemRepository.Save(items); RefreshGrid();
        Msg("Pengajuan terkirim.\nDatang ke pos satpam dengan membawa KTM/KTP untuk verifikasi dan serah terima.");
    }

    void Hapus()
    {
        var it = Selected(); if (it == null) return;
        if (!isSatpam)
        {
            if (!string.Equals(it.DibuatOleh, userId, StringComparison.OrdinalIgnoreCase)) { Msg("Anda hanya dapat menghapus laporan milik Anda sendiri."); return; }
            if (Done(it)) { Msg("Laporan yang sudah selesai hanya dapat dihapus oleh satpam."); return; }
            if (it.Jenis == "Ditemukan" && it.Persetujuan == "Disetujui") { Msg("Barang temuan ini sudah tercatat di pos satpam. Minta satpam untuk menghapusnya."); return; }
        }
        string peringatan = Done(it) ? "\n\nLaporan ini sudah selesai dan memuat catatan serah terima. Catatan itu akan ikut hilang." : "";
        if (MessageBox.Show($"Hapus laporan \"{it.Nama}\"?{peringatan}", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        HapusItem(it); ItemRepository.Save(items); RefreshGrid();
    }

    void HapusItem(Item it)
    {
        if (it.Foto != "") ImageStore.Delete(it.Foto);
        items.Remove(it);
    }

    void BersihkanSelesai()
    {
        var selesai = items.Where(i => Done(i)).ToList();
        if (selesai.Count == 0) { Msg("Tidak ada laporan selesai untuk dibersihkan."); return; }
        if (MessageBox.Show($"Hapus {selesai.Count} laporan yang sudah selesai?\n\nCatatan serah terima (siapa yang mengambil, waktu, dan petugas) pada laporan itu ikut terhapus.",
            "Bersihkan Laporan Selesai", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        foreach (var i in selesai) HapusItem(i);
        ItemRepository.Save(items); RefreshGrid();
    }

    void Detail()
    {
        var it = Selected(); if (it == null) return;
        using var d = new DetailForm(it, isSatpam, userId);
        d.ShowDialog(this);
    }
}