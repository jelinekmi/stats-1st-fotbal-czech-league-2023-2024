using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fortuna_liga
{
    public partial class Hraci : Form

    {
        List<Hrac> hraci = new List<Hrac>();
        public Hraci()
        {
            InitializeComponent();
            NacistDataDoDataGridView();
        }

        public List<Hrac> NacistCSV(string filePath)
        {
            hraci = new List<Hrac>();

            using (var reader = new StreamReader(filePath))
            {
                int pocet = 0;
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    var values = line.Split(';');


                    if (pocet > 0)
                    {
                        hraci.Add(new Hrac
                        {
                            Jmeno = values[0],
                            Zkratka = (ZkratkyTymu)Enum.Parse(typeof(ZkratkyTymu), values[1]),
                            Pozice = (Pozice)Enum.Parse(typeof(Pozice), values[2]),
                            PocetZapasu = int.Parse(values[3]),
                            PocetGolu = int.Parse(values[4])
                        });
                    }
                    pocet++;

                }
            }

            return hraci;
        }

        private void NacistDataDoDataGridView()
        {
            string csvFilePath = @"hraci.csv";

            var hraci = NacistCSV(csvFilePath);


            dataGridView1.ColumnCount = 5;
            dataGridView1.Columns[0].Name = "Jméno";
            dataGridView1.Columns[1].Name = "Tým";
            dataGridView1.Columns[2].Name = "Pozice";
            dataGridView1.Columns[3].Name = "Počet Zápasů";
            dataGridView1.Columns[4].Name = "Počet gólů";

            foreach (var hrac in hraci)
            {

                dataGridView1.Rows.Add(hrac.Jmeno, hrac.Zkratka, hrac.Pozice, hrac.PocetZapasu, hrac.PocetGolu);

            }
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void btnZpet(object sender, EventArgs e)
        {
            Close();
        }

        private void btnPridej(object sender, EventArgs e)
        {
            PridejHrace dialog = new PridejHrace();
            if (dialog.ShowDialog() == DialogResult.OK && dialog.Hrac != null)
            {
                Hrac hrac = dialog.Hrac;
                hraci.Add(hrac);
                dataGridView1.Rows.Add(hrac.Jmeno, hrac.Zkratka, hrac.Pozice, hrac.PocetZapasu, hrac.PocetGolu);
                dataGridView1.Sort(dataGridView1.Columns["Počet gólů"], System.ComponentModel.ListSortDirection.Descending);

            }
        }
    }
}
