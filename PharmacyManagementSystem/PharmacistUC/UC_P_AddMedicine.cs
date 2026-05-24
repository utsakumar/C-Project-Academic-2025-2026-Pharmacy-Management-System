using System;
using System.Data;
using System.Windows.Forms;

namespace PharmacyManagementSystem.PharmacistUC
{
    public partial class UC_P_AddMedicine : UserControl
    {
        function fn = new function();
        String query;

        public UC_P_AddMedicine()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtMediID.Text != "" && txtMediName.Text != "" && txtMediNumber.Text != "" && txtQuantity.Text != "" && txtPricePerUnit.Text != "")
            {
                String mid = txtMediID.Text;
                String mname = txtMediName.Text.Trim();
                String mnumber = txtMediNumber.Text;
                String mdate = txtManufacturingDate.Text;
                String edate = txtExpireDate.Text;
                Int64 quantity = Int64.Parse(txtQuantity.Text);
                Int64 perunit = Int64.Parse(txtPricePerUnit.Text);

                // একই নামের medicine আগে থেকে আছে কিনা check করো
                query = "select mid, quantity from medic where mname='" + mname + "'";
                DataSet ds = fn.getData(query);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    // একই নাম আছে — quantity যোগ করো, নতুন row না
                    string existingMid = ds.Tables[0].Rows[0][0].ToString();
                    Int64 existingQty = Int64.Parse(ds.Tables[0].Rows[0][1].ToString());
                    Int64 newQty = existingQty + quantity;

                    query = "update medic set quantity=" + newQty + ", perUnit=" + perunit + ", eDate='" + edate + "', mDate='" + mdate + "', mnumber='" + mnumber + "' where mid='" + existingMid + "'";
                    fn.setData(query, mname + " আগে থেকে আছে। Quantity " + existingQty + " থেকে " + newQty + " তে update হয়েছে।");
                }
                else
                {
                    // নতুন medicine — insert করো
                    query = "insert into medic (mid,mname,mnumber,mDate,eDate,quantity,perUnit) values ('" + mid + "','" + mname + "','" + mnumber + "','" + mdate + "','" + edate + "'," + quantity + "," + perunit + ")";
                    fn.setData(query, "Medicine added to Database.");
                }

                clearAll();
            }
            else
            {
                MessageBox.Show("Enter all Data.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            clearAll();
        }

        public void clearAll()
        {
            txtMediID.Clear();
            txtMediName.Clear();
            txtQuantity.Clear();
            txtMediNumber.Clear();
            txtPricePerUnit.Clear();
            txtManufacturingDate.ResetText();
            txtExpireDate.ResetText();
        }
    }
}
