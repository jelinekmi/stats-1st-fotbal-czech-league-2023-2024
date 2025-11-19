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
    public partial class PridatVysledek : Form
    {

        public Zapas Zapas { get; set; }
        public PridatVysledek()
        {
            InitializeComponent();
            comboBox1.DataSource = Enum.GetValues(typeof(Tym));
            comboBox2.DataSource = Enum.GetValues(typeof(Tym));
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
        }
        public static string GetTeamFullName(Tym tym)
        {
            switch (tym)
            {
                case Tym.Sparta:
                    return "AC Sparta Praha";
                case Tym.Slavia:
                    return "SK Slavia Praha";
                case Tym.Plzen:
                    return "FC Viktoria Plzeň";
                case Tym.Bohemians:
                    return "Bohemians 1905";
                case Tym.Slovacko:
                    return "1. FC Slovácko";
                case Tym.Olomouc:
                    return "SK Sigma Olomouc";
                case Tym.Liberec:
                    return "FC Slovan Liberec";
                case Tym.HradecKralove:
                    return "FC Hradec Králové";
                case Tym.MladaBoleslav:
                    return "FK Mladá Boleslav";
                case Tym.CeskeBudejovice:
                    return "SK Dynamo České Budějovice";
                case Tym.Jablonec:
                    return "FK Jablonec";
                case Tym.Ostrava:
                    return "FC Baník Ostrava";
                case Tym.Teplice:
                    return "FK Teplice";
                case Tym.Brno:
                    return "FC Zbrojovka Brno";
                case Tym.Pardubice:
                    return "FK Pardubice";
                case Tym.Zlin:
                    return "FC Trinity Zlín";
                default:
                    return "Unknown Tym";
            }
        }

        private void btnPridej(object sender, EventArgs e)
        {
            try
            {
                DateTime selectedDateTime = dateTimePicker1.Value;
                DateTime selectedDate = selectedDateTime.Date;
                TimeSpan selectedTime = selectedDateTime.TimeOfDay;
                Zapas = new Zapas(selectedDate.ToString("ddd, dd/MM/yyyy").Replace(".", "/"), selectedTime.ToString(@"hh\:mm"), GetTeamFullName((Tym)comboBox1.SelectedItem),
                    numericUpDown1.Value.ToString() + " : " + numericUpDown2.Value.ToString(), GetTeamFullName((Tym)comboBox2.SelectedItem));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnZrus(object sender, EventArgs e)
        {
            Close();
        }
    }
}
