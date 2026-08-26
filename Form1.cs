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

namespace EsercizioKeyPress
{
    public struct InformazioniBottone
    {
        public string nome_bottone;
        public int pos_x;
        public int pos_y;
        public int largh;
        public int alt;
        public string colore_testo;
    }

    public partial class Form1 : Form
    {
        InformazioniBottone[] vet_dati;
        Button[] vet_bottoni;
        int n = 0;

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader("Obj.txt");

            string stringa_n = sr.ReadLine();
            n = int.Parse(stringa_n);

            vet_dati = new InformazioniBottone[n];
            vet_bottoni = new Button[n];

            for (int i = 0; i < n; i++)
            {
                string riga = sr.ReadLine();

                string[] suddiviso = riga.Split('|');

                vet_dati[i].nome_bottone = suddiviso[0];

                string[] coord = suddiviso[1].Split(';');
                vet_dati[i].pos_x = int.Parse(coord[0]);
                vet_dati[i].pos_y = int.Parse(coord[1]);

                string[] taglie = suddiviso[2].Split(';');
                vet_dati[i].largh = int.Parse(taglie[0]);
                vet_dati[i].alt = int.Parse(taglie[1]);

                vet_dati[i].colore_testo = suddiviso[3];
            }

            sr.Close();
        }

        private void btnCrea_Click(object sender, EventArgs e)
        {

            for (int i = 0; i < n; i++)
            {
                Button b = new Button();
                b.Name = vet_dati[i].nome_bottone;
                b.Text = vet_dati[i].nome_bottone;
                b.Left = vet_dati[i].pos_x;
                b.Top = vet_dati[i].pos_y;
                b.Width = vet_dati[i].largh;
                b.Height = vet_dati[i].alt;

                string col = vet_dati[i].colore_testo.ToLower().Trim();
                if (col == "red" || col == "rosso") b.BackColor = Color.Red;
                else if (col == "blue" || col == "blu") b.BackColor = Color.Blue;
                else if (col == "green" || col == "verde") b.BackColor = Color.Green;
                else b.BackColor = Color.Gray;

                b.Click += new EventHandler(ClickMioBottone);
                b.KeyPress += new KeyPressEventHandler(TastoPremutoMioBottone);

                this.Controls.Add(b);

                b.BringToFront();

                vet_bottoni[i] = b;
            }

            this.Refresh();
        }

        private void ClickMioBottone(object sender, EventArgs e)
        {
            Button premuto = (Button)sender;
            premuto.BackColor = Color.White;
        }

        private void TastoPremutoMioBottone(object sender, KeyPressEventArgs e)
        {
            Button inUso = (Button)sender;

            if (e.KeyChar == 'C')
            {
                inUso.Text = "";
            }
            else if (e.KeyChar == 'R')
            {
                inUso.ForeColor = Color.Red;
            }
            else
            {
                if (e.KeyChar >= 32)
                {
                    string car = e.KeyChar.ToString();
                    inUso.Text = inUso.Text + car;
                }
            }
        }

        private void lblColorami_Click(object sender, EventArgs e)
        {
            string input_utente = txtIndice.Text;
            int num = int.Parse(input_utente);

            int pos_vettore = num - 1;

            if (pos_vettore >= 0 && pos_vettore < n)
            {
                Button temporaneo = vet_bottoni[pos_vettore];

                if (temporaneo != null)
                {
                    lblColorami.BackColor = temporaneo.BackColor;
                }
            }
        }
    }
}