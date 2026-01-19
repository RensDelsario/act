using System.ComponentModel;

namespace Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (cbPosition.Text == "Agent")
            {
                txtRate.Text = "800";
            }
            else if (cbPosition.Text == "Manager")
            {
                txtRate.Text = "1000";

            }
            else if (cbPosition.Text== "Supervisor")
            {
                txtRate.Text = "1200";
            }


        }

        private void btnComp_Click(object sender, EventArgs e)
        {
            int rate = int.Parse(txtRate.Text);
            int days = int.Parse(txtDay.Text);
            int grosspay = rate * days;
            double SSS = grosspay * 0.02;
            double tax = grosspay * 0.03;
            double totaldeduc = SSS + tax;
            double netpay = grosspay - totaldeduc;

            txtGross.Text = grosspay.ToString();
            txtSSS.Text = SSS.ToString();
            txtTax.Text = tax.ToString();
            txtTotalDeduc.Text = totaldeduc.ToString();
            txtNetpay.Text = netpay.ToString();


        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtRate.Clear();
            txtDay.Clear();
            txtGross.Clear();
            txtSSS.Clear();
            txtTax.Clear();
            txtTotalDeduc.Clear();
            txtNetpay.Clear();
            cbPosition.ResetText();
            btnClear.Text = string.Empty;
        }
    }
}
