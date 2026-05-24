using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PharmacyManagementSystem.SellerUC
{
    public partial class UC_S_Dashbord : UserControl
    {
        function fn = new function();
        String query;
        DataSet ds;

        public UC_S_Dashbord()
        {
            InitializeComponent();
        }

        private void UC_S_Dashbord_Load(object sender, EventArgs e)
        {
            LoadStats();
            LoadMedicineList();
        }

        private void LoadStats()
        {
            query = "select count(mid) from medic where eDate >= getdate() and quantity > 0";
            ds = fn.getData(query);
            lblTotalMedicine.Text = ds.Tables[0].Rows[0][0].ToString();

            query = "select count(mid) from medic where eDate < getdate()";
            ds = fn.getData(query);
            lblExpired.Text = ds.Tables[0].Rows[0][0].ToString();

            query = "select count(mid) from medic where quantity = 0";
            ds = fn.getData(query);
            lblOutOfStock.Text = ds.Tables[0].Rows[0][0].ToString();
        }

        private void LoadMedicineList()
        {
            query = @"select 
                        mname as 'Medicine Name', 
                        SUM(quantity) as 'Total Stock (Units)', 
                        perUnit as 'Price Per Unit (Tk)', 
                        MAX(eDate) as 'Latest Expire Date',
                        COUNT(mid) as 'Batches'
                      from medic 
                      group by mname, perUnit 
                      order by SUM(quantity) asc";
            ds = fn.getData(query);
            dgvMedicines.DataSource = ds.Tables[0];

            foreach (DataGridViewRow row in dgvMedicines.Rows)
            {
                if (row.Cells["Total Stock (Units)"].Value != null)
                {
                    int qty = Convert.ToInt32(row.Cells["Total Stock (Units)"].Value);
                    if (qty == 0)
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
                    else if (qty <= 10)
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 200);
                }
            }
        }

        private void btnSync_Click(object sender, EventArgs e)
        {
            LoadStats();
            LoadMedicineList();
        }
    }
}
