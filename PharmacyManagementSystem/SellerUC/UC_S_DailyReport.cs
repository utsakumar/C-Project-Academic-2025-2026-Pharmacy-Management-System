using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PharmacyManagementSystem.SellerUC
{
    public partial class UC_S_DailyReport : UserControl
    {
        function fn = new function();
        String query;
        DataSet ds;

        public UC_S_DailyReport()
        {
            InitializeComponent();
        }

        private void UC_S_DailyReport_Load(object sender, EventArgs e)
        {
            dtpDate.Value = DateTime.Now.Date;
            LoadReport();
        }

        private void LoadReport()
        {
            string date = dtpDate.Value.ToString("yyyy-MM-dd");
            string nextDate = dtpDate.Value.AddDays(1).ToString("yyyy-MM-dd");

            
            query = "select mname as 'Medicine Name', SUM(quantity) as 'Total Units', pricePerUnit as 'Price/Unit (Tk)', SUM(totalAmount) as 'Total (Tk)' from sales where saleDate >= '" + date + "' and saleDate < '" + nextDate + "' group by mname, pricePerUnit order by SUM(totalAmount) desc";
            ds = fn.getData(query);
            dgvReport.DataSource = ds.Tables[0];

            
            query = "select ISNULL(SUM(totalAmount),0), ISNULL(SUM(quantity),0), COUNT(*) from sales where saleDate >= '" + date + "' and saleDate < '" + nextDate + "'";
            ds = fn.getData(query);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblTotalSales.Text = "TOTAL EARN: TK. " + ds.Tables[0].Rows[0][0].ToString();
                lblTotalUnits.Text = "TOTAL SALE: " + ds.Tables[0].Rows[0][1].ToString() + " Units";
                lblTransactions.Text = "TOTAL Transaction: " + ds.Tables[0].Rows[0][2].ToString() + " টি";
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            dtpDate.Value = DateTime.Now.Date;
            LoadReport();
        }
    }
}
