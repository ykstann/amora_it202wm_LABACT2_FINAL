namespace amora_it202wm_LABACT2_FINAL
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblItemCode = new System.Windows.Forms.Label();
            this.lblItemName = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblLocationFound = new System.Windows.Forms.Label();
            this.lblDateReported = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtItemCode = new System.Windows.Forms.TextBox();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtLocationFound = new System.Windows.Forms.TextBox();
            this.dtpDateReported = new System.Windows.Forms.DateTimePicker();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.grpQR = new System.Windows.Forms.GroupBox();
            this.picQRCode = new System.Windows.Forms.PictureBox();
            this.btnGenerateQR = new System.Windows.Forms.Button();
            this.btnSaveQR = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.grpDashboard = new System.Windows.Forms.GroupBox();
            this.lblLostCount = new System.Windows.Forms.Label();
            this.lblFoundCount = new System.Windows.Forms.Label();
            this.lblClaimedCount = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();

            this.grpQR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQRCode)).BeginInit();
            this.grpDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlHeader.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.SuspendLayout();

    
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 60;
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(31, 73, 125);
            this.pnlHeader.Controls.Add(this.lblTitle);


            this.lblTitle.Text = "Smart Lost & Found QR Tracking System";
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);


            this.pnlLeft.Location = new System.Drawing.Point(10, 70);
            this.pnlLeft.Size = new System.Drawing.Size(370, 590);
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLeft.Controls.Add(this.lblItemCode);
            this.pnlLeft.Controls.Add(this.txtItemCode);
            this.pnlLeft.Controls.Add(this.lblItemName);
            this.pnlLeft.Controls.Add(this.txtItemName);
            this.pnlLeft.Controls.Add(this.lblDescription);
            this.pnlLeft.Controls.Add(this.txtDescription);
            this.pnlLeft.Controls.Add(this.lblLocationFound);
            this.pnlLeft.Controls.Add(this.txtLocationFound);
            this.pnlLeft.Controls.Add(this.lblDateReported);
            this.pnlLeft.Controls.Add(this.dtpDateReported);
            this.pnlLeft.Controls.Add(this.lblStatus);
            this.pnlLeft.Controls.Add(this.cmbStatus);
            this.pnlLeft.Controls.Add(this.btnAdd);
            this.pnlLeft.Controls.Add(this.btnUpdate);
            this.pnlLeft.Controls.Add(this.btnDelete);
            this.pnlLeft.Controls.Add(this.btnLoad);
            this.pnlLeft.Controls.Add(this.grpQR);

            this.lblItemCode.Text = "Item Code:";
            this.lblItemCode.Location = new System.Drawing.Point(10, 15);
            this.lblItemCode.AutoSize = true;

       
            this.txtItemCode.Location = new System.Drawing.Point(130, 13);
            this.txtItemCode.Size = new System.Drawing.Size(220, 24);
            this.txtItemCode.ReadOnly = true;
            this.txtItemCode.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);

     
            this.lblItemName.Text = "Item Name:";
            this.lblItemName.Location = new System.Drawing.Point(10, 53);
            this.lblItemName.AutoSize = true;

           
            this.txtItemName.Location = new System.Drawing.Point(130, 51);
            this.txtItemName.Size = new System.Drawing.Size(220, 24);

         
            this.lblDescription.Text = "Description:";
            this.lblDescription.Location = new System.Drawing.Point(10, 91);
            this.lblDescription.AutoSize = true;

      
            this.txtDescription.Location = new System.Drawing.Point(130, 89);
            this.txtDescription.Size = new System.Drawing.Size(220, 24);

          
            this.lblLocationFound.Text = "Location Found:";
            this.lblLocationFound.Location = new System.Drawing.Point(10, 129);
            this.lblLocationFound.AutoSize = true;

         
            this.txtLocationFound.Location = new System.Drawing.Point(130, 127);
            this.txtLocationFound.Size = new System.Drawing.Size(220, 24);

         
            this.lblDateReported.Text = "Date Reported:";
            this.lblDateReported.Location = new System.Drawing.Point(10, 167);
            this.lblDateReported.AutoSize = true;

       
            this.dtpDateReported.Location = new System.Drawing.Point(130, 165);
            this.dtpDateReported.Size = new System.Drawing.Size(220, 24);
            this.dtpDateReported.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            this.lblStatus.Text = "Status:";
            this.lblStatus.Location = new System.Drawing.Point(10, 205);
            this.lblStatus.AutoSize = true;

    
            this.cmbStatus.Location = new System.Drawing.Point(130, 203);
            this.cmbStatus.Size = new System.Drawing.Size(220, 24);
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;


            this.btnAdd.Text = "Add";
            this.btnAdd.Location = new System.Drawing.Point(10, 253);
            this.btnAdd.Size = new System.Drawing.Size(80, 32);
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(92, 184, 92);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
   

            this.btnUpdate.Text = "Update";
            this.btnUpdate.Location = new System.Drawing.Point(100, 253);
            this.btnUpdate.Size = new System.Drawing.Size(80, 32);
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(91, 192, 222);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

        
            this.btnDelete.Text = "Delete";
            this.btnDelete.Location = new System.Drawing.Point(190, 253);
            this.btnDelete.Size = new System.Drawing.Size(80, 32);
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(217, 83, 79);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

        
            this.btnLoad.Text = "Load / Refresh";
            this.btnLoad.Location = new System.Drawing.Point(10, 295);
            this.btnLoad.Size = new System.Drawing.Size(340, 32);
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(31, 73, 125);
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.FlatAppearance.BorderSize = 0;
            this.btnLoad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLoad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
   

            this.grpQR.Text = "QR Code";
            this.grpQR.Location = new System.Drawing.Point(10, 340);
            this.grpQR.Size = new System.Drawing.Size(348, 220);
            this.grpQR.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpQR.Controls.Add(this.picQRCode);
            this.grpQR.Controls.Add(this.btnGenerateQR);
            this.grpQR.Controls.Add(this.btnSaveQR);

           
            this.picQRCode.Location = new System.Drawing.Point(10, 25);
            this.picQRCode.Size = new System.Drawing.Size(160, 160);
            this.picQRCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picQRCode.BackColor = System.Drawing.Color.White;
            this.picQRCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            
            this.btnGenerateQR.Text = "Generate QR";
            this.btnGenerateQR.Location = new System.Drawing.Point(180, 25);
            this.btnGenerateQR.Size = new System.Drawing.Size(155, 36);
            this.btnGenerateQR.BackColor = System.Drawing.Color.FromArgb(51, 122, 183);
            this.btnGenerateQR.ForeColor = System.Drawing.Color.White;
            this.btnGenerateQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateQR.FlatAppearance.BorderSize = 0;
            this.btnGenerateQR.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGenerateQR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateQR.Click += new System.EventHandler(this.btnGenerateQR_Click);

          
            this.btnSaveQR.Text = "Save QR Image";
            this.btnSaveQR.Location = new System.Drawing.Point(180, 70);
            this.btnSaveQR.Size = new System.Drawing.Size(155, 36);
            this.btnSaveQR.BackColor = System.Drawing.Color.FromArgb(102, 102, 102);
            this.btnSaveQR.ForeColor = System.Drawing.Color.White;
            this.btnSaveQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveQR.FlatAppearance.BorderSize = 0;
            this.btnSaveQR.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveQR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveQR.Click += new System.EventHandler(this.btnSaveQR_Click);

            
            this.pnlRight.Location = new System.Drawing.Point(390, 70);
            this.pnlRight.Size = new System.Drawing.Size(700, 590);
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRight.Controls.Add(this.grpDashboard);
            this.pnlRight.Controls.Add(this.lblSearch);
            this.pnlRight.Controls.Add(this.txtSearch);
            this.pnlRight.Controls.Add(this.dataGridView1);

         
            this.grpDashboard.Text = "Dashboard";
            this.grpDashboard.Location = new System.Drawing.Point(10, 10);
            this.grpDashboard.Size = new System.Drawing.Size(675, 60);
            this.grpDashboard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDashboard.Controls.Add(this.lblLostCount);
            this.grpDashboard.Controls.Add(this.lblFoundCount);
            this.grpDashboard.Controls.Add(this.lblClaimedCount);

          
            this.lblLostCount.Text = "Lost: 0";
            this.lblLostCount.Location = new System.Drawing.Point(20, 25);
            this.lblLostCount.AutoSize = true;
            this.lblLostCount.ForeColor = System.Drawing.Color.DarkRed;
            this.lblLostCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

         
            this.lblFoundCount.Text = "Found: 0";
            this.lblFoundCount.Location = new System.Drawing.Point(200, 25);
            this.lblFoundCount.AutoSize = true;
            this.lblFoundCount.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblFoundCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

         
            this.lblClaimedCount.Text = "Claimed: 0";
            this.lblClaimedCount.Location = new System.Drawing.Point(400, 25);
            this.lblClaimedCount.AutoSize = true;
            this.lblClaimedCount.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblClaimedCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

           
            this.lblSearch.Text = "Search:";
            this.lblSearch.Location = new System.Drawing.Point(10, 82);
            this.lblSearch.AutoSize = true;

         
            this.txtSearch.Location = new System.Drawing.Point(65, 80);
            this.txtSearch.Size = new System.Drawing.Size(620, 24);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

         
            this.dataGridView1.Location = new System.Drawing.Point(10, 115);
            this.dataGridView1.Size = new System.Drawing.Size(675, 460);
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(31, 73, 125);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);

           
            this.Text = "Smart Lost & Found QR Tracking System";
            this.Size = new System.Drawing.Size(1110, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1110, 700);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlRight);

            this.grpQR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picQRCode)).EndInit();
            this.grpDashboard.ResumeLayout(false);
            this.grpDashboard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblItemCode;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblLocationFound;
        private System.Windows.Forms.Label lblDateReported;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtItemCode;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtLocationFound;
        private System.Windows.Forms.DateTimePicker dtpDateReported;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.GroupBox grpQR;
        private System.Windows.Forms.PictureBox picQRCode;
        private System.Windows.Forms.Button btnGenerateQR;
        private System.Windows.Forms.Button btnSaveQR;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.GroupBox grpDashboard;
        private System.Windows.Forms.Label lblLostCount;
        private System.Windows.Forms.Label lblFoundCount;
        private System.Windows.Forms.Label lblClaimedCount;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}