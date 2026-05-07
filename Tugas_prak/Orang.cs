using System;

class Orang
{
    public string nama;
    public int umur;

    public Orang(string nama, int umur)
    {
        this.nama = nama;
        this.umur = umur;
    }

    public virtual void Aktivitas()
    {
        Console.WriteLine(nama + " sedang beraktivitas");
    }

    public void InfoOrang()
    {
        Console.WriteLine("Nama : " + nama);
        Console.WriteLine("Umur : " + umur);
    }
}