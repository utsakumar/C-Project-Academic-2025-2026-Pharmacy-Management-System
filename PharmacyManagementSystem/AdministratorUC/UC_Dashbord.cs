using System;
using System.Data;
using System.Windows.Forms;

namespace PharmacyManagementSystem.AdministratorUC
{
    public partial class UC_Dashbord : UserControl
    {
        function fn = new function();
        String query;
        DataSet ds;

        public UC_Dashbord()
        {
            InitializeComponent();
        }

        private void UC_Dashbord_Load(object sender, EventArgs e)
        {
            LoadStats();
        }

        private void LoadStats()
        {
            query = "select count(userRole) from users where userrole = 'Administrator'";
            ds = fn.getData(query);
            setLabel1(ds, AdminLabel);

            query = "select count(userRole) from users where userRole = 'Pharmacist'";
            ds = fn.getData(query);
            setLabel1(ds, PharLabel);

            query = "select count(userRole) from users where userRole = 'Seller'";
            ds = fn.getData(query);
            setLabel1(ds, SellerLabel);
        }

        private void setLabel1(DataSet ds, Label lbl)
        {
            if (ds.Tables[0].Rows.Count != 0)
                lbl.Text = ds.Tables[0].Rows[0][0].ToString();
            else
                lbl.Text = "0";
        }

        private void btnSync_Click(object sender, EventArgs e)
        {
            LoadStats();
        }
    }
}
