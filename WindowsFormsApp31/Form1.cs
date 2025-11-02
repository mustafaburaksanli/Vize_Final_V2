using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp31
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnhesapla_Click(object sender, EventArgs e)
        {
            int vize = Convert.ToInt32(txtvize.Text), final=Convert.ToInt32(txtfinal.Text);
            double ortalama = (vize * 0.4) + (final * 0.6);
            if(ortalama<=100 && ortalama>=90)
            {
                lblsonuc.Text = Convert.ToString(ortalama);
                lblharfnot.Text = "AA";
                lbldurum.Text = "Pekiyi";
            }
            else if (ortalama <= 89 && ortalama >= 85)
            {
                lblsonuc.Text = Convert.ToString(ortalama);
                lblharfnot.Text = "BA";
                lbldurum.Text = "İyi-Pekiyi";
            }
            else if (ortalama <= 84 && ortalama >= 80)
            {
                lblsonuc.Text = Convert.ToString(ortalama);
                lblharfnot.Text = "BB";
                lbldurum.Text = "İyi";
            }
            else if (ortalama <= 79 && ortalama >= 70)
            {
                lblsonuc.Text = Convert.ToString(ortalama);
                lblharfnot.Text = "CB";
                lbldurum.Text = "Orta-İyi";
            }
            else if (ortalama <= 69 && ortalama >= 60)
            {
                lblsonuc.Text = Convert.ToString(ortalama);
                lblharfnot.Text = "CC";
                lbldurum.Text = "Orta";
            }
            else if (ortalama <= 59 && ortalama >= 55)
            {
                lblsonuc.Text = Convert.ToString(ortalama);
                lblharfnot.Text = "DC";
                lbldurum.Text = "Geçer-Orta";
            }
            else if (ortalama <= 54 && ortalama >= 50)
            {
                lblsonuc.Text = Convert.ToString(ortalama);
                lblharfnot.Text = "DD";
                lbldurum.Text = "Geçer";
            }
            else if (ortalama <= 49 && ortalama >= 40)
            {
                lblsonuc.Text = Convert.ToString(ortalama);
                lblharfnot.Text = "FD";
                lbldurum.Text = "Geçmez";
            }
            else if (ortalama <= 39 && ortalama >= 0)
            {
                lblsonuc.Text = Convert.ToString(ortalama);
                lblharfnot.Text = "FF";
                lbldurum.Text = "Geçmez";
            }
            else
            {
                MessageBox.Show("Hesaplanamadı");
            }




        }
    }
}
