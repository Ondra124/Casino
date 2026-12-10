using System;

namespace projekt
{
    internal class Blackjack : Automat
    {
        public int hodnotakaret { get; set; }
        public int pocetpenez { get; set; }

        public Blackjack(int hodnotakaret, int pocetpenez)
            : base("Blackjack", 700, 8)
        {
            this.hodnotakaret = hodnotakaret;
            this.pocetpenez = pocetpenez;
        }

        public override int spocitejvyhru()
        {
            Random random = new Random();

            int hrac = random.Next(1, 12) + random.Next(1, 12);
            int dealer = random.Next(1, 12) + random.Next(1, 12);

            Console.WriteLine("========== BLACKJACK ==========");
            Console.WriteLine("Tvoje hodnota: " + hrac);
            Console.WriteLine("Dealerova karta: " + dealer);

            while (hrac < 21)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Lízat");
                Console.WriteLine("2 - Stát");

                int volba;

                if (!int.TryParse(Console.ReadLine(), out volba))
                {
                    Console.WriteLine("Neplatná volba!");
                    continue;
                }

                if (volba == 1)
                {
                    int karta = random.Next(1, 12);
                    hrac = hrac + karta;

                    Console.WriteLine("Dostal jsi: " + karta);
                    Console.WriteLine();
                    Console.WriteLine("Tvoje hodnota: " + hrac);
                }
                else if (volba == 2)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Neplatná volba!");
                }
            }

            if (hrac > 21)
            {
                Console.WriteLine("Prohral si");
                return 0;
            }

            while (dealer < 17)
            {
                dealer += random.Next(1, 12);
            }

            Console.WriteLine();
            Console.WriteLine("Tvoje hodnota: " + hrac);
            Console.WriteLine("Dealerova hodnota: " + dealer);

            if (dealer > 21 || hrac > dealer)
            {
                Console.WriteLine("Vyhrál si");
                return pocetpenez * 2;
            }
            else if (hrac == dealer)
            {
                Console.WriteLine("Remiza");
                return pocetpenez;
            }
            else
            {
                Console.WriteLine("Prohral si");
                return 0;
            }
        }
    }
}