using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

namespace Projekt
{
    
    internal class Program
    {
        //1
        public static int Szamker()
        {
            int max = 100;
            int min = 15;
            while (true)
            {
                Console.WriteLine("Hány zsetonja van?");
                int zseton = Convert.ToInt32(Console.ReadLine());
                if ((zseton >= min) && (zseton <= max))
                {
                    Console.WriteLine($"Rendben, {zseton} zsetonod van");
                    return zseton;
                }
                else
                {
                    Console.WriteLine("Rossz szám!");

                }
            }
        }
        /*public static int valaszt()
        {
            Console.WriteLine("1 - Én választok 2 - Sorsolj 3 - Új elem 0-kilépés");
            while (true)
            {
                int beker = Convert.ToInt32(Console.ReadLine());
                if ((beker <= 3) && (beker >= 0))
                {
                    switch (beker) {
                        case 1:
                            Console.WriteLine();
                    }
            }
        }*/
        //2
        string valaszgep = "";
        static int Menetek(string valaszgep,int zseton)
        {
            
        }




        static void Main(string[] args)
        {
            int szam = Szamker();
            int menet = Menetek();
        }
    }
}
