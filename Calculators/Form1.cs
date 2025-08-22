using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculators
{
    public partial class Form1 : Form
    {
        public int a, b, c;

        private void btnSub_Click(object sender, EventArgs e)
        {
            a=Convert.ToInt32(txtFirstNum.Text);
            b=Convert.ToInt32(txtSecondNUm.Text);
            c = a - b;
            txtResult.Text = c.ToString();
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            a = Convert.ToInt32(txtFirstNum.Text);
            b=Convert .ToInt32(txtSecondNUm.Text);
            c = a * b;
            txtResult.Text = c.ToString();
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            a= Convert.ToInt32(txtFirstNum.Text);
            b=Convert.ToInt32(txtSecondNUm.Text) ;
            c = a / b;
            txtResult.Text = c.ToString();
        }

        private void btnMod_Click(object sender, EventArgs e)
        {
            a=Convert.ToInt32(txtFirstNum.Text);
            b=Convert.ToInt32 (txtSecondNUm.Text);
            c = a % b;
            txtResult.Text = c.ToString();


        }

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            a=Convert.ToInt32(txtFirstNum.Text);
            b=Convert.ToInt32(txtSecondNUm.Text);
            c = a + b;
            txtResult.Text=c.ToString();


        }
    }
}
