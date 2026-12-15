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

            
            int osszesloves = 0;
            int talalatok = 0;
            do
            {
                int lovesOszlop = 0;
                while (true)
                {
                    Console.Write($"Lövés oszlopa (1-{oszlopok}): ");
                    string x = Console.ReadLine();
                    if (x == "exit")
                    {
                        Console.WriteLine("Kilépett a játékból.");
                        return;

                    }
                    if (x == "map")
                    {
                        for (int s = 0; s < sorok; s++)
                        {
                            for (int o = 0; o < oszlopok; o++)
                            {
                                if (terkep[s, o] == 0 || terkep[s, o] == 1)
                                {
                                    Console.Write(".");
                                }
                                if (terkep[s, o] == 2)
                                {
                                    Console.Write("X");
                                }
                                if (terkep[s, o] == 3)
                                {
                                    Console.Write("o");
                                }
                            }
                            Console.WriteLine();

                        }
                        continue;
                    }
                    lovesOszlop = Convert.ToInt32(x);
                    if (lovesOszlop >= 1 && lovesOszlop <= oszlopok)
                    {
                        lovesOszlop--;
                        break;
                    }
                }

                int lovesSora = 0;
                while (true)
                {
                    Console.Write($"Lövés sora (1-{sorok}): ");
                    string x = Console.ReadLine();
                    if (x == "exit")
                    {
                        Console.WriteLine("Kilépett a játékból.");
                        return;
                    }
                    if (x == "map")
                    {

                        for (int s = 0; s < sorok; s++)
                        {
                            for (int o = 0; o < oszlopok; o++)
                            {
                                if (terkep[s,o]==0 || terkep[s, o] == 1)
                                {
                                    Console.Write(".");
                                }
                                if (terkep[s, o] == 2)
                                {
                                    Console.Write("X");
                                }
                                if (terkep[s, o] == 3)
                                {
                                    Console.Write("o");
                                }
                            }
                            Console.WriteLine();

                        }
                        continue;
                    }
                    lovesSora = Convert.ToInt32(x);
                    if ( lovesSora >= 1 && lovesSora <= sorok)
                    {
                        lovesSora--;
                        break;
                    }
                    
                }
                osszesloves++;
                int mezo = terkep[lovesSora, lovesOszlop];
                if (mezo == 0)
                {
                    Console.WriteLine("Nem talált");
                    terkep[lovesSora, lovesOszlop] = 3;
                    //Észak
                    if (lovesSora - 1 >= 0)
                    {
                        if (terkep[lovesSora - 1, lovesOszlop] == 1)
                        {
                            Console.WriteLine("Akna északra");
                        }
                    }
                    //Dél
                    if (lovesSora + 1 < sorok)
                    {
                        if (terkep[lovesSora + 1, lovesOszlop] == 1)
                        {
                            Console.WriteLine("Akna délre");
                        }
                    }
                    //Nyugat
                    if (lovesOszlop - 1 >= 0)
                    {
                        if (terkep[lovesSora, lovesOszlop-1] == 1)
                        {
                            Console.WriteLine("Akna nyugatra");
                        }
                    }
                    //Kelet
                    if ( lovesOszlop+1 < oszlopok)
                    {
                        if (terkep[lovesSora,lovesOszlop+1]  == 1)
                        {
                            Console.WriteLine("Akna keletre");
                        }
                    }
                    //Észak-Nyugat
                    if (lovesSora-1>=0 && lovesOszlop - 1 >= 0)
                    {
                        if(terkep[lovesSora-1, lovesOszlop - 1] == 1)
                        {
                            Console.WriteLine("Akna Északnyugatra");
                        }
                    }
                    //Észak-Kelet
                    if(lovesSora - 1 >= 0 && lovesOszlop + 1 < oszlopok)
                    {
                        if (terkep[lovesSora - 1, lovesOszlop + 1] == 1)
                        {
                            Console.WriteLine("Akna Északkeletre");
                        }
                    }
                    //Dél-Nyugat
                    if(lovesSora + 1 < sorok && lovesOszlop - 1 >= 0)
                    {
                        if (terkep[lovesSora + 1, lovesOszlop-1] == 1)
                        {
                            Console.WriteLine("Akna Délnyugatra");
                        }
                    }
                    //Dél-Kelet
                    if(lovesSora + 1 < sorok && lovesOszlop + 1 <oszlopok)
                    {
                        if (terkep[lovesSora + 1, lovesOszlop + 1] == 1)
                        {
                            Console.WriteLine("Akna Délkeletre");
                        }
                    }
                }
                else if (mezo == 1)
                {
                    Console.WriteLine("Találat! Az akna semlegesítve.");
                    terkep[lovesSora, lovesOszlop] = 2;
                    talalatok++;
                }
                else if(mezo== 2)
                {
                    Console.WriteLine("Ezt az aknát már eltalálta!");

                }
                else if (mezo == 3)
                {
                    Console.WriteLine("Nem talált. Már lőtt ide");
                }
            }
            while (talalatok!=aknak);
            Console.WriteLine("Győzelem");



        }
    }
}
