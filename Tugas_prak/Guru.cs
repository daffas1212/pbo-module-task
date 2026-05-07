using System;

class Guru : Orang
{
    public string mataPelajaran;

    public Guru(string nama, int umur, string mataPelajaran) : base(nama, umur)
    {
        this.mataPelajaran = mataPelajaran;
    }

    public void Mengajar()
    {
        Console.WriteLine(nama + " sedang mengajar");
    }

    public override void Aktivitas()
    {
        Console.WriteLine(nama + " sedang mengajar " + mataPelajaran);
    }
}