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
    public partial class PridejHrace : Form
    {
        public Hrac Hrac { get; set; }
        public PridejHrace()
        {
            InitializeComponent();
            comboBox1.DataSource = Enum.GetValues(typeof(ZkratkyTymu));
            comboBox2.DataSource = Enum.GetValues(typeof(Pozice));
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
        }

        private void btnZpet(object sender, EventArgs e)
        {
            Close();
        }

        private void btnPridej(object sender, EventArgs e)
        {
            try
            {

                Hrac = new Hrac(textBox1.Text, (ZkratkyTymu)comboBox1.SelectedItem, (Pozice)comboBox2.SelectedItem,
                    (int)numericUpDown1.Value, (int)numericUpDown2.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
