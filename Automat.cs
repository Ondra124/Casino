using System;

namespace projekt
{
    internal class Automat
    {
        public string Typ { get; set; }
        public int MoznaVyhra { get; set; }
        public int SanceNaJackpot { get; set; }

        public Automat(string typ, int moznaVyhra, int sanceNaJackpot)
        {
            Typ = typ;
            MoznaVyhra = moznaVyhra;
            SanceNaJackpot = sanceNaJackpot;
        }

        public virtual int spocitejvyhru()
        {
            return 0;
        }
    }
}