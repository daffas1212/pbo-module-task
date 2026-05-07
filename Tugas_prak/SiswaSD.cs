using System;

class SiswaSD : Siswa
{
    public SiswaSD(string nama, int umur, string kelas) : base(nama, umur, kelas)
    {

    }

    public void Main()
    {
        Console.WriteLine(nama + " sedang bermain");
    }

    public override void Aktivitas()
    {
        Console.WriteLine(nama + " siswa SD sedang belajar dan bermain");
    }
}