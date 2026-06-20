namespace UI
{
    partial class frmMoneyReport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            btnReportByDate = new Button();
            btnReportByMonth = new Button();
            cboYear = new ComboBox();
            dgvIncome = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            btnExcel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvIncome).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // dtpFrom
            // 
            dtpFrom.Location = new Point(125, 45);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(300, 31);
            dtpFrom.TabIndex = 0;
            // 
            // dtpTo
            // 
            dtpTo.Location = new Point(125, 125);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(300, 31);
            dtpTo.TabIndex = 1;
            // 
            // btnReportByDate
            // 
            btnReportByDate.BackColor = SystemColors.ButtonFace;
            btnReportByDate.Location = new Point(125, 207);
            btnReportByDate.Name = "btnReportByDate";
            btnReportByDate.Size = new Size(194, 84);
            btnReportByDate.TabIndex = 2;
            btnReportByDate.Text = "Báo cáo doanh thu theo ngày ";
            btnReportByDate.UseVisualStyleBackColor = false;
            btnReportByDate.Click += btnReportByDate_Click;
            // 
            // btnReportByMonth
            // 
            btnReportByMonth.BackColor = SystemColors.ButtonFace;
            btnReportByMonth.Location = new Point(85, 141);
            btnReportByMonth.Name = "btnReportByMonth";
            btnReportByMonth.Size = new Size(194, 84);
            btnReportByMonth.TabIndex = 3;
            btnReportByMonth.Text = "Báo cáo doanh thu theo tháng";
            btnReportByMonth.UseVisualStyleBackColor = false;
            btnReportByMonth.Click += btnReportByMonth_Click;
            // 
            // cboYear
            // 
            cboYear.FormattingEnabled = true;
            cboYear.Location = new Point(149, 60);
            cboYear.Name = "cboYear";
            cboYear.Size = new Size(182, 33);
            cboYear.TabIndex = 4;
            cboYear.Text = "Năm";
            // 
            // dgvIncome
            // 
            dgvIncome.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIncome.Dock = DockStyle.Bottom;
            dgvIncome.Location = new Point(0, 407);
            dgvIncome.Name = "dgvIncome";
            dgvIncome.RowHeadersWidth = 62;
            dgvIncome.Size = new Size(1296, 411);
            dgvIncome.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 50);
            label1.Name = "label1";
            label1.Size = new Size(98, 25);
            label1.TabIndex = 6;
            label1.Text = "Bắt đầu từ:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(68, 125);
            label2.Name = "label2";
            label2.Size = new Size(48, 25);
            label2.TabIndex = 7;
            label2.Text = "Đến:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 60);
            label3.Name = "label3";
            label3.Size = new Size(94, 25);
            label3.TabIndex = 8;
            label3.Text = "Chọn năm";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(501, 9);
            label4.Name = "label4";
            label4.Size = new Size(320, 38);
            label4.TabIndex = 9;
            label4.Text = "BÁO CÁO DOANH THU";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ControlLightLight;
            groupBox1.Controls.Add(cboYear);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnReportByMonth);
            groupBox1.Location = new Point(649, 127);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(358, 251);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Doanh thu theo tháng";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.ControlLightLight;
            groupBox2.Controls.Add(dtpTo);
            groupBox2.Controls.Add(dtpFrom);
            groupBox2.Controls.Add(btnReportByDate);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.ForeColor = SystemColors.ActiveCaptionText;
            groupBox2.Location = new Point(70, 61);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(463, 317);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            groupBox2.Text = "Doanh thu theo ngày";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // btnExcel
            // 
            btnExcel.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExcel.Location = new Point(1109, 307);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(142, 71);
            btnExcel.TabIndex = 12;
            btnExcel.Text = "Xuất Excel";
            btnExcel.UseVisualStyleBackColor = true;
            btnExcel.Click += btnExcel_Click;
            // 
            // frmMoneyReport
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1296, 818);
            Controls.Add(btnExcel);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label4);
            Controls.Add(dgvIncome);
            Name = "frmMoneyReport";
            Text = "frmMoneyReport";
            Load += frmMoneyReport_Load;
            ((System.ComponentModel.ISupportInitialize)dgvIncome).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private Button btnReportByDate;
        private Button btnReportByMonth;
        private ComboBox cboYear;
        private DataGridView dgvIncome;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button btnExcel;
    }
}