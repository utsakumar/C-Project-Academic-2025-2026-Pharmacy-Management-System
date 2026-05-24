namespace PharmacyManagementSystem
{
    partial class Seller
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.userNameLabel = new System.Windows.Forms.Label();
            this.btnLogOut = new Guna.UI2.WinForms.Guna2Button();
            this.btnSellMedicine = new Guna.UI2.WinForms.Guna2Button();
            this.btnDashbord = new Guna.UI2.WinForms.Guna2Button();
            this.btnSalesHistory = new Guna.UI2.WinForms.Guna2Button();
            this.btnDailyReport = new Guna.UI2.WinForms.Guna2Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.uC_S_SellMedicine1 = new PharmacyManagementSystem.SellerUC.UC_S_SellMedicine();
            this.uC_S_Dashbord1 = new PharmacyManagementSystem.SellerUC.UC_S_Dashbord();
            this.uC_S_SalesHistory1 = new PharmacyManagementSystem.SellerUC.UC_S_SalesHistory();
            this.uC_S_DailyReport1 = new PharmacyManagementSystem.SellerUC.UC_S_DailyReport();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();

            // panel1 (sidebar)
            this.panel1.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.panel1.Controls.Add(this.userNameLabel);
            this.panel1.Controls.Add(this.btnLogOut);
            this.panel1.Controls.Add(this.btnSellMedicine);
            this.panel1.Controls.Add(this.btnDashbord);
            this.panel1.Controls.Add(this.btnSalesHistory);
            this.panel1.Controls.Add(this.btnDailyReport);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(220, 767);
            this.panel1.TabIndex = 0;

            // userNameLabel
            this.userNameLabel.Font = new System.Drawing.Font("Calibri", 14F);
            this.userNameLabel.ForeColor = System.Drawing.Color.Yellow;
            this.userNameLabel.Location = new System.Drawing.Point(0, 700);
            this.userNameLabel.Name = "userNameLabel";
            this.userNameLabel.Size = new System.Drawing.Size(220, 30);
            this.userNameLabel.TabIndex = 5;
            this.userNameLabel.Text = "seller";
            this.userNameLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;

            // label1 (title)
            this.label1.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(220, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "SELLER PANEL";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;

            // btnDashbord
            this.btnDashbord.FillColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.btnDashbord.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.btnDashbord.ForeColor = System.Drawing.Color.White;
            this.btnDashbord.Location = new System.Drawing.Point(10, 110);
            this.btnDashbord.Name = "btnDashbord";
            this.btnDashbord.Size = new System.Drawing.Size(200, 50);
            this.btnDashbord.TabIndex = 1;
            this.btnDashbord.Text = "🏠 Dashboard";
            this.btnDashbord.Click += new System.EventHandler(this.btnDashbord_Click);

            // btnSellMedicine
            this.btnSellMedicine.FillColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.btnSellMedicine.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.btnSellMedicine.ForeColor = System.Drawing.Color.White;
            this.btnSellMedicine.Location = new System.Drawing.Point(10, 175);
            this.btnSellMedicine.Name = "btnSellMedicine";
            this.btnSellMedicine.Size = new System.Drawing.Size(200, 50);
            this.btnSellMedicine.TabIndex = 2;
            this.btnSellMedicine.Text = "💊 Sell Medicine";
            this.btnSellMedicine.Click += new System.EventHandler(this.btnSellMedicine_Click);

            // btnSalesHistory
            this.btnSalesHistory.FillColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.btnSalesHistory.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.btnSalesHistory.ForeColor = System.Drawing.Color.White;
            this.btnSalesHistory.Location = new System.Drawing.Point(10, 240);
            this.btnSalesHistory.Name = "btnSalesHistory";
            this.btnSalesHistory.Size = new System.Drawing.Size(200, 50);
            this.btnSalesHistory.TabIndex = 3;
            this.btnSalesHistory.Text = "📋 Sales History";
            this.btnSalesHistory.Click += new System.EventHandler(this.btnSalesHistory_Click);

            // btnDailyReport
            this.btnDailyReport.FillColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.btnDailyReport.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.btnDailyReport.ForeColor = System.Drawing.Color.White;
            this.btnDailyReport.Location = new System.Drawing.Point(10, 305);
            this.btnDailyReport.Name = "btnDailyReport";
            this.btnDailyReport.Size = new System.Drawing.Size(200, 50);
            this.btnDailyReport.TabIndex = 4;
            this.btnDailyReport.Text = "📊 Daily Report";
            this.btnDailyReport.Click += new System.EventHandler(this.btnDailyReport_Click);

            // btnLogOut
            this.btnLogOut.FillColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.btnLogOut.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.btnLogOut.ForeColor = System.Drawing.Color.White;
            this.btnLogOut.Location = new System.Drawing.Point(10, 620);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(200, 50);
            this.btnLogOut.TabIndex = 6;
            this.btnLogOut.Text = "🚪 Log Out";
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);

            // panel2 (main content)
            this.panel2.Location = new System.Drawing.Point(220, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1060, 767);
            this.panel2.TabIndex = 1;
            this.panel2.Controls.Add(this.uC_S_Dashbord1);
            this.panel2.Controls.Add(this.uC_S_SellMedicine1);
            this.panel2.Controls.Add(this.uC_S_SalesHistory1);
            this.panel2.Controls.Add(this.uC_S_DailyReport1);

            // uC_S_Dashbord1
            this.uC_S_Dashbord1.Location = new System.Drawing.Point(0, 0);
            this.uC_S_Dashbord1.Name = "uC_S_Dashbord1";
            this.uC_S_Dashbord1.Size = new System.Drawing.Size(1060, 767);
            this.uC_S_Dashbord1.TabIndex = 0;

            // uC_S_SellMedicine1
            this.uC_S_SellMedicine1.Location = new System.Drawing.Point(0, 0);
            this.uC_S_SellMedicine1.Name = "uC_S_SellMedicine1";
            this.uC_S_SellMedicine1.Size = new System.Drawing.Size(1060, 767);
            this.uC_S_SellMedicine1.TabIndex = 1;

            // uC_S_SalesHistory1
            this.uC_S_SalesHistory1.Location = new System.Drawing.Point(0, 0);
            this.uC_S_SalesHistory1.Name = "uC_S_SalesHistory1";
            this.uC_S_SalesHistory1.Size = new System.Drawing.Size(1060, 767);
            this.uC_S_SalesHistory1.TabIndex = 2;

            // uC_S_DailyReport1
            this.uC_S_DailyReport1.Location = new System.Drawing.Point(0, 0);
            this.uC_S_DailyReport1.Name = "uC_S_DailyReport1";
            this.uC_S_DailyReport1.Size = new System.Drawing.Size(1060, 767);
            this.uC_S_DailyReport1.TabIndex = 3;

            // Seller Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 767);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Seller";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Seller Panel";
            this.Load += new System.EventHandler(this.Seller_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label userNameLabel;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2Button btnLogOut;
        private Guna.UI2.WinForms.Guna2Button btnSellMedicine;
        private Guna.UI2.WinForms.Guna2Button btnDashbord;
        private Guna.UI2.WinForms.Guna2Button btnSalesHistory;
        private Guna.UI2.WinForms.Guna2Button btnDailyReport;
        private PharmacyManagementSystem.SellerUC.UC_S_SellMedicine uC_S_SellMedicine1;
        private PharmacyManagementSystem.SellerUC.UC_S_Dashbord uC_S_Dashbord1;
        private PharmacyManagementSystem.SellerUC.UC_S_SalesHistory uC_S_SalesHistory1;
        private PharmacyManagementSystem.SellerUC.UC_S_DailyReport uC_S_DailyReport1;
    }
}
