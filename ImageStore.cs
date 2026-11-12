using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace CampusFind;

/// <summary>Penyimpanan foto barang di %AppData%\CampusFind\images.</summary>
public static class ImageStore
{
    static readonly string Dir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CampusFind", "images");

    /// <summary>Salin foto: dikecilkan (maks 900 px), diputar sesuai EXIF, metadata (GPS dll) dibuang.</summary>
    public static string Save(string sourcePath)
    {
        Directory.CreateDirectory(Dir);
        using var fs = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var src = Image.FromStream(fs);
        try
        {
            if (Array.IndexOf(src.PropertyIdList, 0x0112) >= 0)
            {
                switch (src.GetPropertyItem(0x0112).Value[0])
                {
                    case 3: src.RotateFlip(RotateFlipType.Rotate180FlipNone); break;
                    case 6: src.RotateFlip(RotateFlipType.Rotate90FlipNone); break;
                    case 8: src.RotateFlip(RotateFlipType.Rotate270FlipNone); break;
                }
            }
        }
        catch { }
        float r = Math.Min(1f, 900f / Math.Max(src.Width, src.Height));
        int w = Math.Max(1, (int)(src.Width * r)), h = Math.Max(1, (int)(src.Height * r));
        using var bmp = new Bitmap(w, h);
        using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.White);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(src, 0, 0, w, h);
        }
        var name = Guid.NewGuid().ToString("N") + ".jpg";
        bmp.Save(Path.Combine(Dir, name), ImageFormat.Jpeg);
        return name;
    }

    public static void Delete(string fileName)
    {
        try { var p = Path.Combine(Dir, fileName); if (File.Exists(p)) File.Delete(p); } catch { }
    }

    public static Image Load(string fileName)
    {
        var p = Path.Combine(Dir, fileName);
        return File.Exists(p) ? LoadFile(p) : null;
    }

    public static Image LoadFile(string path)
    {
        try
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var img = Image.FromStream(fs);
            return new Bitmap(img);
        }
        catch { return null; }
    }
}