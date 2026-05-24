namespace PharmacyManagementSystem.SellerUC
{
    partial class UC_S_Dashbord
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
            this.lblTotalMedicine = new System.Windows.Forms.Label();
            this.lblExpired = new System.Windows.Forms.Label();
            this.lblOutOfStock = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSync = new Guna.UI2.WinForms.Guna2Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dgvMedicines = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();

            // label4 (title)
            this.label4.Font = new System.Drawing.Font("Century Gothic", 20F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.label4.Location = new System.Drawing.Point(30, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(400, 45);
            this.label4.Text = "Seller Dashboard";

            // panel1 - Available Medicines
            this.panel1.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.panel1.Location = new System.Drawing.Point(30, 90);
            this.panel1.Size = new System.Drawing.Size(280, 140);
            this.panel1.TabIndex = 0;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 13F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(10, 15);
            this.label1.Size = new System.Drawing.Size(260, 30);
            this.label1.Text = "Available Medicines";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblTotalMedicine.Font = new System.Drawing.Font("Century Gothic", 36F, System.Drawing.FontStyle.Bold);
            this.lblTotalMedicine.ForeColor = System.Drawing.Color.White;
            this.lblTotalMedicine.Location = new System.Drawing.Point(10, 55);
            this.lblTotalMedicine.Size = new System.Drawing.Size(260, 60);
            this.lblTotalMedicine.Text = "0";
            this.lblTotalMedicine.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblTotalMedicine);

            // panel2 - Expired Medicines
            this.panel2.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.panel2.Location = new System.Drawing.Point(340, 90);
            this.panel2.Size = new System.Drawing.Size(280, 140);
            this.panel2.TabIndex = 1;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 13F);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(10, 15);
            this.label2.Size = new System.Drawing.Size(260, 30);
            this.label2.Text = "Expired Medicines";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblExpired.Font = new System.Drawing.Font("Century Gothic", 36F, System.Drawing.FontStyle.Bold);
            this.lblExpired.ForeColor = System.Drawing.Color.White;
            this.lblExpired.Location = new System.Drawing.Point(10, 55);
            this.lblExpired.Size = new System.Drawing.Size(260, 60);
            this.lblExpired.Text = "0";
            this.lblExpired.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.lblExpired);

            // panel3 - Out of Stock
            this.panel3.BackColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this.panel3.Location = new System.Drawing.Point(650, 90);
            this.panel3.Size = new System.Drawing.Size(280, 140);
            this.panel3.TabIndex = 2;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 13F);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(10, 15);
            this.label3.Size = new System.Drawing.Size(260, 30);
            this.label3.Text = "Out of Stock";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblOutOfStock.Font = new System.Drawing.Font("Century Gothic", 36F, System.Drawing.FontStyle.Bold);
            this.lblOutOfStock.ForeColor = System.Drawing.Color.White;
            this.lblOutOfStock.Location = new System.Drawing.Point(10, 55);
            this.lblOutOfStock.Size = new System.Drawing.Size(260, 60);
            this.lblOutOfStock.Text = "0";
            this.lblOutOfStock.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.lblOutOfStock);

            // label5 - Medicine List title
            this.label5.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.label5.Location = new System.Drawing.Point(30, 260);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(300, 35);
            this.label5.Text = "Medicine Stock List";

            // dgvMedicines - DataGridView
            this.dgvMedicines.AllowUserToAddRows = false;
            this.dgvMedicines.AllowUserToDeleteRows = false;
            this.dgvMedicines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMedicines.BackgroundColor = System.Drawing.Color.White;
            this.dgvMedicines.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMedicines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedicines.Location = new System.Drawing.Point(30, 305);
            this.dgvMedicines.Name = "dgvMedicines";
            this.dgvMedicines.ReadOnly = true;
            this.dgvMedicines.RowHeadersVisible = false;
            this.dgvMedicines.Size = new System.Drawing.Size(980, 390);
            this.dgvMedicines.TabIndex = 4;
            this.dgvMedicines.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold);
            this.dgvMedicines.DefaultCellStyle.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.dgvMedicines.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 240);

            // btnSync
            this.btnSync.FillColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnSync.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.btnSync.ForeColor = System.Drawing.Color.White;
            this.btnSync.Location = new System.Drawing.Point(870, 260);
            this.btnSync.Name = "btnSync";
            this.btnSync.Size = new System.Drawing.Size(140, 38);
            this.btnSync.TabIndex = 3;
            this.btnSync.Text = "🔄 Refresh";
            this.btnSync.Click += new System.EventHandler(this.btnSync_Click);

            // UC_S_Dashbord
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.label4);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnSync);
            this.Controls.Add(this.dgvMedicines);
            this.Name = "UC_S_Dashbord";
            this.Size = new System.Drawing.Size(1060, 767);
            this.Load += new System.EventHandler(this.UC_S_Dashbord_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblTotalMedicine;
        private System.Windows.Forms.Label lblExpired;
        private System.Windows.Forms.Label lblOutOfStock;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private Guna.UI2.WinForms.Guna2Button btnSync;
        private System.Windows.Forms.DataGridView dgvMedicines;
    }
}
