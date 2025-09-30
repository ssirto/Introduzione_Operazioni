using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Operazioni
{
    public partial class Form1 : Form
    {
        private static Int32 somma(Int16 a, Int16 b)
        {
            Int32 somma = a;
            for (int i = 0; i < b; i++)
                somma++;
            return somma;

         // return a + b;
        }

        private static Int32 differenza(Int16 a, Int16 b)
        {
            Int32 differenza = a;
            for (int i = b; i > 0; i--)
                differenza--;
            return differenza;

         // return a - b;
        }

        private static Int32 prodotto(Int16 a, Int16 b)
        {
            Int32 risultato = 0;
            Int32 i = b;
            while (i > 0)
            {
                risultato += a;
                i--;
            }
            return risultato;

         // return a * b;
        }

        private static Int32 divisione(Int16 a, Int16 b, out Int32 resto)
        {
            if (b == 0)
                MessageBox.Show("Divisione per zero non consentita.");

            Int32 quoziente = 0;
            resto = a;

            do
            {
                if (resto < b)
                    break;

                resto -= b;
                quoziente++;
            } while (resto >= b);

            resto = a % b;

            return quoziente;

         // return a / b, resto = a % b;
        }




        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtOp1.Text == "")
                MessageBox.Show("Inserisci il primo valore.");

            try
            {
                Int16 op1 = Convert.ToInt16(txtOp1.Text);
                // MessageBox.Show(op1.ToString());
                Int16 op2 = Convert.ToInt16(numOp2.Value);

                Int32 risultato = somma(op1, op2);
                MessageBox.Show("Somma: " + risultato.ToString());
            }
            catch (Exception eccezione)
            {
                // MessageBox.Show(eccezione.ToString());
                MessageBox.Show("Inserisci un valore intero " +
                                "compreso tra -32768 e +32767");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtOp1.Text == "")
                MessageBox.Show("Inserisci il primo valore.");

            try
            {
                Int16 op1 = Convert.ToInt16(txtOp1.Text);
                Int16 op2 = Convert.ToInt16(numOp2.Value);

                Int32 risultato = differenza(op1, op2);
                MessageBox.Show("Differenza" + risultato.ToString());
            }
            catch (Exception eccezione)
            {
                // MessageBox.Show(eccezione.ToString());
                MessageBox.Show("Inserisci un valore intero " +
                                "compreso tra -32768 e +32767");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (txtOp1.Text == "")
                MessageBox.Show("Inserisci il primo valore.");

            try
            {
                Int16 op1 = Convert.ToInt16(txtOp1.Text);
                Int16 op2 = Convert.ToInt16(numOp2.Value);

                Int32 risultato = prodotto(op1, op2);
                MessageBox.Show("Prodotto: " + risultato.ToString());
            }
            catch (Exception eccezione)
            {
                // MessageBox.Show(eccezione.ToString());
                MessageBox.Show("Inserisci un valore intero " +
                                "compreso tra -32768 e +32767");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (txtOp1.Text == "")
                MessageBox.Show("Inserisci il primo valore.");

            try
            {
                Int16 op1 = Convert.ToInt16(txtOp1.Text);
                Int16 op2 = Convert.ToInt16(numOp2.Value);

                Int32 risultato = divisione(op1, op2, out Int32 resto);
                MessageBox.Show("Quoziente: " + risultato.ToString() + "\nResto: " + resto);
            }
            catch (Exception eccezione)
            {
                // MessageBox.Show(eccezione.ToString());
                MessageBox.Show("Divisione per zero non consentita.");
            }
        }
    }
}
