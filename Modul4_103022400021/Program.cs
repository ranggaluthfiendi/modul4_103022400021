class KodePaket
{
    String[] namaPaket = {"Basic", "Standard", "Premium", "Unlimited", "Gaming", "Streaming"};

    String[] kodePaket = {"P201", "P202", "P203", "P204", "P205", "P206"};
    public String GetKodePaket(string namaPaket)
    {
        for (int i = 0; i < this.namaPaket.Length; i++)
        {
            if (this.namaPaket[i] == namaPaket)
            {
                return kodePaket[i];
            }
        }
        return null;
    }
}

class Program
{
    static void Main(string[] args)
    {
        KodePaket kodePaket = new KodePaket();
        Console.WriteLine("Masukkan nama paket: ");
        string namaPaket = Console.ReadLine();
        string kode = kodePaket.GetKodePaket(namaPaket);
        if (kode != null)
        {
            Console.WriteLine($"Kode paket untuk {namaPaket} adalah {kode}");
        }
        else
        {
            Console.WriteLine($"Nama paket {namaPaket} tidak ditemukan.");
        }
    }
}