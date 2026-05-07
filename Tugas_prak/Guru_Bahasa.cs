using System;

class GuruBahasa : Guru
{
    public GuruBahasa(string nama, int umur, string mataPelajaran) : base(nama, umur, mataPelajaran)
    {

    }

    public void MengajarBahasa()
    {
        Console.WriteLine(nama + " sedang mengajar bahasa");
    }

    public override void Aktivitas()
    {
        Console.WriteLine(nama + " guru bahasa sedang mengajar");
    }
}