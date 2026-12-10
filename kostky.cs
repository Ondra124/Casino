using System;

namespace projekt
{
    internal class kostky : Automat
    {
        public int pocetkostek { get; set; }
        public int kolikhran { get; set; }
        public int tip { get; set; }
        public int pocetpenez { get; set; }

        public kostky(int pocetkostek, int kolikhran, int tip, int pocetpenez)
            : base("Kostky", 1000, 5)
        {
            this.pocetkostek = pocetkostek;
            this.kolikhran = kolikhran;
            this.tip = tip;
            this.pocetpenez = pocetpenez;
        }

        public override int spocitejvyhru()
        {
            Random random = new Random();
            int vysledek = 0;

            for (int i = 0; i < pocetkostek; i++)
            {
                vysledek = vysledek + random.Next(1, kolikhran + 1);
            }

            Console.WriteLine("Padlo číslo: " + vysledek);

            if (vysledek == tip)
            {
                return pocetpenez * pocetkostek;
            }

            return 0;
        }
    }
}
