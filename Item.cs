using System.Text.Json;

namespace CampusFind;

/// <summary>Pengajuan klaim dari mahasiswa atas barang temuan (diverifikasi satpam).</summary>
public class Pengajuan
{
    public string Nama { get; set; } = "";
    public string PengajuId { get; set; } = "";
    public string Ciri { get; set; } = "";
    public string Catatan { get; set; } = "";
    public DateTime Waktu { get; set; } = DateTime.Now;
    public string Status { get; set; } = "Menunggu";   // Menunggu / Diterima / Ditolak / Ditutup
}

public class Item
{
    public int Id { get; set; }
    public string Jenis { get; set; } = "Hilang";            // Hilang / Ditemukan
    public string Nama { get; set; } = "";                   // nama barang
    public string Kategori { get; set; } = "Lainnya";
    public string Lokasi { get; set; } = "";
    public DateTime Tanggal { get; set; } = DateTime.Today;
    public string Deskripsi { get; set; } = "";
    public string Pelapor { get; set; } = "";
    public string Status { get; set; } = "Belum Diklaim";    // Belum Diklaim / Sudah Diklaim
    public string DiklaimOleh { get; set; } = "";

    // ---- foto ----
    public string Foto { get; set; } = "";                   // nama file di folder images
    public bool FotoRahasia { get; set; }                    // true = hanya pelapor & satpam

    // ---- privasi ----
    public string DetailRahasia { get; set; } = "";
    public string Pertanyaan { get; set; } = "";             // pertanyaan verifikasi (publik) untuk pengklaim barang temuan
    public string DibuatOleh { get; set; } = "";

    // ---- persetujuan satpam ----
    public string Persetujuan { get; set; } = "Disetujui";   // Menunggu / Disetujui / Ditolak
    public string AlasanDitolak { get; set; } = "";
    public string DisetujuiOleh { get; set; } = "";

    // ---- pengajuan klaim & serah terima ----
    public List<Pengajuan> PengajuanKlaim { get; set; } = new();
    public string KlaimNama { get; set; } = "";
    public string KlaimIdentitas { get; set; } = "";
    public string KlaimCiri { get; set; } = "";
    public string KlaimCatatan { get; set; } = "";
    public string KlaimPetugas { get; set; } = "";
    public DateTime? KlaimTanggal { get; set; }

    /// <summary>Detail rahasia hanya boleh dilihat satpam dan pembuat laporan.</summary>
    public bool BolehLihatRahasia(bool isSatpam, string userId) =>
        isSatpam || (!string.IsNullOrEmpty(DibuatOleh) && string.Equals(DibuatOleh, userId, StringComparison.OrdinalIgnoreCase));

    /// <summary>Laporan belum disetujui hanya terlihat oleh satpam dan pembuatnya.</summary>
    public bool TerlihatOleh(bool isSatpam, string userId) => Persetujuan == "Disetujui" || BolehLihatRahasia(isSatpam, userId);

    public bool FotoTerlihat(bool isSatpam, string userId) =>
        Foto != "" && (!FotoRahasia || BolehLihatRahasia(isSatpam, userId));
}

public static class ItemRepository
{
    static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CampusFind", "items.json");

    public static List<Item> Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<List<Item>>(File.ReadAllText(FilePath)) ?? new();
        }
        catch { /* file rusak -> mulai kosong */ }
        return new List<Item>();
    }

    public static void Save(List<Item> items)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true }));
    }

    public static int NextId(List<Item> items) => items.Count == 0 ? 1 : items.Max(i => i.Id) + 1;
}