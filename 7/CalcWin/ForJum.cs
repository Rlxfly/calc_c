using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CalcMachine;

namespace CalcWin
{
    //Last kode
    public delegate void CreateEventHandler(string hasil);
    public partial class ForJum : Form
    {
        public ForJum()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Nilai A dan B harus diisi!", "Woi dungu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Silahkan Pilih operasi terlebih dahulu!", "Woi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var a = int.Parse(textBox1.Text);
            var b = int.Parse(textBox2.Text);
            var auto = new Calculator();

            int hasil = 0;

            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    hasil = auto.Penambahan(a, b); break;
                case 1:
                    hasil = auto.Pengurangan(a, b); break;
                case 2:
                    hasil = auto.Perkalian(a, b); break;
                case 3:
                    if (b == 0)
                    {
                        MessageBox.Show("Pembagian dengan nol tidak bisa!", ":(", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    hasil = Calculator.Pembagian(a, b); break;
                case 4:
                    hasil = auto.Pangkat(a, b); break;
                case 5:
                    hasil = Calculator.Modulo(a, b); break;



            }
        }
    }
}
