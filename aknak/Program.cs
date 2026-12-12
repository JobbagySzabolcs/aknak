namespace aknak
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Akna semlegesítés");
            int oszlopok = 0;
            int sorok = 0;

            do
            {
                Console.Write("Oszlopok száma (5-70): ");
                oszlopok = Convert.ToInt32(Console.ReadLine());
            }
            while (oszlopok < 5 || oszlopok > 70);


            do
            {
                Console.Write("Sorok száma (5-20): ");
                sorok = Convert.ToInt32(Console.ReadLine());
            }
            while (sorok < 5 || sorok > 20);

            int mezok = oszlopok * sorok;
            int felsohatar = Convert.ToInt32(Math.Floor((mezok * 0.1))); // mezok szamanak 10%-a, lefele kerekitve

            int aknak = 0;
            do
            {
                Console.Write($"Aknák száma (1-{felsohatar}): ");
                aknak= Convert.ToInt32(Console.ReadLine());
            }
            while (aknak<1 || aknak>felsohatar);

            int[,] terkep = new int[sorok,oszlopok];

            Random veletlen = new Random();
            int db = 0;
            do
            {
                int sor = veletlen.Next(sorok);
                int oszlop = veletlen.Next(oszlopok);
                if (terkep[sor, oszlop] == 0)
                {
                    terkep[sor, oszlop] = 1;
                    db += 1;
                }
            }
            while (db!=aknak);
            


            for ( int s = 0; s < sorok; s++)
            {
                for (int o = 0; o < oszlopok; o++)
                {
                    Console.Write(terkep[s,o]);
                }
                Console.WriteLine();
            }
            
        }
    }
}
