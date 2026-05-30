namespace WinFormsApp3
{
    public partial class frmElectro : Form
    {
        public frmElectro()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            double prev, current, tariff, payment;

            prev = double.Parse(txtPrev.Text);
            current = double.Parse(txtCurrent.Text);
            tariff = double.Parse(txtTariff.Text);

            payment = (current - prev) * tariff;

            lblPay.Text = payment.ToString("0.00");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
