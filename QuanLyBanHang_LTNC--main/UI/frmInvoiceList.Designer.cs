namespace UI
{
    partial class frmInvoiceList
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
            dgvInvoices = new DataGridView();
            label1 = new Label();
            btnDong = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).BeginInit();
            SuspendLayout();
            // 
            // dgvInvoices
            // 
            dgvInvoices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInvoices.Location = new Point(21, 182);
            dgvInvoices.Name = "dgvInvoices";
            dgvInvoices.RowHeadersWidth = 62;
            dgvInvoices.Size = new Size(1271, 631);
            dgvInvoices.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(525, 36);
            label1.Name = "label1";
            label1.Size = new Size(334, 38);
            label1.TabIndex = 1;
            label1.Text = "DANH SÁCH HÓA ĐƠN ";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnDong
            // 
            btnDong.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDong.Location = new Point(990, 55);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(222, 81);
            btnDong.TabIndex = 2;
            btnDong.Text = "Đóng ";
            btnDong.UseVisualStyleBackColor = true;
            btnDong.Click += btnDong_Click;
            // 
            // frmInvoiceList
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1304, 825);
            Controls.Add(btnDong);
            Controls.Add(label1);
            Controls.Add(dgvInvoices);
            Name = "frmInvoiceList";
            Text = "frmInvoiceList";
            Load += frmInvoiceList_Load;
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvInvoices;
        private Label label1;
        private Button btnDong;
    }
}