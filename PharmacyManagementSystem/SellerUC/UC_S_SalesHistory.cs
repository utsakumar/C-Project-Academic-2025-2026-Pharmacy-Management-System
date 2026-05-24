using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PharmacyManagementSystem.SellerUC
{
    public partial class UC_S_SalesHistory : UserControl
    {
        function fn = new function();
        String query;
        DataSet ds;

        public UC_S_SalesHistory()
        {
            InitializeComponent();
        }

        private void UC_S_SalesHistory_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Now.AddDays(-30);
            dtpTo.Value = DateTime.Now;
            LoadHistory();
        }

        private void LoadHistory()
        {
            string from = dtpFrom.Value.ToString("yyyy-MM-dd");
            string to = dtpTo.Value.AddDays(1).ToString("yyyy-MM-dd");

            query = "select mname as 'Medicine Name', quantity as 'Units Sold', pricePerUnit as 'Price/Unit (Tk)', totalAmount as 'Total (Tk)', CONVERT(varchar, saleDate, 120) as 'Sale Date', soldBy as 'Sold By' from sales where saleDate >= '" + from + "' and saleDate < '" + to + "' order by saleDate desc";
            ds = fn.getData(query);
            dgvHistory.DataSource = ds.Tables[0];

            query = "select ISNULL(SUM(totalAmount),0) from sales where saleDate >= '" + from + "' and saleDate < '" + to + "'";
            ds = fn.getData(query);
            lblTotal.Text = "মোট আয়: TK. " + ds.Tables[0].Rows[0][0].ToString();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Now.Date;
            dtpTo.Value = DateTime.Now.Date;
            LoadHistory();
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Now.AddYears(-10);
            dtpTo.Value = DateTime.Now;
            LoadHistory();
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }
    }
}
