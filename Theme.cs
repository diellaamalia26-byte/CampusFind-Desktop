namespace CampusFind;

public static class Theme
{
    /// <summary>Skala layar Windows (100% = 1.0, 150% = 1.5). Semua ukuran piksel lewat S().</summary>
    public static readonly float Scale = GetScale();
    static float GetScale() { using var g = Graphics.FromHwnd(IntPtr.Zero); return g.DpiX / 96f; }
    public static int S(int n) => (int)Math.Round(n * Scale);

    public static readonly Color Primary = Color.FromArgb(30, 78, 156);
    public static readonly Color PrimaryDark = Color.FromArgb(22, 58, 120);
    public static readonly Color PrimaryLight = Color.FromArgb(227, 236, 252);
    public static readonly Color Bg = Color.FromArgb(244, 246, 250);
    public static readonly Color Text = Color.FromArgb(31, 41, 55);
    public static readonly Color Muted = Color.FromArgb(107, 114, 128);
    public static readonly Color Border = Color.FromArgb(215, 220, 230);
    public static readonly Color Lost = Color.FromArgb(234, 88, 12);
    public static readonly Color Found = Color.FromArgb(22, 163, 74);
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);
    public static readonly Color Amber = Color.FromArgb(180, 83, 9);

    public static readonly Font Base = new("Segoe UI", 10f);
    public static readonly Font Bold = new("Segoe UI", 10f, FontStyle.Bold);

    public static Button MakeButton(string text, Color back, Color? fore = null, bool outline = false)
    {
        var b = new Button
        {
            Text = text, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(0, S(38)), Padding = new Padding(S(12), S(4), S(12), S(4)),
            FlatStyle = FlatStyle.Flat, BackColor = back, ForeColor = fore ?? Color.White,
            Font = Bold, Cursor = Cursors.Hand, Margin = new Padding(0, 0, S(8), S(6)), UseVisualStyleBackColor = false
        };
        b.FlatAppearance.BorderSize = outline ? 1 : 0;
        b.FlatAppearance.BorderColor = Border;
        b.FlatAppearance.MouseOverBackColor = outline ? PrimaryLight
            : Color.FromArgb(back.A, (int)(back.R * 0.85), (int)(back.G * 0.85), (int)(back.B * 0.85));
        return b;
    }

    public static Label Caption(string text) => new() { Text = text, AutoSize = true, ForeColor = Muted, Font = Base };

    /// <summary>Pastikan form tidak lebih besar dari layar.</summary>
    public static void FitToScreen(Form f, bool center)
    {
        var wa = Screen.FromControl(f).WorkingArea;
        int w = Math.Min(f.Width, wa.Width), h = Math.Min(f.Height, wa.Height);
        if (w != f.Width || h != f.Height) f.Size = new Size(w, h);
        if (center) f.Location = new Point(wa.X + (wa.Width - f.Width) / 2, wa.Y + (wa.Height - f.Height) / 2);
    }
}

/// <summary>Kartu ringkasan: tinggi mengikuti isi, jadi teks tidak pernah terpotong.</summary>
public class StatCard : TableLayoutPanel
{
    readonly Label lblTitle = new() { AutoSize = true, ForeColor = Theme.Muted, Font = new Font("Segoe UI", 9.5f) };
    readonly Label lblValue = new() { AutoSize = true, Font = new Font("Segoe UI Semibold", 20f) };
    readonly Panel strip = new() { Size = new Size(Theme.S(6), 1), Dock = DockStyle.Fill, Margin = Padding.Empty };

    public string Title { get => lblTitle.Text; set => lblTitle.Text = value; }
    public string Value { get => lblValue.Text; set => lblValue.Text = value; }
    public Color Accent { set { strip.BackColor = value; lblValue.ForeColor = value; } }

    public StatCard()
    {
        ColumnCount = 2; RowCount = 2; BackColor = Color.White; Dock = DockStyle.Fill;
        AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink; Margin = new Padding(Theme.S(6));
        ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Theme.S(6)));
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        RowStyles.Add(new RowStyle(SizeType.AutoSize));
        RowStyles.Add(new RowStyle(SizeType.AutoSize));
        lblTitle.Margin = new Padding(Theme.S(12), Theme.S(10), Theme.S(6), 0);
        lblValue.Margin = new Padding(Theme.S(12), 0, Theme.S(6), Theme.S(8));
        Controls.Add(strip, 0, 0); SetRowSpan(strip, 2);
        Controls.Add(lblTitle, 1, 0);
        Controls.Add(lblValue, 1, 1);
    }
}

/// <summary>Pembantu layout form: susunan vertikal otomatis (label di atas isian).</summary>
public static class UI
{
    public static TableLayoutPanel Stack() 
    {
        var t = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1,
            Padding = new Padding(Theme.S(20), Theme.S(6), Theme.S(20), Theme.S(10)) };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        return t;
    }

    public static void Add(TableLayoutPanel t, Control c)
    {
        t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        t.Controls.Add(c);
    }

    /// <summary>Tambah isian dengan judul di atasnya. height > 0 untuk kotak teks banyak baris.</summary>
    public static Label Field(TableLayoutPanel t, string caption, Control c, int height = 0)
    {
        var cap = Theme.Caption(caption);
        cap.MaximumSize = new Size(Theme.S(440), 0);
        cap.Margin = new Padding(0, Theme.S(12), 0, Theme.S(3));
        Add(t, cap);
        if (height > 0)
        {
            var host = new Panel { Height = Theme.S(height), Dock = DockStyle.Fill, Margin = Padding.Empty };
            c.Dock = DockStyle.Fill; host.Controls.Add(c); c = host;
        }
        else c.Dock = DockStyle.Fill;
        c.Margin = Padding.Empty;
        Add(t, c);
        return cap;
    }

    public static void Note(TableLayoutPanel t, string text, Color? color = null)
    {
        Add(t, new Label { Text = text, AutoSize = true, MaximumSize = new Size(Theme.S(440), 0), ForeColor = color ?? Theme.Muted,
            Font = new Font("Segoe UI", 8.5f), Margin = new Padding(0, Theme.S(4), 0, 0) });
    }

    public static Control Banner(string title, Color back, string small = null)
    {
        var t = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1,
            BackColor = back, Padding = new Padding(Theme.S(20), Theme.S(14), Theme.S(20), Theme.S(14)) };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        if (small != null)
            t.Controls.Add(new Label { Text = small, ForeColor = Color.White, Font = new Font("Segoe UI", 9f, FontStyle.Bold), AutoSize = true, Margin = Padding.Empty });
        t.Controls.Add(new Label { Text = title, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 16f), AutoSize = true,
            MaximumSize = new Size(Theme.S(460), 0), Margin = Padding.Empty });
        return t;
    }

    /// <summary>Baris tombol di bawah form. Tombol pertama berada paling kanan.</summary>
    public static FlowLayoutPanel ButtonBar(params Button[] buttons)
    {
        var p = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, BackColor = Color.White,
            Padding = new Padding(Theme.S(12), Theme.S(10), Theme.S(12), Theme.S(4)) };
        p.Controls.AddRange(buttons);
        return p;
    }
}
