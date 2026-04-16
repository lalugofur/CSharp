// ==== OBJECT ====
var saham1 = new Saham("BBCA", "BCA", 9500);
var saham2 = new Saham("BBRI", "BRI", 4500);
Console.WriteLine(saham1.Info());
Console.WriteLine(saham2.Info());

// ==== INHERITANCE ====
var obligasi = new Obligasi("ORI023", 1000000, 6.9);
Console.WriteLine(obligasi.JenisAset());
Console.WriteLine(obligasi.InfoObligasi());

// ==== INTERFACE ====
var ritel = new SahamRitel();
ritel.Beli(10);
ritel.Jual(5);
Console.WriteLine($"Profit: Rp {ritel.HitungProfit():N0}");

// ==== Class Saham ====
public class Saham {
    public string Kode { get; set; }
    public string Nama { get; set; }
    public double Harga { get; set; }

    // Constructor
    public Saham(string kode, string nama, double harga){
        Kode = kode;
        Nama = nama;
        Harga = harga;
    }

    // method
    public string Info(){
        return $"{Kode} - {Nama}: Rp {Harga:N0}";
    }
}

// ==== Class Aset (parent) ====
public class Aset {
    public string Nama { get; set; }
    public double NilaiAwal { get; set; }

    public Aset(string nama, double nilaiAwal) {
        Nama = nama;
        NilaiAwal = nilaiAwal;
    }

    public virtual string JenisAset() => "Aset Umum";
}

// ==== Class OBLIGASI (child) ====
public class Obligasi : Aset {
    public double Kupon { get; set;}

    public Obligasi(string nama, double nilaiAwal, double kupon)
    : base (nama, nilaiAwal){
        Kupon = kupon;
    }

    public override string JenisAset() => "Obligasi";

    public string InfoObligasi(){
        return $"{Nama} | Nilai: Rp {NilaiAwal:N0} | Kupon: {Kupon}%";
    }
}

// ==== INTERFACE ====
public interface ITransaksi {
    void Beli(int lot);
    void Jual(int lot);
    double HitungProfit();
}

// ==== CLASS SAHAMRITEL ====
public class SahamRitel : ITransaksi{
    public void Beli(int lot) => Console.WriteLine($"Beli {lot} lot");
    public void Jual(int lot) => Console.WriteLine($"Jual {lot} lot");
    public double HitungProfit() => 150000.0;
}


