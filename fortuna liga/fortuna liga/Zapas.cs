using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fortuna_liga
{

    public class Zapas
    {
        public string DatumZapasu { get; set; }
        public string CasZapasu { get; set; }
        public string Domaci { get; set; }
        public string Vysledek { get; set; }
        public string Hoste { get; set; }

        public Zapas()
        {
        }

        public Zapas(string datumZapasu, string casZapasu, string domaci, string vysledek, string hoste)
        {
            DatumZapasu = datumZapasu;
            CasZapasu = casZapasu;
            Domaci = domaci;
            Vysledek = vysledek;
            Hoste = hoste;
        }
    }

}
