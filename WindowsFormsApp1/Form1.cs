using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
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

 
        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                double hours = double.Parse(txthours.Text);
                double rate = double.Parse(txtRate.Text);

                double salary = hours * rate;

                txtSalary.Text = salary.ToString("0.00");
            }
            catch
            {
                MessageBox.Show("Please enter valid numeric values.",
                                "Input Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

  
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHours.Clear();
            txtRate.Clear();
            txtSalary.Clear();
            txtHours.Focus();
        }

  
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtHours_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
