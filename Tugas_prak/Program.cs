using System;


class Program
{
    static void Main(string[] args)
    {
        Sekolah sekolah = new Sekolah();

        SiswaSD siswaSD = new SiswaSD("Fateh", 10, "5 SD");
        SiswaSMA siswaSMA = new SiswaSMA("Sanz", 18, "12 SMA");

        GuruMatematika guruMatematika = new GuruMatematika("Pak Adhik", 40, "Matematika");
        GuruBahasa guruBahasa = new GuruBahasa("Bu Suci", 35, "Bahasa Indonesia");

        sekolah.TambahOrang(siswaSD);
        sekolah.TambahOrang(siswaSMA);
        sekolah.TambahOrang(guruMatematika);
        sekolah.TambahOrang(guruBahasa);

        Console.WriteLine("DAFTAR ORANG");

        sekolah.DaftarOrang();

        Console.WriteLine("POLYMORPHISM");

        Orang orang = new SiswaSD("Rina", 11, "6 SD");
        orang.Aktivitas();

        Console.WriteLine();

        Console.WriteLine("METHOD KHUSUS");

        siswaSD.Main();
        siswaSMA.UjianNasional();

        guruMatematika.MengajarHitung();
        guruBahasa.MengajarBahasa();

        Console.ReadLine();
    }
}