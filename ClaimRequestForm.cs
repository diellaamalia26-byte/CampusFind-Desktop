namespace CampusFind;

/// <summary>Mahasiswa mengajukan klaim atas barang temuan. Satpam memverifikasi saat serah terima.</summary>
public class ClaimRequestForm : Form
{
    readonly TextBox txtNama = new() { BorderStyle = BorderStyle.FixedSingle };
    readonly TextBox txtCiri = new() { Multiline = true, BorderStyle = BorderStyle.FixedSingle };
    readonly TextBox txtCatatan = new() { Multiline = true, BorderStyle = BorderStyle.FixedSingle };

    public ClaimRequestForm(Item item, string nama, string userId)
    {
        Text = "Ajukan Klaim";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        ClientSize = new Size(Theme.S(500), Theme.S(600));
        BackColor = Color.White; Font = Theme.Base;
        Shown += (s, e) => Theme.FitToScreen(this, false);

        bool adaTanya = !string.IsNullOrWhiteSpace(item.Pertanyaan);
        txtNama.Text = nama;
        var stack = UI.Stack();
        UI.Note(stack, "Jawab dengan spesifik hal yang hanya pemilik asli tahu. Satpam akan mencocokkan jawaban Anda dengan data rahasia dan memeriksa KTM/KTP Anda saat serah terima di pos. Jawaban asal-asalan akan ditolak, dan 3 pengajuan ditolak dalam 24 jam akan memblokir pengajuan berikutnya.", Theme.Amber);
        if (adaTanya)
            UI.Add(stack, new Label
            {
                Text = "❓ " + item.Pertanyaan,
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Theme.Primary,
                AutoSize = true,
                MaximumSize = new Size(Theme.S(440), 0),
                Margin = new Padding(0, Theme.S(14), 0, 0)
            });
        UI.Field(stack, "Nama *", txtNama);
        UI.Field(stack, adaTanya ? "Jawaban Anda atas pertanyaan di atas *" : "Ciri-ciri barang menurut Anda *", txtCiri, 90);
        UI.Field(stack, "Catatan tambahan (opsional)", txtCatatan, 60);

        var ok = Theme.MakeButton("Kirim Pengajuan", Theme.Primary);
        var cancel = Theme.MakeButton("Batal", Color.White, Theme.Text, true);
        cancel.DialogResult = DialogResult.Cancel;
        ok.Click += (s, e) =>
        {
            if (txtNama.Text.Trim() == "" || txtCiri.Text.Trim() == "")
            { MessageBox.Show("Nama dan jawaban wajib diisi.", "CampusFind", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (txtCiri.Text.Trim().Length < 10)
            { MessageBox.Show("Jawaban terlalu singkat. Jelaskan lebih spesifik (minimal 10 karakter).", "CampusFind", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            item.PengajuanKlaim.Add(new Pengajuan
            {
                Nama = txtNama.Text.Trim(),
                PengajuId = userId,
                Ciri = txtCiri.Text.Trim(),
                Catatan = txtCatatan.Text.Trim(),
                Waktu = DateTime.Now,
                Status = "Menunggu"
            });
            DialogResult = DialogResult.OK;
        };
        CancelButton = cancel;

        var body = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        body.Controls.Add(stack);
        Controls.Add(body);
        Controls.Add(UI.ButtonBar(ok, cancel));
        Controls.Add(UI.Banner(item.Nama, Theme.Primary, "🙋 AJUKAN KLAIM BARANG"));
    }
}