using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Conti_correnti
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string[] nome = new string[] { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
        string[] numero = new string[] { "11264", " 99780", " 00342", "03419", "34562", "09887", "02341" };
        int[] saldo = new int[] { 11534, -2345, 3451, 127, 45673, -13, 3452 };

        public struct Cliente
        {
            public string nome;
            public string numero;
            public int saldo;
        }
        Cliente c;

        Cliente[] clienti = new Cliente[10];
        int k=0; // indice arr clienti
    


        private void button1_Click(object sender, EventArgs e)
        {
            lst_n1.Items.Clear();
           

            for (int i = 0; i < nome.Length; i++)
            {
                lst_n1.Items.Add(nome[i]);
            }
         
            lst_n2.Items.Clear();

            for (int i = 0; i < numero.Length; i++)
            {
                lst_n2.Items.Add(numero[i]);
            }
            
            lst_n3.Items.Clear();

            for (int i = 0; i < saldo.Length; i++)
            {
                lst_n3.Items.Add(saldo[i]);
            }
        }
        internal static class Program
        {
            [STAThread]
            static void Main()
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Form1());
            }
        }

        private void btn_invio2_Click(object sender, EventArgs e)
        {
            if (txt_n1.TextLength>0) 
            {
                String nConto = Convert.ToString(txt_n1.Text);
                bool trovato = false;

                for (int i = 0; i < numero.Length; i++)
                {
                    if (numero[i] == nConto)
                    {
                        lbl_risultato1.Text = (nome[i] + "\n " + saldo[i]);
                        trovato = true;
                    }
                }
                if (trovato == false)
                {
                    MessageBox.Show("Numero di conto inesistente");
                }
            }
            else 
            {
                MessageBox.Show("Numero di conto inesistente");
            }
            
         
        }
        private void btn_invio3_Click(object sender, EventArgs e)
        {
            if (txt_n2.TextLength > 0)
            {
                string nCognome = txt_n2.Text;
                bool trovato = false;

                for (int i = 0; i < nome.Length; i++)
                {
                    if (nome[i] == nCognome)
                    {
                        lbl_risultato2.Text = (numero[i] + "\n " + saldo[i]);
                        trovato = true;
                    }
                }
                if (trovato == false)
                {
                    MessageBox.Show("Numero di conto inesistente");
                }
            }
            else
            {
                MessageBox.Show("Numero di conto inesistente");
            }
            

        }

        private void btn_invio4_Click(object sender, EventArgs e)
        {
            string nomi="";

            for (int i = 0; i < nome.Length; i++)
            {
                if (saldo[i] < 0)
                {            
                        nomi=nomi + nome[i]+ "\n";                
                }
            }
            lbl_risultato3.Text = nomi;
        }

        private void btn_invio5_Click(object sender, EventArgs e)
        {
            string nCognome="";
            int massimo=0;
            for (int i = 0; i < nome.Length; i++)
            {
                if (i == 0)
                {
                    massimo = saldo[i] ;
                    nCognome = nome[i];
                }else if (saldo[i]>massimo)
                {
                    massimo = saldo[i];
                    nCognome= nome[i];
                }
            }
            lbl_risultato4.Text = nCognome + "\n" + Convert.ToString(massimo);
        }
        private void btn_invio6_Click(object sender, EventArgs e)
        {

            int media, somma = 0;
            for (int i = 0; i < saldo.Length; i++)
            {
                somma = somma + saldo[i];
            }
            media = somma / saldo.Length;
            lbl_risultato5.Text =Convert.ToString(media);
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_mod1.Text)|| string.IsNullOrEmpty(txt_pos.Text))
            {
                MessageBox.Show("Inserisci tutti i dati");
            }
            else
            {
                int posizione = Convert.ToInt32(txt_pos.Text);
                string nomenuovo = txt_mod1.Text;

                nome[posizione]=nomenuovo;  
            }

          

        }

        private void btn_invio9_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_mod2.Text) || string.IsNullOrEmpty(txt_pos2.Text))
            {
                MessageBox.Show("Inserisci tutti i dati");
            }
            else
            {
                int posizione = Convert.ToInt32(txt_pos2.Text), Nnuovo = Convert.ToInt32(txt_mod2.Text); ;
                

                numero[posizione] = Convert.ToString(Nnuovo);
            }
        }

        private void btn_invio10_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_mod3.Text) || string.IsNullOrEmpty(txt_pos3.Text))
            {
                MessageBox.Show("Inserisci tutti i dati");
            }
            else
            {
                int posizione = Convert.ToInt32(txt_pos3.Text), saldonuovo = Convert.ToInt32(txt_mod3.Text); ;


                saldo[posizione] = saldonuovo;
            }
        }
        private void button1_Click_2(object sender, EventArgs e)
        {
            
            c.nome = textBox1.Text;
            c.numero = "1";
            c.saldo = 19943;
            clienti[k] = c;
            k++;
           


           
        }
    }
}
