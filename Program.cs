using System;
using System.Collections.Generic;

namespace projekt
{
    internal class Program
    {
        static List<Automat> hry = new List<Automat>();
        static int penize = 1000;

        static void Main(string[] args)
        {
            int volba = 0;

            while (volba != 3)
            {
                Console.WriteLine("========== CASINO ==========");
                Console.WriteLine("Peníze: " + penize + " Kč");
                Console.WriteLine("1 - Kostky");
                Console.WriteLine("2 - Blackjack");
                Console.WriteLine("3 - Konec");

                int.TryParse(Console.ReadLine(), out volba);

                switch (volba)
                {
                    case 1:
                        HrátKostky();
                        break;

                    case 2:
                        HrátBlackjack();
                        break;

                    case 3:

                        break;
                    default:
                        Console.WriteLine("Neplatná volba!");
                        
                        
                        break;
                }
            }
        }

        static void HrátKostky()
        {
            Console.Clear();

            Console.WriteLine("Kolik chces kostek?");
            int.TryParse(Console.ReadLine(), out int pocetkostek);

            Console.WriteLine("Kolik maji mit hran?");
            int.TryParse(Console.ReadLine(), out int kolikhran);

            Console.WriteLine("Kolik tipujes?");
            int.TryParse(Console.ReadLine(), out int tip);

            Console.WriteLine("Kolik vsadis? (Mas " + penize + " Kc)");
            int.TryParse(Console.ReadLine(), out int sazka);

            if (pocetkostek < 1 || kolikhran < 2 || sazka < 1 || sazka > penize)
            {
                Console.WriteLine("Neplatné zadání!");
                return;
            }

            penize = penize - sazka;

            kostky hra = new kostky(pocetkostek, kolikhran, tip, sazka);
            hry.Add(hra);

            int vyhra = hra.spocitejvyhru();

            penize = penize + vyhra;

            Console.WriteLine("Výhra: " + vyhra + " Kč");

            Console.WriteLine();
            Console.ReadKey();
            Console.Clear();
        }

        static void HrátBlackjack()
        {
            Console.Clear();

            Console.WriteLine("Kolik chcete vsadit? (Mas " + penize + " Kc)");
            int.TryParse(Console.ReadLine(), out int sazka);

            if (sazka < 1 || sazka > penize)
            {
                Console.WriteLine("Neplatná sázka!");
                return;
            }

            penize = penize - sazka;

            Blackjack hra = new Blackjack(0, sazka);
            hry.Add(hra);

            int vyhra = hra.spocitejvyhru();

            penize = penize + vyhra;

            Console.WriteLine("Výhra: " + vyhra + " Kč");
            Console.WriteLine();
            Console.ReadKey();
            Console.Clear();
        }
    }
}