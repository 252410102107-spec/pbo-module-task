using System;
using System.Collections.Generic;

namespace TugasOOPStore
{
    public class Produk
    {
        public string Nama { get; set; }
        public double Harga { get; set; }

        public Produk(string nama, double harga)
        {
            Nama = nama;
            Harga = harga;
        }

        public virtual void InfoProduk()
        {
            Console.WriteLine($"Nama Produk : {Nama}");
            Console.WriteLine($"Harga       : Rp{Harga:N0}");
        }

        public virtual string Kategori()
        {
            return "Produk Umum";
        }
    }


    public class Elektronik : Produk
    {
        public int GaransiBulan { get; set; }

        public Elektronik(string nama, double harga, int garansiBulan) : base(nama, harga)
        {
            GaransiBulan = garansiBulan;
        }

        public void CekGaransi()
        {
            Console.WriteLine($"[INFO] Garansi untuk {Nama} berlaku selama {GaransiBulan} bulan.");
        }

        public override string Kategori()
        {
            return "Elektronik";
        }
    }


    public class Makanan : Produk
    {
        public DateTime TanggalKadaluarsa { get; set; }

        public Makanan(string nama, double harga, DateTime tanggalKadaluarsa) : base(nama, harga)
        {
            TanggalKadaluarsa = tanggalKadaluarsa;
        }

        public void CekKadaluarsa()
        {
            if (DateTime.Now > TanggalKadaluarsa)
                Console.WriteLine($"[AWAS] {Nama} sudah kadaluarsa sejak {TanggalKadaluarsa:dd-MMM-yyyy}!");
            else
                Console.WriteLine($"[INFO] {Nama} aman dikonsumsi hingga {TanggalKadaluarsa:dd-MMM-yyyy}.");
        }

        public override string Kategori()
        {
            return "Makanan & Minuman";
        }
    }


    public class Laptop : Elektronik
    {
        public Laptop(string nama, double harga, int garansiBulan) : base(nama, harga, garansiBulan) { }

        public void InstallSoftware(string namaSoftware)
        {
            Console.WriteLine($"[LAPTOP] Menginstal {namaSoftware} pada laptop {Nama}...");
        }

        public override string Kategori()
        {
            return "Elektronik - Komputer/Laptop";
        }
    }

    public class HP : Elektronik
    {
        public HP(string nama, double harga, int garansiBulan) : base(nama, harga, garansiBulan) { }

        public void Telepon(string nomorTujuan)
        {
            Console.WriteLine($"[HP] Memanggil {nomorTujuan} dari HP {Nama}...");
        }

        public override string Kategori()
        {
            return "Elektronik - Smartphone/HP";
        }
    }


    public class Snack : Makanan
    {
        public Snack(string nama, double harga, DateTime tanggalKadaluarsa) : base(nama, harga, tanggalKadaluarsa) { }

        public void Makan()
        {
            Console.WriteLine($"[SNACK] Nyam nyam... sedang memakan {Nama}.");
        }

        public override string Kategori()
        {
            return "Makanan - Makanan Ringan";
        }
    }

    public class Minuman : Makanan
    {
        public Minuman(string nama, double harga, DateTime tanggalKadaluarsa) : base(nama, harga, tanggalKadaluarsa) { }

        public void Dinginkan()
        {
            Console.WriteLine($"[MINUMAN] Memasukkan {Nama} ke dalam kulkas agar dingin.");
        }

        public override string Kategori()
        {
            return "Makanan - Minuman";
        }
    }


    public class Toko
    {
        private List<Produk> daftarProduk = new List<Produk>();

        public void TambahProduk(Produk produk)
        {
            daftarProduk.Add(produk);
            Console.WriteLine($">> Berhasil menambahkan {produk.Nama} ke dalam Toko.");
        }

        public void DaftarProduk()
        {
            Console.WriteLine("");

            foreach (Produk p in daftarProduk)
            {
                p.InfoProduk();
                Console.WriteLine($"Kategori    : {p.Kategori()}");
                Console.WriteLine("               ");
            }
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Toko tokoSerbaAda = new Toko();

            Laptop laptopGaming = new Laptop("Asus ROG Strix", 25000000, 24);
            HP hpFlagship = new HP("Samsung Galaxy S24", 18000000, 12);
            Snack snackGaram = new Snack("Keripik Kentang Lays", 15000, new DateTime(2024, 12, 31));
            Minuman minumanSoda = new Minuman("Coca Cola 1 Liter", 12000, new DateTime(2025, 5, 20));

            tokoSerbaAda.TambahProduk(laptopGaming);
            tokoSerbaAda.TambahProduk(hpFlagship);
            tokoSerbaAda.TambahProduk(snackGaram);
            tokoSerbaAda.TambahProduk(minumanSoda);

            tokoSerbaAda.DaftarProduk();

            Console.WriteLine("\n PANGGILAN METHOD KHUSUS ");

            laptopGaming.CekGaransi();
            laptopGaming.InstallSoftware("Visual Studio 2022");

            hpFlagship.Telepon("081234567890");

            snackGaram.CekKadaluarsa();
            snackGaram.Makan();
            minumanSoda.Dinginkan();
        }
    }
}