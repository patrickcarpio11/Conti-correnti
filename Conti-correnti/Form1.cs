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

        private void button1_Click(object sender, EventArgs e)
        {
            string[] nome = new string [] { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna" , "Zeri Giulio" , "Botti Maria" };
            int[] numero = new int[] { 11264, 99780, 00342, 03419, 34562, 09887, 02341 };
            int[] saldo = new int[] { 11534, -2345, 3451, 127, 45673, -13, 3452 };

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
    }
}
