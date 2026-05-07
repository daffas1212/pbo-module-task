using System;

class Sekolah
{
    public List<Orang> daftarOrang = new List<Orang>();

    public void TambahOrang(Orang orang)
    {
        daftarOrang.Add(orang);
    }

    public void DaftarOrang()
    {
        foreach (Orang orang in daftarOrang)
        {
            orang.InfoOrang();
            orang.Aktivitas();

            Console.WriteLine();
        }
    }
}