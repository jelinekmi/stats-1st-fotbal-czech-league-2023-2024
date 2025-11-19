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
using static fortuna_liga.Tymy;
using static fortuna_liga.Vysledky;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace fortuna_liga
{
    public partial class Vysledky : Form
    {
        List<Zapas> zapasy = new List<Zapas>();

        public Vysledky()
        {
            InitializeComponent();
            NacistDataDoDataGridView();
        }

        public List<Zapas> NacistCSV(string filePath)
        {
            zapasy = new List<Zapas>();

            using (var reader = new StreamReader(filePath))
            {

                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    var values = line.Split(';');



                    zapasy.Add(new Zapas
                    {
                        DatumZapasu = values[0],
                        CasZapasu = values[1],
                        Domaci = values[2],
                        Vysledek = values[3],
                        Hoste = values[4]
                    });



                }
            }

            return zapasy;
        }

        private void NacistDataDoDataGridView()
        {
            string csvFilePath = @"vysledky.csv";

            var zapasy = NacistCSV(csvFilePath);
            int pocet = 0;
            int kolo = 1;

            dataGridView1.ColumnCount = 5;
            dataGridView1.Columns[0].Name = "Datum";
            dataGridView1.Columns[1].Name = "Čas";
            dataGridView1.Columns[2].Name = "Domácí";
            dataGridView1.Columns[3].Name = "Výsledek";
            dataGridView1.Columns[4].Name = "Hosté";

            foreach (var zapas in zapasy)
            {
                if (pocet != 0 && pocet % 9 != 0)
                {
                    dataGridView1.Rows.Add(zapas.DatumZapasu, zapas.CasZapasu, zapas.Domaci, zapas.Vysledek, zapas.Hoste);
                }
                else
                {
                    dataGridView1.Rows.Add($"{kolo}.kolo", "", "", "", "");
                    kolo++;
                }

                pocet++;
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


        private void btnAdd(object sender, EventArgs e)
        {
            PridatVysledek dialog = new PridatVysledek();
            if (dialog.ShowDialog() == DialogResult.OK && dialog.Zapas != null)
            {
                Zapas zapas = dialog.Zapas;
                zapasy.Add(zapas);
                dataGridView1.Rows.Add(zapas.DatumZapasu, zapas.CasZapasu, zapas.Domaci, zapas.Vysledek, zapas.Hoste);


            }
        }
    }
}
