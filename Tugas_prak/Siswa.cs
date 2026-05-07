using System;

class Siswa : Orang
{
    public string kelas;

    public Siswa(string nama, int umur, string kelas) : base(nama, umur)
    {
        this.kelas = kelas;
    }

    public void Belajar()
    {
        Console.WriteLine(nama + " sedang belajar");
    }

    public override void Aktivitas()
    {
        Console.WriteLine(nama + " sedang belajar di kelas " + kelas);
    }
}