using System;

class SiswaSMA : Siswa
{
    public SiswaSMA(string nama, int umur, string kelas) : base(nama, umur, kelas)
    {

    }

    public void UjianNasional()
    {
        Console.WriteLine(nama + " sedang mengikuti ujian nasional");
    }

    public override void Aktivitas()
    {
        Console.WriteLine(nama + " siswa SMA sedang belajar untuk ujian");
    }
}
