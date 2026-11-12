namespace CampusFind;

public class DetailForm : Form
{
    PictureBox pic;

    public DetailForm(Item it, bool isSatpam, string userId)
    {
        bool canSee = it.BolehLihatRahasia(isSatpam, userId);
        bool done = it.Status == "Sudah Diklaim";

        Text = "Detail Laporan";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        ClientSize = new Size(Theme.S(540), Theme.S(660));
        BackColor = Color.White; Font = Theme.Base;
        Shown += (s, e) => Theme.FitToScreen(this, false);
        FormClosed += (s, e) => pic?.Image?.Dispose();

        var t = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            Padding = new Padding(Theme.S(20), Theme.S(8), Theme.S(20), Theme.S(8))
        };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        int row = 0;
        void Add(string k, string v, Color? col = null, bool bold = false)
        {
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            t.Controls.Add(new Label { Text = k, AutoSize = true, ForeColor = Theme.Muted, Margin = new Padding(0, Theme.S(8), Theme.S(18), Theme.S(8)) }, 0, row);
            t.Controls.Add(new Label
            {
                Text = string.IsNullOrWhiteSpace(v) ? "-" : v,
                AutoSize = true,
                MaximumSize = new Size(Theme.S(330), 0),
                ForeColor = col ?? Theme.Text,
                Font = bold ? Theme.Bold : Theme.Base,
                Margin = new Padding(0, Theme.S(8), 0, Theme.S(8))
            }, 1, row);
            row++;
        }

        if (it.Persetujuan == "Menunggu") Add("Persetujuan", "⏳ Menunggu persetujuan satpam", Theme.Amber, true);
        else if (it.Persetujuan == "Ditolak") Add("Persetujuan", "✖ Ditolak" + (it.AlasanDitolak != "" ? ": " + it.AlasanDitolak : ""), Theme.Danger, true);

        Add("Kategori", it.Kategori);
        Add("Lokasi", it.Lokasi);
        Add("Tanggal", it.Tanggal.ToString("dddd, dd MMMM yyyy", new System.Globalization.CultureInfo("id-ID")));
        Add("Deskripsi", it.Deskripsi);
        Add("Pelapor", it.Pelapor);
        if (it.Jenis == "Ditemukan" && it.Pertanyaan != "") Add("❓ Pertanyaan verifikasi", it.Pertanyaan, Theme.Primary, true);
        Add("Status", it.Jenis == "Hilang" ? (done ? "Sudah kembali" : "Belum kembali") : (done ? "Sudah diklaim" : "Belum diklaim"));

        if (canSee) Add("🔒 Detail rahasia", it.DetailRahasia, Color.FromArgb(146, 64, 14), true);
        else Add("🔒 Detail rahasia", "Disembunyikan, hanya terlihat oleh pelapor dan satpam.", Theme.Muted);

        if (it.Foto != "" && !it.FotoTerlihat(isSatpam, userId))
            Add("📷 Foto", "Disembunyikan, hanya terlihat oleh pelapor dan satpam.", Theme.Muted);

        if (it.Jenis == "Ditemukan" && it.Persetujuan == "Disetujui")
        {
            if (isSatpam)
            {
                if (it.PengajuanKlaim.Count == 0 && !done) Add("Pengajuan klaim", "Belum ada pengajuan.", Theme.Muted);
                int n = 1;
                foreach (var p in it.PengajuanKlaim)
                    Add($"Pengajuan {n++}", $"{p.Nama} ({p.PengajuId})\nJawaban/ciri: {p.Ciri}" +
                        (p.Catatan != "" ? $"\nCatatan: {p.Catatan}" : "") + $"\n{p.Waktu:dd MMM yyyy HH:mm} • {p.Status}");
            }
            else
            {
                var mine = it.PengajuanKlaim.LastOrDefault(p => string.Equals(p.PengajuId, userId, StringComparison.OrdinalIgnoreCase));
                if (mine != null) Add("Pengajuan Anda", mine.Status == "Menunggu" ? "Menunggu verifikasi satpam. Datang ke pos membawa KTM/KTP." : mine.Status, Theme.Amber, true);
            }
        }

        if (done)
        {
            if (canSee)
            {
                var nama = it.KlaimNama != "" ? it.KlaimNama : it.DiklaimOleh;
                Add("Diambil oleh", nama + (it.KlaimIdentitas != "" ? $" ({it.KlaimIdentitas})" : ""));
                if (it.KlaimCiri != "") Add("Ciri disebutkan", it.KlaimCiri);
                if (it.KlaimCatatan != "") Add("Catatan", it.KlaimCatatan);
                Add("Diserahkan oleh", it.KlaimPetugas + (it.KlaimTanggal.HasValue ? ", " + it.KlaimTanggal.Value.ToString("dd MMM yyyy HH:mm") : ""));
            }
            else Add("Keterangan", "Laporan ini sudah selesai.");
        }

        var body = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        body.Controls.Add(t);
        if (it.FotoTerlihat(isSatpam, userId))
        {
            var img = ImageStore.Load(it.Foto);
            if (img != null)
            {
                pic = new PictureBox { Dock = DockStyle.Top, Height = Theme.S(230), SizeMode = PictureBoxSizeMode.Zoom, Image = img, BackColor = Theme.Bg };
                body.Controls.Add(pic);   // ditambah terakhir -> tampil paling atas
            }
        }

        var close = Theme.MakeButton("Tutup", Theme.Primary);
        close.DialogResult = DialogResult.OK;
        AcceptButton = CancelButton = close;

        Controls.Add(body);
        Controls.Add(UI.ButtonBar(close));
        Controls.Add(UI.Banner(it.Nama, it.Jenis == "Hilang" ? Theme.Lost : Theme.Found, it.Jenis == "Hilang" ? "BARANG HILANG" : "BARANG DITEMUKAN"));
    }
}