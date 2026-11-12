namespace CampusFind;

public class ItemForm : Form
{
    // satu kategori = satu jenis barang, supaya mudah dicari
    static readonly object[] Kategori =
    {
        "Dompet", "Tas", "Kunci", "HP", "Laptop", "Charger", "Earphone", "KTM", "Dokumen",
        "Jaket", "Payung", "Botol Minum", "Buku", "Alat Tulis", "Kacamata", "Lainnya"
    };

    readonly Item item;
    readonly ComboBox cmbJenis = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    readonly TextBox txtNama = new() { BorderStyle = BorderStyle.FixedSingle, PlaceholderText = "Contoh: Dompet kulit hitam" };
    readonly ComboBox cmbKategori = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    readonly TextBox txtLokasi = new() { BorderStyle = BorderStyle.FixedSingle };
    readonly DateTimePicker dtp = new() { Format = DateTimePickerFormat.Short };
    readonly TextBox txtDesk = new() { Multiline = true, BorderStyle = BorderStyle.FixedSingle };
    readonly TextBox txtPertanyaan = new() { BorderStyle = BorderStyle.FixedSingle, PlaceholderText = "Contoh: Apa warna wallpaper HP ini?" };
    readonly TextBox txtRahasia = new() { Multiline = true, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(255, 248, 225) };
    readonly TextBox txtPelapor = new() { BorderStyle = BorderStyle.FixedSingle };
    readonly PictureBox pic = new()
    {
        Size = new Size(Theme.S(110), Theme.S(110)),
        BorderStyle = BorderStyle.FixedSingle,
        SizeMode = PictureBoxSizeMode.Zoom,
        BackColor = Theme.Bg,
        Margin = new Padding(0, 0, Theme.S(12), 0)
    };
    readonly CheckBox chkFotoRahasia = new() { Text = "Sembunyikan foto dari publik", AutoSize = true, Margin = new Padding(0, Theme.S(6), 0, 0) };
    string newSource;
    bool removeFoto;

