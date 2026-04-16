// variabel & tipe data
int angka = 10;
double desimal = 3.14;
string nama = "Abdoel";
bool aktif = true;

// var = tipe otomatis
var kota = "Mataram";

// string interpolation 
Console.WriteLine($"Halo, {nama}! Kota: {kota}");

// kondisi & perulangan
// if else
int nilai = 86;
if (nilai >= 80) {
    Console.WriteLine("Lulus");
} else {
    Console.WriteLine("Tidak Lulus");
}

// for loop
for (int i = 0; i < 5; i++) {
    Console.WriteLine($"Iterasi ke--{i}");
}

// foreach
var buah = new List<string> {"Apel", "Mangga", "Jeruk"};
foreach (var b in buah) {
    Console.WriteLine(b);
}

// method/fungsi
//method dengan return value
static int Tambah(int a, int b) {
    return a + b;
}

//method tanpa return (void)
static void SapaUser(string nama) {
    Console.WriteLine($"Halo, {nama}!");
}

// memanggil
int hasil = Tambah(5, 3); // hasil = 8
SapaUser("Abdoel");
Console.WriteLine($"Hasil tambah: {hasil}");