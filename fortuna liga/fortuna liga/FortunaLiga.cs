using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fortuna_liga
{
    public partial class FortunaLiga : Form
    {
        public FortunaLiga()
        {
            InitializeComponent();
        }

        private void btnclickTymy(object sender, EventArgs e)
        {
            Tymy tymy = new Tymy();
            tymy.ShowDialog();

        }

        private void btnclickHraci(object sender, EventArgs e)
        {
            Hraci hraci = new Hraci();
            hraci.ShowDialog();
        }

        private void btnclickVysledky(object sender, EventArgs e)
        {
            Vysledky vysledky = new Vysledky();
            vysledky.ShowDialog();
        }
    }
}
