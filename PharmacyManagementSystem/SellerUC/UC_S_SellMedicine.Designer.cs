namespace PharmacyManagementSystem.SellerUC
{
    partial class UC_S_SellMedicine
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listBoxMedicines = new System.Windows.Forms.ListBox();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtMediId = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtMediName = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtExpireDate = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPricePerUnit = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtNoOfUnits = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtTotalPrice = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtDiscount = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtAfterDiscount = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnAddToCart = new Guna.UI2.WinForms.Guna2Button();
            this.btnRemove = new Guna.UI2.WinForms.Guna2Button();
            this.btnPurchasePrint = new Guna.UI2.WinForms.Guna2Button();
            this.btnSync = new Guna.UI2.WinForms.Guna2Button();
            this.totalLabel = new System.Windows.Forms.Label();
            this.guna2DataGridView1 = new Guna.UI2.WinForms.Guna2DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.guna2DataGridView1)).BeginInit();
            this.SuspendLayout();

            // label1 (title)
            this.label1.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.label1.Location = new System.Drawing.Point(20, 15);
            this.label1.Size = new System.Drawing.Size(300, 40);
            this.label1.Text = "Sell Medicine";

            // label2 - Search
            this.label2.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.label2.ForeColor = System.Drawing.Color.Gray;
            this.label2.Location = new System.Drawing.Point(20, 70);
            this.label2.Size = new System.Drawing.Size(200, 20);
            this.label2.Text = "Search Medicine";

            // txtSearch
            this.txtSearch.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.txtSearch.Location = new System.Drawing.Point(20, 95);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search...";
            this.txtSearch.Size = new System.Drawing.Size(220, 36);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            // listBoxMedicines
            this.listBoxMedicines.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.listBoxMedicines.Location = new System.Drawing.Point(20, 140);
            this.listBoxMedicines.Name = "listBoxMedicines";
            this.listBoxMedicines.Size = new System.Drawing.Size(220, 350);
            this.listBoxMedicines.TabIndex = 1;
            this.listBoxMedicines.SelectedIndexChanged += new System.EventHandler(this.listBoxMedicines_SelectedIndexChanged);

            // btnSync
            this.btnSync.FillColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.btnSync.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.btnSync.ForeColor = System.Drawing.Color.White;
            this.btnSync.Location = new System.Drawing.Point(20, 505);
            this.btnSync.Name = "btnSync";
            this.btnSync.Size = new System.Drawing.Size(100, 36);
            this.btnSync.Text = "Sync";
            this.btnSync.Click += new System.EventHandler(this.btnSync_Click);

            // Info labels
            this.label3.Text = "Medicine ID"; this.label3.Font = new System.Drawing.Font("Century Gothic", 10F); this.label3.ForeColor = System.Drawing.Color.Gray; this.label3.Location = new System.Drawing.Point(270, 70); this.label3.Size = new System.Drawing.Size(120, 20);
            this.label4.Text = "Medicine Name"; this.label4.Font = new System.Drawing.Font("Century Gothic", 10F); this.label4.ForeColor = System.Drawing.Color.Gray; this.label4.Location = new System.Drawing.Point(270, 135); this.label4.Size = new System.Drawing.Size(140, 20);
            this.label5.Text = "Expire Date"; this.label5.Font = new System.Drawing.Font("Century Gothic", 10F); this.label5.ForeColor = System.Drawing.Color.Gray; this.label5.Location = new System.Drawing.Point(270, 200); this.label5.Size = new System.Drawing.Size(120, 20);
            this.label6.Text = "Price Per Unit"; this.label6.Font = new System.Drawing.Font("Century Gothic", 10F); this.label6.ForeColor = System.Drawing.Color.Gray; this.label6.Location = new System.Drawing.Point(270, 265); this.label6.Size = new System.Drawing.Size(130, 20);
            this.label7.Text = "No. of Units"; this.label7.Font = new System.Drawing.Font("Century Gothic", 10F); this.label7.ForeColor = System.Drawing.Color.Gray; this.label7.Location = new System.Drawing.Point(270, 330); this.label7.Size = new System.Drawing.Size(120, 20);
            this.label8.Text = "Total Price (TK)"; this.label8.Font = new System.Drawing.Font("Century Gothic", 10F); this.label8.ForeColor = System.Drawing.Color.Gray; this.label8.Location = new System.Drawing.Point(270, 395); this.label8.Size = new System.Drawing.Size(130, 20);
            this.label9.Text = "Discount (%)"; this.label9.Font = new System.Drawing.Font("Century Gothic", 10F); this.label9.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60); this.label9.Location = new System.Drawing.Point(270, 460); this.label9.Size = new System.Drawing.Size(120, 20);
            this.label10.Text = "After Discount (TK)"; this.label10.Font = new System.Drawing.Font("Century Gothic", 10F); this.label10.ForeColor = System.Drawing.Color.FromArgb(39, 174, 96); this.label10.Location = new System.Drawing.Point(270, 525); this.label10.Size = new System.Drawing.Size(180, 20);

            // TextBoxes
            this.txtMediId.ReadOnly = true; this.txtMediId.Font = new System.Drawing.Font("Century Gothic", 11F); this.txtMediId.Location = new System.Drawing.Point(270, 95); this.txtMediId.Name = "txtMediId"; this.txtMediId.Size = new System.Drawing.Size(220, 36);
            this.txtMediName.ReadOnly = true; this.txtMediName.Font = new System.Drawing.Font("Century Gothic", 11F); this.txtMediName.Location = new System.Drawing.Point(270, 160); this.txtMediName.Name = "txtMediName"; this.txtMediName.Size = new System.Drawing.Size(220, 36);
            this.txtExpireDate.ReadOnly = true; this.txtExpireDate.Font = new System.Drawing.Font("Century Gothic", 11F); this.txtExpireDate.Location = new System.Drawing.Point(270, 225); this.txtExpireDate.Name = "txtExpireDate"; this.txtExpireDate.Size = new System.Drawing.Size(220, 36);
            this.txtPricePerUnit.ReadOnly = true; this.txtPricePerUnit.Font = new System.Drawing.Font("Century Gothic", 11F); this.txtPricePerUnit.Location = new System.Drawing.Point(270, 290); this.txtPricePerUnit.Name = "txtPricePerUnit"; this.txtPricePerUnit.Size = new System.Drawing.Size(220, 36);
            this.txtNoOfUnits.Font = new System.Drawing.Font("Century Gothic", 11F); this.txtNoOfUnits.Location = new System.Drawing.Point(270, 355); this.txtNoOfUnits.Name = "txtNoOfUnits"; this.txtNoOfUnits.PlaceholderText = "Enter quantity"; this.txtNoOfUnits.Size = new System.Drawing.Size(220, 36); this.txtNoOfUnits.TextChanged += new System.EventHandler(this.txtNoOfUnits_TextChanged);
            this.txtTotalPrice.ReadOnly = true; this.txtTotalPrice.Font = new System.Drawing.Font("Century Gothic", 11F); this.txtTotalPrice.Location = new System.Drawing.Point(270, 420); this.txtTotalPrice.Name = "txtTotalPrice"; this.txtTotalPrice.Size = new System.Drawing.Size(220, 36);

            // txtDiscount
            this.txtDiscount.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.txtDiscount.Location = new System.Drawing.Point(270, 485);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.PlaceholderText = "0";
            this.txtDiscount.Size = new System.Drawing.Size(220, 36);
            this.txtDiscount.TabIndex = 9;
            this.txtDiscount.TextChanged += new System.EventHandler(this.txtDiscount_TextChanged);

            // txtAfterDiscount
            this.txtAfterDiscount.ReadOnly = true;
            this.txtAfterDiscount.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.txtAfterDiscount.ForeColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.txtAfterDiscount.Location = new System.Drawing.Point(270, 550);
            this.txtAfterDiscount.Name = "txtAfterDiscount";
            this.txtAfterDiscount.Size = new System.Drawing.Size(220, 36);
            this.txtAfterDiscount.TabIndex = 10;

            // btnAddToCart
            this.btnAddToCart.FillColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnAddToCart.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.btnAddToCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.Location = new System.Drawing.Point(270, 605);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(220, 40);
            this.btnAddToCart.Text = "Add to Cart";
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);

            // DataGridView
            this.guna2DataGridView1.AllowUserToAddRows = false;
            this.guna2DataGridView1.ColumnHeadersHeight = 40;
            this.guna2DataGridView1.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.guna2DataGridView1.Location = new System.Drawing.Point(520, 65);
            this.guna2DataGridView1.Name = "guna2DataGridView1";
            this.guna2DataGridView1.ReadOnly = true;
            this.guna2DataGridView1.RowHeadersWidth = 30;
            this.guna2DataGridView1.Size = new System.Drawing.Size(520, 400);
            this.guna2DataGridView1.TabIndex = 10;
            this.guna2DataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.guna2DataGridView1_CellClick);
            this.guna2DataGridView1.Columns.Add("colId", "ID");
            this.guna2DataGridView1.Columns.Add("colName", "Medicine Name");
            this.guna2DataGridView1.Columns.Add("colExpiry", "Expiry Date");
            this.guna2DataGridView1.Columns.Add("colPrice", "Price/Unit");
            this.guna2DataGridView1.Columns.Add("colQty", "Quantity");
            this.guna2DataGridView1.Columns.Add("colTotal", "Total (TK)");
            this.guna2DataGridView1.Columns.Add("colDiscount", "Discount %");
            this.guna2DataGridView1.Columns.Add("colAfterDiscount", "Payable (TK)");

            // totalLabel
            this.totalLabel.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Bold);
            this.totalLabel.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.totalLabel.Location = new System.Drawing.Point(520, 480);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Size = new System.Drawing.Size(250, 30);
            this.totalLabel.Text = "Total Payable: TK. 00";

            // btnRemove
            this.btnRemove.FillColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnRemove.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.btnRemove.ForeColor = System.Drawing.Color.White;
            this.btnRemove.Location = new System.Drawing.Point(740, 520);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(130, 40);
            this.btnRemove.Text = "Remove";
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);

            // btnPurchasePrint
            this.btnPurchasePrint.FillColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnPurchasePrint.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.btnPurchasePrint.ForeColor = System.Drawing.Color.White;
            this.btnPurchasePrint.Location = new System.Drawing.Point(880, 520);
            this.btnPurchasePrint.Name = "btnPurchasePrint";
            this.btnPurchasePrint.Size = new System.Drawing.Size(160, 40);
            this.btnPurchasePrint.Text = "Print Bill";
            this.btnPurchasePrint.Click += new System.EventHandler(this.btnPurchasePrint_Click);

            // UC_S_SellMedicine
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.listBoxMedicines);
            this.Controls.Add(this.txtMediId);
            this.Controls.Add(this.txtMediName);
            this.Controls.Add(this.txtExpireDate);
            this.Controls.Add(this.txtPricePerUnit);
            this.Controls.Add(this.txtNoOfUnits);
            this.Controls.Add(this.txtTotalPrice);
            this.Controls.Add(this.txtDiscount);
            this.Controls.Add(this.txtAfterDiscount);
            this.Controls.Add(this.btnAddToCart);
            this.Controls.Add(this.btnSync);
            this.Controls.Add(this.guna2DataGridView1);
            this.Controls.Add(this.totalLabel);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnPurchasePrint);
            this.Name = "UC_S_SellMedicine";
            this.Size = new System.Drawing.Size(1060, 767);
            this.Load += new System.EventHandler(this.UC_S_SellMedicine_Load);
            ((System.ComponentModel.ISupportInitialize)(this.guna2DataGridView1)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.ListBox listBoxMedicines;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2TextBox txtMediId;
        private Guna.UI2.WinForms.Guna2TextBox txtMediName;
        private Guna.UI2.WinForms.Guna2TextBox txtExpireDate;
        private Guna.UI2.WinForms.Guna2TextBox txtPricePerUnit;
        private Guna.UI2.WinForms.Guna2TextBox txtNoOfUnits;
        private Guna.UI2.WinForms.Guna2TextBox txtTotalPrice;
        private Guna.UI2.WinForms.Guna2TextBox txtDiscount;
        private Guna.UI2.WinForms.Guna2TextBox txtAfterDiscount;
        private Guna.UI2.WinForms.Guna2Button btnAddToCart;
        private Guna.UI2.WinForms.Guna2Button btnRemove;
        private Guna.UI2.WinForms.Guna2Button btnPurchasePrint;
        private Guna.UI2.WinForms.Guna2Button btnSync;
        private System.Windows.Forms.Label totalLabel;
        private Guna.UI2.WinForms.Guna2DataGridView guna2DataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
    }
}
