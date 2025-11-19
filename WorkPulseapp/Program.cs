using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("==============================================");
        Console.WriteLine("             WORK PULSE SYSTEM");
        Console.WriteLine("  Sistem Audit & Kesejahteraan Karyawan ");
        Console.WriteLine("==============================================\n");

        double totalBonusGlobal = 0;

        while (true)
        {
            Console.Write("Masukkan nama karyawan (EXIT untuk keluar): ");
            string nama = Console.ReadLine();

            if (nama.ToUpper() == "EXIT")
            {
                Console.WriteLine("\nProgram selesai.");
                Console.WriteLine($"Total Bonus Global: Rp {totalBonusGlobal:N0}");
                break;
            }

            Console.Write("Pilih Posisi (1=Manajer, 2=Staf Senior, 3=Staf Junior, lainnya=Non-Struktural): ");

            int posisi = 0;
            string posStr = Console.ReadLine();

            if (posStr.ToUpper() == "EXIT")
            {
                Console.WriteLine("\nProgram selesai.");
                Console.WriteLine($"Total Bonus Global: Rp {totalBonusGlobal:N0}");
                break;
            }


            if (posStr == "lainnya")
            {
                posisi = 4;
            }
            else
            {
                posisi = int.Parse(posStr);
            }

            double tunjanganDasar;

            switch (posisi)
            {
                case 1:
                    tunjanganDasar = 500000;
                    break;
                case 2:
                    tunjanganDasar = 350000;
                    break;
                case 3:
                    tunjanganDasar = 200000;
                    break;
                default:
                    tunjanganDasar = 50000;
                    break;
            }

            Console.Write("Masukkan total jam lembur bulan ini: ");

            string jamStr = Console.ReadLine();

            if (jamStr.ToUpper() == "EXIT")
            {
                Console.WriteLine("\nProgram selesai.");
                Console.WriteLine($"Total Bonus Global: Rp {totalBonusGlobal:N0}");
                break;
            }

            double jamLembur = double.Parse(jamStr);

            double bonusTambahan = 0;

            if (jamLembur >= 40)
            {
                bonusTambahan = tunjanganDasar * 0.25;
            }
            else if (jamLembur >= 20)
            {
                bonusTambahan = tunjanganDasar * 0.15;
            }
            else if (jamLembur >= 1)
            {
                bonusTambahan = tunjanganDasar * 0.05;
            }
            else if (jamLembur == 0)
            {
                bonusTambahan = 0;
            }

            double totalBonusAkhir = tunjanganDasar + bonusTambahan;
            totalBonusGlobal += totalBonusAkhir;


            Console.WriteLine("\n----------------------------------------------");
            Console.WriteLine("               RANGKUMAN KARYAWAN");
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine($"Nama Karyawan     : {nama}");
            Console.WriteLine($"Tunjangan Dasar   : Rp {tunjanganDasar:N0}");
            Console.WriteLine($"Bonus Tambahan    : Rp {bonusTambahan:N0}");
            Console.WriteLine($"Total Bonus Akhir : Rp {totalBonusAkhir:N0}");

            if (totalBonusAkhir > 600000)
            {
                Console.WriteLine("Status            : KARYAWAN KINERJA PRIMA BULAN INI!");
            }
            else
            {
                Console.WriteLine("Status            : Kinerja Stabil.");
            }

            Console.WriteLine("----------------------------------------------");
            Console.WriteLine($"Akumulasi Bonus Global: Rp {totalBonusGlobal:N0}\n");
        }
    }
}
