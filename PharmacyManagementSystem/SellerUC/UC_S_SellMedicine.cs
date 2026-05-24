using DGVPrinterHelper;
using System;
using System.Data;
using System.Windows.Forms;

namespace PharmacyManagementSystem.SellerUC
{
    public partial class UC_S_SellMedicine : UserControl
    {
        function fn = new function();
        String query;
        DataSet ds;
        public static string CurrentUser = "Seller";

        public UC_S_SellMedicine()
        {
            InitializeComponent();
        }

        private void UC_S_SellMedicine_Load(object sender, EventArgs e)
        {
            listBoxMedicines.Items.Clear();
            query = "select mid, mname from medic where eDate >= getdate() and quantity > '0'";
            ds = fn.getData(query);
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string mid = ds.Tables[0].Rows[i][0].ToString();
                string mname = ds.Tables[0].Rows[i][1].ToString();
                listBoxMedicines.Items.Add(mid + " | " + mname);
            }
        }

        private void btnSync_Click(object sender, EventArgs e)
        {
            UC_S_SellMedicine_Load(this, null);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            listBoxMedicines.Items.Clear();
            query = "select mid, mname from medic where mname like '" + txtSearch.Text + "%' and eDate >= getdate() and quantity > '0'";
            ds = fn.getData(query);
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string mid = ds.Tables[0].Rows[i][0].ToString();
                string mname = ds.Tables[0].Rows[i][1].ToString();
                listBoxMedicines.Items.Add(mid + " | " + mname);
            }
        }

        private void listBoxMedicines_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxMedicines.SelectedItem == null) return;

            txtNoOfUnits.Clear();
            txtDiscount.Clear();
            txtAfterDiscount.Clear();

            string selected = listBoxMedicines.GetItemText(listBoxMedicines.SelectedItem);
            string selectedMid = selected.Split('|')[0].Trim();

            query = "select mid, mname, eDate, perUnit from medic where mid='" + selectedMid + "'";
            ds = fn.getData(query);

            if (ds.Tables[0].Rows.Count == 0)
            {
                MessageBox.Show("Medicine details not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtMediId.Text = ds.Tables[0].Rows[0][0].ToString();
            txtMediName.Text = ds.Tables[0].Rows[0][1].ToString();
            txtExpireDate.Text = ds.Tables[0].Rows[0][2].ToString();
            txtPricePerUnit.Text = ds.Tables[0].Rows[0][3].ToString();
        }

        private void txtNoOfUnits_TextChanged(object sender, EventArgs e)
        {
            CalculatePrice();
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            CalculatePrice();
        }

        private void CalculatePrice()
        {
            try
            {
                if (txtNoOfUnits.Text != "" && txtPricePerUnit.Text != "")
                {
                    Int64 unitPrice = Int64.Parse(txtPricePerUnit.Text);
                    Int64 units = Int64.Parse(txtNoOfUnits.Text);
                    Int64 total = unitPrice * units;
                    txtTotalPrice.Text = total.ToString();

                    double discountPercent = 0;
                    if (txtDiscount.Text != "")
                        double.TryParse(txtDiscount.Text, out discountPercent);

                    if (discountPercent > 100) discountPercent = 100;
                    if (discountPercent < 0) discountPercent = 0;

                    Int64 discountAmount = (Int64)(total * discountPercent / 100);
                    Int64 afterDiscount = total - discountAmount;
                    txtAfterDiscount.Text = afterDiscount.ToString();
                }
                else
                {
                    txtTotalPrice.Clear();
                    txtAfterDiscount.Clear();
                }
            }
            catch
            {
                txtTotalPrice.Clear();
                txtAfterDiscount.Clear();
            }
        }

        protected int n, totalAmount = 0;
        protected Int64 quantity, newQuantity;

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (txtMediId.Text != "")
            {
                query = "select quantity from medic where mid = '" + txtMediId.Text + "'";
                ds = fn.getData(query);

                if (ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Medicine not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                quantity = Int64.Parse(ds.Tables[0].Rows[0][0].ToString());
                newQuantity = quantity - Int64.Parse(txtNoOfUnits.Text);

                if (newQuantity >= 0)
                {
                    double discountPercent = 0;
                    if (txtDiscount.Text != "")
                        double.TryParse(txtDiscount.Text, out discountPercent);

                    Int64 totalPrice = Int64.Parse(txtTotalPrice.Text);
                    Int64 afterDiscount = txtAfterDiscount.Text != "" ? Int64.Parse(txtAfterDiscount.Text) : totalPrice;

                    n = guna2DataGridView1.Rows.Add();
                    guna2DataGridView1.Rows[n].Cells[0].Value = txtMediId.Text;
                    guna2DataGridView1.Rows[n].Cells[1].Value = txtMediName.Text;
                    guna2DataGridView1.Rows[n].Cells[2].Value = txtExpireDate.Text;
                    guna2DataGridView1.Rows[n].Cells[3].Value = txtPricePerUnit.Text;
                    guna2DataGridView1.Rows[n].Cells[4].Value = txtNoOfUnits.Text;
                    guna2DataGridView1.Rows[n].Cells[5].Value = totalPrice.ToString();
                    guna2DataGridView1.Rows[n].Cells[6].Value = discountPercent + "%";
                    guna2DataGridView1.Rows[n].Cells[7].Value = afterDiscount.ToString();

                    totalAmount = totalAmount + (int)afterDiscount;
                    totalLabel.Text = "Total Payable: TK. " + totalAmount.ToString();

                    query = "update medic set quantity = '" + newQuantity + "' where mid='" + txtMediId.Text + "'";
                    fn.setData(query, "Medicine Added to Cart.");

                    try
                    {
                        query = "insert into sales (mid, mname, quantity, pricePerUnit, totalAmount, saleDate, soldBy) values ('"
                            + txtMediId.Text + "','"
                            + txtMediName.Text + "',"
                            + txtNoOfUnits.Text + ","
                            + txtPricePerUnit.Text + ","
                            + afterDiscount + ",'"
                            + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','"
                            + CurrentUser + "')";
                        fn.setData(query, "");
                    }
                    catch { }
                }
                else
                {
                    MessageBox.Show("Out of Stock! Only " + quantity + " left.", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                clearAll();
                UC_S_SellMedicine_Load(this, null);
            }
            else
            {
                MessageBox.Show("Select a Medicine first.", "Information!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        int valueAmount;
        String valueId;
        protected Int64 noOfunit;

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                valueAmount = int.Parse(guna2DataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString());
                valueId = guna2DataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                noOfunit = Int64.Parse(guna2DataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString());
            }
            catch { }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (valueId != null)
            {
                try { guna2DataGridView1.Rows.RemoveAt(this.guna2DataGridView1.SelectedRows[0].Index); }
                catch { }
                finally
                {
                    query = "select quantity from medic where mid ='" + valueId + "'";
                    ds = fn.getData(query);
                    quantity = Int64.Parse(ds.Tables[0].Rows[0][0].ToString());
                    newQuantity = quantity + noOfunit;

                    query = "update medic set quantity ='" + newQuantity + "' where mid ='" + valueId + "'";
                    fn.setData(query, "Medicine Removed from Cart.");

                    totalAmount = totalAmount - valueAmount;
                    totalLabel.Text = "Total Payable: TK. " + totalAmount.ToString();
                }
                UC_S_SellMedicine_Load(this, null);
            }
        }

        private void btnPurchasePrint_Click(object sender, EventArgs e)
        {
            DGVPrinter print = new DGVPrinter();
            print.Title = "Medicine Bill";
            print.SubTitle = String.Format("Date: {0}", DateTime.Now.Date.ToShortDateString());
            print.SubTitleFormatFlags = System.Drawing.StringFormatFlags.LineLimit | System.Drawing.StringFormatFlags.NoClip;
            print.PageNumbers = true;
            print.PageNumberInHeader = false;
            print.PorportionalColumns = true;
            print.HeaderCellAlignment = System.Drawing.StringAlignment.Near;
            print.Footer = "Total Payable Amount: TK. " + totalAmount.ToString();
            print.PrintDataGridView(guna2DataGridView1);

            totalAmount = 0;
            totalLabel.Text = "Total Payable: TK. 00";
            guna2DataGridView1.Rows.Clear();
        }

        private void clearAll()
        {
            txtMediId.Clear();
            txtMediName.Clear();
            txtExpireDate.ResetText();
            txtPricePerUnit.Clear();
            txtNoOfUnits.Clear();
            txtTotalPrice.Clear();
            txtDiscount.Clear();
            txtAfterDiscount.Clear();
        }
    }
}
