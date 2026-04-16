// ===== DATA =====
var sahamList = new List<Saham> {
    new Saham("BBCA", "BCA", 9500),
    new Saham("BBRI", "BRI", 4500),
    new Saham("TLKM", "Telkom", 3200),
    new Saham("ASII", "Astra", 5800),
};

// Filter harga > 4000
var mahal = sahamList.Where(s => s.Harga > 4000).ToList();
Console.WriteLine("=== Saham Mahal ===");
foreach (var s in mahal) Console.WriteLine(s.Info());

// Urutkan harga tertinggi
var urut = sahamList.OrderByDescending(s => s.Harga).ToList();
Console.WriteLine("\n=== Urut Harga ===");
foreach (var s in urut) Console.WriteLine(s.Info());

// Ambil nama saja
var namaList = sahamList.Select(s => s.Nama).ToList();
Console.WriteLine("\n=== Daftar Nama ===");
foreach (var n in namaList) Console.WriteLine(n);

// Hitung total nilai
var total = sahamList.Sum(s => s.Harga);
Console.WriteLine($"\nTotal Harga: Rp {total:N0}");

// Chain — gabungan beberapa LINQ sekaligus
Console.WriteLine("\n=== Saham > 4000, Urut Nama ===");
var hasil = sahamList
    .Where(s => s.Harga > 4000)
    .OrderBy(s => s.Nama)
    .Select(s => s.Info())
    .ToList();
foreach (var h in hasil) Console.WriteLine(h);

// ===== ASYNC/AWAIT =====
Console.WriteLine("\n=== Async Test ===");
var data = await AmbilDataSahamAsync(1);
Console.WriteLine(data);

// Simulasi ambil beberapa data sekaligus
var tasks = new List<Task<string>> {
    AmbilDataSahamAsync(1),
    AmbilDataSahamAsync(2),
    AmbilDataSahamAsync(3),
};
var results = await Task.WhenAll(tasks);
foreach (var r in results) Console.WriteLine(r);

// ===== METHOD ASYNC =====
static async Task<string> AmbilDataSahamAsync(int id) {
    await Task.Delay(500); // simulasi delay dari database
    return $"Data saham id-{id} berhasil diambil";
}

// ===== CLASS =====
public class Saham {
    public string Kode { get; set; }
    public string Nama { get; set; }
    public double Harga { get; set; }

    public Saham(string kode, string nama, double harga) {
        Kode = kode;
        Nama = nama;
        Harga = harga;
    }

    public string Info() => $"{Kode} - {Nama}: Rp {Harga:N0}";
}