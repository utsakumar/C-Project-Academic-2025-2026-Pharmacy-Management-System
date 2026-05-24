namespace PharmacyManagementSystem.SellerUC
{
    partial class UC_S_DailyReport
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.btnLoad = new Guna.UI2.WinForms.Guna2Button();
            this.btnToday = new Guna.UI2.WinForms.Guna2Button();
            this.panelStats = new System.Windows.Forms.Panel();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.lblTotalUnits = new System.Windows.Forms.Label();
            this.lblTransactions = new System.Windows.Forms.Label();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.panelStats.SuspendLayout();
            this.SuspendLayout();

            // label1 - Title
            this.label1.Font = new System.Drawing.Font("Century Gothic", 20F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.label1.Location = new System.Drawing.Point(30, 20);
            this.label1.Size = new System.Drawing.Size(500, 45);
            this.label1.Text = "Daily Sales Report";

            // label2
            this.label2.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.label2.Location = new System.Drawing.Point(30, 90);
            this.label2.Size = new System.Drawing.Size(60, 28);
            this.label2.Text = "Date:";

            // dtpDate
            this.dtpDate.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.dtpDate.Location = new System.Drawing.Point(95, 88);
            this.dtpDate.Size = new System.Drawing.Size(200, 28);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            // btnLoad
            this.btnLoad.FillColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnLoad.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Location = new System.Drawing.Point(310, 85);
            this.btnLoad.Size = new System.Drawing.Size(120, 34);
            this.btnLoad.Text = "📊 Load";
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);

            // btnToday
            this.btnToday.FillColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnToday.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.btnToday.ForeColor = System.Drawing.Color.White;
            this.btnToday.Location = new System.Drawing.Point(445, 85);
            this.btnToday.Size = new System.Drawing.Size(120, 34);
            this.btnToday.Text = "📅 Today";
            this.btnToday.Click += new System.EventHandler(this.btnToday_Click);

            // panelStats
            this.panelStats.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.panelStats.Location = new System.Drawing.Point(30, 140);
            this.panelStats.Size = new System.Drawing.Size(980, 90);

            // lblTotalSales
            this.lblTotalSales.Font = new System.Drawing.Font("Century Gothic", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotalSales.ForeColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.lblTotalSales.Location = new System.Drawing.Point(20, 15);
            this.lblTotalSales.Size = new System.Drawing.Size(300, 30);
            this.lblTotalSales.Text = "মোট আয়: TK. 0";

            // lblTotalUnits
            this.lblTotalUnits.Font = new System.Drawing.Font("Century Gothic", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotalUnits.ForeColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.lblTotalUnits.Location = new System.Drawing.Point(350, 15);
            this.lblTotalUnits.Size = new System.Drawing.Size(280, 30);
            this.lblTotalUnits.Text = "মোট বিক্রি: 0 Units";

            // lblTransactions
            this.lblTransactions.Font = new System.Drawing.Font("Century Gothic", 13F, System.Drawing.FontStyle.Bold);
            this.lblTransactions.ForeColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this.lblTransactions.Location = new System.Drawing.Point(660, 15);
            this.lblTransactions.Size = new System.Drawing.Size(280, 30);
            this.lblTransactions.Text = "মোট Transaction: 0 টি";

            this.panelStats.Controls.Add(this.lblTotalSales);
            this.panelStats.Controls.Add(this.lblTotalUnits);
            this.panelStats.Controls.Add(this.lblTransactions);

            // dgvReport
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReport.Location = new System.Drawing.Point(30, 250);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.Size = new System.Drawing.Size(980, 430);
            this.dgvReport.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold);
            this.dgvReport.DefaultCellStyle.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.dgvReport.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);

            // UC_S_DailyReport
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnToday);
            this.Controls.Add(this.panelStats);
            this.Controls.Add(this.dgvReport);
            this.Name = "UC_S_DailyReport";
            this.Size = new System.Drawing.Size(1060, 720);
            this.Load += new System.EventHandler(this.UC_S_DailyReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.panelStats.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private Guna.UI2.WinForms.Guna2Button btnLoad;
        private Guna.UI2.WinForms.Guna2Button btnToday;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.Label lblTotalUnits;
        private System.Windows.Forms.Label lblTransactions;
        private System.Windows.Forms.DataGridView dgvReport;
    }
}
