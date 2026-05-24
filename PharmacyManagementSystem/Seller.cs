using System;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class Seller : Form
    {
        String user = "";
        public Seller()
        {
            InitializeComponent();
        }

        public Seller(String username)
        {
            InitializeComponent();
            userNameLabel.Text = username;
            user = username;
            SellerUC.UC_S_SellMedicine.CurrentUser = username;
        }

        private void Seller_Load(object sender, EventArgs e)
        {
            uC_S_Dashbord1.Visible = false;
            uC_S_SellMedicine1.Visible = false;
            uC_S_SalesHistory1.Visible = false;
            uC_S_DailyReport1.Visible = false;
            btnDashbord.PerformClick();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            Form1 fm = new Form1();
            fm.Show();
            this.Hide();
        }

        private void btnDashbord_Click(object sender, EventArgs e)
        {
            uC_S_Dashbord1.Visible = true;
            uC_S_Dashbord1.BringToFront();
        }

        private void btnSellMedicine_Click(object sender, EventArgs e)
        {
            uC_S_SellMedicine1.Visible = true;
            uC_S_SellMedicine1.BringToFront();
        }

        private void btnSalesHistory_Click(object sender, EventArgs e)
        {
            uC_S_SalesHistory1.Visible = true;
            uC_S_SalesHistory1.BringToFront();
        }

        private void btnDailyReport_Click(object sender, EventArgs e)
        {
            uC_S_DailyReport1.Visible = true;
            uC_S_DailyReport1.BringToFront();
        }
    }
}