    public ItemForm(Item item, bool isSatpam)
    {
        this.item = item;
        Text = item.Id == 0 ? "Tambah Laporan" : "Ubah Laporan";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        ClientSize = new Size(Theme.S(500), Theme.S(680));
        BackColor = Color.White; Font = Theme.Base;
        Shown += (s, e) => Theme.FitToScreen(this, false);
        FormClosed += (s, e) => pic.Image?.Dispose();

        cmbJenis.Items.AddRange(new object[] { "Hilang", "Ditemukan" });
        cmbKategori.Items.AddRange(Kategori);
        cmbJenis.SelectedItem = item.Jenis; if (cmbJenis.SelectedIndex < 0) cmbJenis.SelectedIndex = 0;
        cmbKategori.SelectedItem = item.Kategori; if (cmbKategori.SelectedIndex < 0) cmbKategori.SelectedItem = "Lainnya";
        txtNama.Text = item.Nama; txtLokasi.Text = item.Lokasi; dtp.Value = item.Tanggal;
        txtDesk.Text = item.Deskripsi; txtPertanyaan.Text = item.Pertanyaan;
        txtRahasia.Text = item.DetailRahasia; txtPelapor.Text = item.Pelapor;
        chkFotoRahasia.Checked = item.FotoRahasia;
        if (item.Foto != "") pic.Image = ImageStore.Load(item.Foto);

        var stack = UI.Stack();
        UI.Field(stack, "Jenis laporan", cmbJenis);
        UI.Field(stack, "Nama barang *", txtNama);
        UI.Field(stack, "Kategori", cmbKategori);
        var lblLokasi = UI.Field(stack, "Lokasi *", txtLokasi);
        var lblTgl = UI.Field(stack, "Tanggal", dtp);
        UI.Field(stack, "Deskripsi (ciri umum yang boleh dilihat orang lain)", txtDesk, 70);

        var btnPilih = Theme.MakeButton("Pilih foto...", Color.White, Theme.Text, true);
        var btnHapus = Theme.MakeButton("Hapus foto", Color.White, Theme.Text, true);
        var btnCol = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false, Margin = Padding.Empty };
        btnCol.Controls.AddRange(new Control[] { btnPilih, btnHapus });
        var fotoRow = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = Padding.Empty };
        fotoRow.Controls.AddRange(new Control[] { pic, btnCol });
        UI.Field(stack, "Foto (opsional)", fotoRow);
        UI.Add(stack, chkFotoRahasia);

        var lblPert = UI.Field(stack, "❓ Pertanyaan verifikasi untuk pengklaim *", txtPertanyaan);
        var lblRahasia = UI.Field(stack, "🔒 Detail rahasia", txtRahasia, 70);
        UI.Note(stack, "Hanya dilihat pelapor & satpam. Barang temuan: isi jawaban yang BENAR atas pertanyaan di atas (satpam akan mencocokkannya dengan jawaban pengklaim). Barang hilang: isi ciri khusus yang hanya Anda tahu (isi dompet, nomor seri, goresan, dll). Jangan ditulis di Deskripsi.");
        UI.Field(stack, isSatpam ? "Nama pelapor/penemu" : "Nama pelapor", txtPelapor);
        if (!isSatpam && item.Id == 0)
            UI.Note(stack, "Laporan akan ditinjau satpam sebelum tampil di daftar. Jika Anda menemukan barang, serahkan ke pos satpam.", Theme.Amber);

        btnPilih.Click += (s, e) =>
        {
            using var dlg = new OpenFileDialog { Title = "Pilih foto barang", Filter = "Gambar|*.jpg;*.jpeg;*.png;*.bmp;*.gif" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            var img = ImageStore.LoadFile(dlg.FileName);
            if (img == null) { MessageBox.Show("File gambar tidak dapat dibuka.", "CampusFind", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            newSource = dlg.FileName; removeFoto = false;
            var old = pic.Image; pic.Image = img; old?.Dispose();
        };
        btnHapus.Click += (s, e) =>
        {
            newSource = null; removeFoto = true;
            var old = pic.Image; pic.Image = null; old?.Dispose();
        };

        void UpdateCaptions()
        {
            bool f = (string)cmbJenis.SelectedItem == "Ditemukan";
            lblLokasi.Text = f ? "Lokasi ditemukan *" : "Lokasi terakhir terlihat *";
            lblTgl.Text = f ? "Tanggal ditemukan" : "Tanggal hilang";
            lblPert.Visible = txtPertanyaan.Visible = f;      // hanya untuk barang temuan
            lblRahasia.Text = f ? "🔒 Jawaban benar / ciri rahasia" : "🔒 Detail rahasia";
        }
        cmbJenis.SelectedIndexChanged += (s, e) => UpdateCaptions();
        UpdateCaptions();

        var ok = Theme.MakeButton("Simpan", Theme.Primary);
        var cancel = Theme.MakeButton("Batal", Color.White, Theme.Text, true);
        cancel.DialogResult = DialogResult.Cancel;
        ok.Click += (s, e) =>
        {
            bool temuan = (string)cmbJenis.SelectedItem == "Ditemukan";
            if (txtNama.Text.Trim() == "" || txtLokasi.Text.Trim() == "")
            { MessageBox.Show("Nama barang dan lokasi wajib diisi.", "CampusFind", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (temuan && (item.Id == 0 || item.Pertanyaan != "") && (txtPertanyaan.Text.Trim() == "" || txtRahasia.Text.Trim() == ""))
            { MessageBox.Show("Untuk barang temuan, isi Pertanyaan verifikasi dan Jawaban benarnya.\nIni dipakai satpam untuk memastikan yang mengklaim adalah pemilik asli.", "CampusFind", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            var fotoLama = item.Foto;
            if (newSource != null)
            {
                try { item.Foto = ImageStore.Save(newSource); }
                catch { MessageBox.Show("Foto gagal disimpan. Coba pilih file gambar lain.", "CampusFind", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (fotoLama != "") ImageStore.Delete(fotoLama);
            }
            else if (removeFoto) { if (fotoLama != "") ImageStore.Delete(fotoLama); item.Foto = ""; }

            item.FotoRahasia = chkFotoRahasia.Checked;
            item.Jenis = (string)cmbJenis.SelectedItem; item.Nama = txtNama.Text.Trim();
            item.Kategori = (string)cmbKategori.SelectedItem; item.Lokasi = txtLokasi.Text.Trim();
            item.Tanggal = dtp.Value.Date; item.Deskripsi = txtDesk.Text.Trim();
            item.Pertanyaan = temuan ? txtPertanyaan.Text.Trim() : "";
            item.DetailRahasia = txtRahasia.Text.Trim(); item.Pelapor = txtPelapor.Text.Trim();
            DialogResult = DialogResult.OK;
        };
        AcceptButton = ok; CancelButton = cancel;

        var body = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        body.Controls.Add(stack);
        Controls.Add(body);
        Controls.Add(UI.ButtonBar(ok, cancel));
        Controls.Add(UI.Banner(item.Id == 0 ? "➕  Tambah Laporan" : "✏️  Ubah Laporan", Theme.Primary));
    }
}