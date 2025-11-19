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
    public partial class Tymy : Form

    {
        public class Tym
        {
            public string Nazev { get; set; }
            public string Stadion { get; set; }
        }
        public Tymy()
        {
            InitializeComponent();
        }

        private void Tymy_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void btnZpet(object sender, EventArgs e)
        {
            Close();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
