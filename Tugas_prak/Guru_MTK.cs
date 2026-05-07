using System;

class GuruMatematika : Guru
{
    public GuruMatematika(string nama, int umur, string mataPelajaran) : base(nama, umur, mataPelajaran)
    {

    }

    public void MengajarHitung()
    {
        Console.WriteLine(nama + " sedang mengajar hitung-hitungan");
    }

    public override void Aktivitas()
    {
        Console.WriteLine(nama + " guru matematika sedang mengajar");
    }
}