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
        }
    }
}
