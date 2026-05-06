using System.Reflection.Metadata.Ecma335;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace tugasPBO
{
    class Kendaraan
    {
        public string nama;
        public int kecepatan;

        public Kendaraan(string nama, int kecepatan)
        {

            this.nama = nama;
            this.kecepatan = kecepatan;
        }
        public virtual void Bergerak()
        {
            Console.WriteLine($"{nama} sedang bergerak");
        }
        public virtual void InfoKendaraan()
        {
            Console.WriteLine($"Nama: {nama} : sedang bergerak  dengan kecepatan {kecepatan} km/jam.");
        }
    }

    class Darat : Kendaraan
    {
        public int jumlahRoda;
        public Darat(string nama, int kecepatan, int jumlahRoda) : base(nama, kecepatan)
        {
            this.jumlahRoda = jumlahRoda;
        }
        public void HitungRoda()
        {
            Console.WriteLine($"Jumlah roda: {jumlahRoda}");
        }
        public override void Bergerak()
        {
            Console.WriteLine($"{nama} bergerak di darat dengan roda");
        }
    }

    class Air : Kendaraan
    {
        public string jenisAir;
        public Air(string nama, int kecepatan, string jenisAir) : base(nama, kecepatan)
        {
            this.jenisAir = jenisAir;
        }
        public void CekKondisiAir()
        {
            Console.WriteLine($"Berlayar di air  {jenisAir}");
        }
        public override void Bergerak()
        {
            Console.WriteLine($"{nama} bergerak di air");
        }
    }

    class Mobil : Darat
    {
        public Mobil(string nama, int kecepatan, int jumlahRoda) : base(nama, kecepatan, jumlahRoda) { }
        public void Klakson()
        {
            Console.WriteLine("Tin! tin!");
        }
        public override void Bergerak()
        {
            Console.WriteLine($"{nama} melaju di jalan raya");
        }
    }

    class Motor : Darat
    {
        public Motor(string nama, int kecepatan, int jumlahRoda) : base(nama, kecepatan, jumlahRoda) { }
        public void Gaspol()
        {
            Console.WriteLine("Nguengggg!");
        }
        public override void Bergerak()
        {
            Console.WriteLine($"{nama} melaju dengan cepat");
        }
    }

    class Kapal : Air
    {
        public Kapal(string nama, int kecepatan, string jenisAir) : base(nama, kecepatan, jenisAir) { }
        public void Berlayar()
        {
            Console.WriteLine("Kapal sedang berlayar");
        }
        public override void Bergerak()
        {
            Console.WriteLine($"{nama} berlayar di laut");
        }
    }

    class Perahu : Air
    {
        public Perahu(string nama, int kecepatan, string jenisAir) : base(nama, kecepatan, jenisAir) { }
        public void Dayung()
        {
            Console.WriteLine($"{nama} bergerak dengan dayung");
        }
    }

    class Garasi
    {
        public List<Kendaraan> daftarKendaraaan = new List<Kendaraan>();
        public void TambahKendaraan(Kendaraan kendaraan)
        {
            daftarKendaraaan.Add(kendaraan);
        }
        public void DaftarKendaraan()
        {
            foreach (var kendaraan in daftarKendaraaan)
            {
                kendaraan.InfoKendaraan();
                kendaraan.Bergerak();
                Console.WriteLine("--------------");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            //buat objek garasi
            Garasi garasi = new Garasi();

            //buat beberapa objek kendaraan
            Mobil mobil = new Mobil("Avanza", 120, 4);
            Motor motor = new Motor("Vario", 100, 2);
            Kapal kapal = new Kapal("Titanic", 50, "laut");
            Perahu perahu = new Perahu("Sampan", 20, "sungai");

            //tambahkan ke garasi
            garasi.TambahKendaraan(mobil);
            garasi.TambahKendaraan(motor);
            garasi.TambahKendaraan(kapal);
            garasi.TambahKendaraan(perahu);

            //tampilkan semua data
            garasi.DaftarKendaraan();

            //Demonstrasikan polymorphism
            Console.WriteLine("\n---Demonstrasi polymorphism---");
            Kendaraan k = new Motor("Vario", 150, 2);
            k.Bergerak();
            Console.WriteLine("-------------------------");

            // panggil Method khusus
            Console.WriteLine("\n--- METHOD KHUSUS ---");
            mobil.Klakson();
            motor.Gaspol();
            kapal.Berlayar();
            perahu.Dayung();
            Console.WriteLine("-------------------------\n");
        }
    }
}