using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fortuna_liga
{
    public class Hrac

    {
        public string Jmeno { get; set; }
        public ZkratkyTymu Zkratka { get; set; }
        public Pozice Pozice { get; set; }
        public int PocetZapasu { get; set; }
        public int PocetGolu { get; set; }

        public Hrac()
        {
        }

        public Hrac(string jmeno, ZkratkyTymu zkratka, Pozice pozice, int pocetZapasu, int pocetGolu)
        {
            Jmeno = jmeno;
            Zkratka = zkratka;
            Pozice = pozice;
            PocetZapasu = pocetZapasu;
            PocetGolu = pocetGolu;
        }
    }

}
