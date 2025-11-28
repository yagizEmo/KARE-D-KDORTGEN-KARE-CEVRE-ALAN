using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace daire_alan_cevre
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnKareHesapla_Click(object sender, EventArgs e)
        {

            if (txtKareKenar.Text == "")
            {
                MessageBox.Show("lütfen bir sayı giriniz");
            }
            else
            {
                int kenar = Convert.ToInt32(txtKareKenar.Text);
                int alan = kenar * kenar;
                int cevre = kenar * 4;
                txtKareAlan.Text = alan.ToString();
                txtKareCevre.Text = cevre.ToString();
            }
        }

        private void txtKareKenar_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnDikHesapla_Click(object sender, EventArgs e)
        {
            if (txtUzun.Text == "" || txtKisa.Text == "" )
            {
                MessageBox.Show("lütfen bir sayı giriniz");
            }
            else
            {


                int uzun = Convert.ToInt16(txtUzun.Text);
                int kisa = Convert.ToInt16(txtKisa.Text);
                int alan1 = uzun * kisa;
                int cevre1 = uzun + kisa + uzun + kisa;
                txtDikAlan.Text = alan1.ToString();
                txtDikCevre.Text = cevre1.ToString();
            }
        }

        private void txtUzun_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtKisa_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
