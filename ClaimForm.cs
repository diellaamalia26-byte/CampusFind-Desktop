namespace CampusFind;

/// <summary>Form serah terima barang temuan ke pemilik, dengan verifikasi oleh satpam.</summary>
public class ClaimForm : Form
{
    readonly ComboBox cmbPengajuan = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    readonly TextBox txtNama = new() { BorderStyle = BorderStyle.FixedSingle };
    readonly TextBox txtId = new() { BorderStyle = BorderStyle.FixedSingle };
    readonly TextBox txtCiri = new() { Multiline = true, BorderStyle = BorderStyle.FixedSingle };
    readonly TextBox txtCatatan = new() { Multiline = true, BorderStyle = BorderStyle.FixedSingle };
    readonly CheckBox chkId = new() { Text = "Identitas (KTM/KTP) pengambil sudah saya periksa", AutoSize = true, Margin = new Padding(0, Theme.S(10), 0, 0) };
    readonly CheckBox chkCiri = new() { Text = "Jawaban/ciri yang disebutkan SESUAI dengan data rahasia", AutoSize = true, Margin = new Padding(0, Theme.S(6), 0, 0) };

    public ClaimForm(Item item, string petugas)
    {
        Text = "Serah Terima Barang";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        ClientSize = new Size(Theme.S(520), Theme.S(740));
        BackColor = Color.White; Font = Theme.Base;
        Shown += (s, e) => Theme.FitToScreen(this, false);

        var secret = new TextBox
        {
            ReadOnly = true,
            Multiline = true,
            BorderStyle = BorderStyle.FixedSingle,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.FromArgb(255, 248, 225),
            Text = string.IsNullOrWhiteSpace(item.DetailRahasia)
                ? "(Tidak ada data rahasia tercatat. Verifikasi lewat identitas serta penjelasan lokasi dan waktu kehilangan.)"
                : item.DetailRahasia
        };

        var pend = item.PengajuanKlaim.Where(p => p.Status == "Menunggu").ToList();
        var btnTolak = Theme.MakeButton("✖  Tolak Pengajuan", Theme.Amber);
        btnTolak.Visible = false;
        cmbPengajuan.Items.Add("(Klaim langsung di pos, tanpa pengajuan aplikasi)");
        foreach (var p in pend) cmbPengajuan.Items.Add($"{p.Nama} ({p.PengajuId})  •  {p.Waktu:dd/MM HH:mm}");
        cmbPengajuan.SelectedIndex = 0;
        cmbPengajuan.SelectedIndexChanged += (s, e) =>
        {
            int i = cmbPengajuan.SelectedIndex - 1;
            btnTolak.Visible = i >= 0;
            if (i >= 0) { var p = pend[i]; txtNama.Text = p.Nama; txtId.Text = p.PengajuId; txtCiri.Text = p.Ciri; }
            else { txtNama.Text = txtId.Text = txtCiri.Text = ""; }
        };

        var stack = UI.Stack();
        if (!string.IsNullOrWhiteSpace(item.Pertanyaan))
            UI.Add(stack, new Label
            {
                Text = "❓ Pertanyaan verifikasi: " + item.Pertanyaan,
                Font = Theme.Bold,
                ForeColor = Theme.Primary,
                AutoSize = true,
                MaximumSize = new Size(Theme.S(440), 0),
                Margin = new Padding(0, Theme.S(10), 0, 0)
            });
        UI.Field(stack, "🔒 Jawaban benar / data rahasia (untuk dicocokkan, jangan ditunjukkan ke pengambil)", secret, 70);
        UI.Field(stack, $"Pengajuan klaim dari aplikasi ({pend.Count} menunggu)", cmbPengajuan);
        UI.Field(stack, "Nama pengambil *", txtNama);
        UI.Field(stack, "NIM / No. identitas (sesuai KTM/KTP yang ditunjukkan) *", txtId);
        UI.Field(stack, "Jawaban / ciri-ciri yang disebutkan pengambil *", txtCiri, 70);
        UI.Field(stack, "Catatan (opsional)", txtCatatan, 50);
        UI.Add(stack, chkId);
        UI.Add(stack, chkCiri);
        UI.Note(stack, $"Diserahkan oleh petugas: {petugas}  •  {DateTime.Now:dd MMM yyyy HH:mm}");

        var ok = Theme.MakeButton("Serahkan Barang", Theme.Found);
        var cancel = Theme.MakeButton("Batal", Color.White, Theme.Text, true);
        cancel.DialogResult = DialogResult.Cancel;

        btnTolak.Click += (s, e) =>
        {
            int sel = cmbPengajuan.SelectedIndex - 1; if (sel < 0) return;
            if (MessageBox.Show($"Tolak pengajuan dari {pend[sel].Nama}?\nPengajuan yang ditolak dihitung sebagai percobaan klaim gagal.",
                "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            pend[sel].Status = "Ditolak";
            DialogResult = DialogResult.No;           // MainForm menyimpan perubahan
        };

        ok.Click += (s, e) =>
        {
            if (txtNama.Text.Trim() == "" || txtId.Text.Trim() == "" || txtCiri.Text.Trim() == "")
            { MessageBox.Show("Nama, identitas, dan jawaban/ciri yang disebutkan wajib diisi.", "CampusFind", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (!chkId.Checked || !chkCiri.Checked)
            { MessageBox.Show("Centang kedua verifikasi (identitas diperiksa dan jawaban sesuai) sebelum menyerahkan barang.", "CampusFind", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            int sel = cmbPengajuan.SelectedIndex - 1;
            if (sel >= 0 && !string.Equals(txtId.Text.Trim(), pend[sel].PengajuId, StringComparison.OrdinalIgnoreCase))
            {
                if (MessageBox.Show($"NIM/ID yang Anda isi ({txtId.Text.Trim()}) berbeda dengan akun pengaju ({pend[sel].PengajuId}).\nIni bisa berarti akun dipakai orang lain. Tetap serahkan barang?",
                    "Peringatan", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            }

            foreach (var p in pend) p.Status = "Ditutup";          // pengajuan lain ditutup (bukan dihitung gagal)
            if (sel >= 0) pend[sel].Status = "Diterima";

            item.Status = "Sudah Diklaim";
            item.KlaimNama = txtNama.Text.Trim(); item.DiklaimOleh = item.KlaimNama;
            item.KlaimIdentitas = txtId.Text.Trim();
            item.KlaimCiri = txtCiri.Text.Trim(); item.KlaimCatatan = txtCatatan.Text.Trim();
            item.KlaimPetugas = petugas; item.KlaimTanggal = DateTime.Now;
            DialogResult = DialogResult.OK;
        };
        CancelButton = cancel;

        var body = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        body.Controls.Add(stack);
        Controls.Add(body);
        Controls.Add(UI.ButtonBar(ok, cancel, btnTolak));
        Controls.Add(UI.Banner(item.Nama, Theme.Found, "SERAH TERIMA BARANG TEMUAN"));
    }
}