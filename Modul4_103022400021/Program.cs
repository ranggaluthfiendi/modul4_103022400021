class KodePaket
{
    String[] namaPaket = {"Basic", "Standard", "Premium", "Unlimited", "Gaming", "Streaming"};

    String[] kodePaket = {"P201", "P202", "P203", "P204", "P205", "P206"};
    public String GetKodePaket(string namaPaket)
    {
        for (int i = 0; i < this.namaPaket.Length; i++)
        {
            if (this.namaPaket[i].ToLower() == namaPaket.ToLower())
            {
                return kodePaket[i];
            }
        }
        return null;
    }
}

class MesinKopi
{
    public enum State
    {
        OFF,
        STANDBY,
        BREWING,
        MAINTENANCE
    }

    private State currentState = State.OFF;

    public void PowerOn()
    {
        if (currentState == State.OFF)
        {
            currentState = State.STANDBY;
            Console.WriteLine("Mesin kopi menyala. Status: STANDBY");
        }
        else
        {
            Console.WriteLine("Mesin kopi sudah menyala.");
        }
    }

    public void PowerOff()
    {
        if (currentState == State.STANDBY)
        {
            currentState= State.OFF;
        }
        else
        {
            Console.WriteLine("Mesin kopi sudah mati.");
        }
    }

    public void StartBrewing()
    {
        if (currentState == State.STANDBY)
        {
            currentState = State.BREWING;
            Console.WriteLine("Mesin kopi sedang menyeduh. Status: BREWING");
        }
        else
        {
            Console.WriteLine("Mesin kopi tidak bisa menyeduh. Pastikan mesin dalam keadaan STANDBY.");
        }
    }

    public void StopBrewing()
    {
        if (currentState == State.BREWING)
        {
            currentState = State.STANDBY;
            Console.WriteLine("Penyeduhan selesai. Status: STANDBY");
        }
        else
        {
            Console.WriteLine("Mesin kopi tidak sedang menyeduh.");
        }
    }

    public void startMaintenance()
    {
        if (currentState == State.STANDBY)
        {
            currentState = State.MAINTENANCE;
            Console.WriteLine("Mesin kopi dalam mode perawatan. Status: MAINTENANCE");
        }
        else
        {
            Console.WriteLine("Mesin kopi tidak bisa masuk mode perawatan. Pastikan mesin dalam keadaan STANDBY.");
        }
    }

    public void finishMaintenance()
    {
        if (currentState == State.MAINTENANCE)
        {
            currentState = State.STANDBY;
            Console.WriteLine("Perawatan selesai. Status: STANDBY");
        }
        else
        {
            Console.WriteLine("Mesin kopi tidak dalam mode perawatan.");
        }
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

        MesinKopi mesinKopi = new MesinKopi();

        mesinKopi.PowerOn();
        mesinKopi.StartBrewing();
        mesinKopi.StopBrewing();
        mesinKopi.startMaintenance();
        mesinKopi.finishMaintenance();
        mesinKopi.PowerOff();
    }
}