namespace UI
{
    partial class frmMain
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
            label1 = new Label();
            btnCategory = new Button();
            btnProduct = new Button();
            btnCustomer = new Button();
            btnInvoice = new Button();
            btnMoneyReport = new Button();
            btnStaff = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.GradientInactiveCaption;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.HotTrack;
            label1.Location = new Point(57, 42);
            label1.Name = "label1";
            label1.Size = new Size(516, 45);
            label1.TabIndex = 0;
            label1.Text = "HỆ THỐNG QUẢN LÝ BÁN HÀNG";
            // 
            // btnCategory
            // 
            btnCategory.BackColor = SystemColors.GradientInactiveCaption;
            btnCategory.FlatStyle = FlatStyle.Popup;
            btnCategory.Location = new Point(80, 132);
            btnCategory.Name = "btnCategory";
            btnCategory.Size = new Size(185, 83);
            btnCategory.TabIndex = 1;
            btnCategory.Text = "Quản lý danh mục sản phẩm";
            btnCategory.UseVisualStyleBackColor = false;
            btnCategory.Click += btnCategory_Click;
            // 
            // btnProduct
            // 
            btnProduct.BackColor = SystemColors.ButtonHighlight;
            btnProduct.Location = new Point(80, 254);
            btnProduct.Name = "btnProduct";
            btnProduct.Size = new Size(185, 79);
            btnProduct.TabIndex = 2;
            btnProduct.Text = "Quản lý sản phẩm";
            btnProduct.UseVisualStyleBackColor = false;
            btnProduct.Click += btnProduct_Click;
            // 
            // btnCustomer
            // 
            btnCustomer.BackColor = SystemColors.GradientInactiveCaption;
            btnCustomer.FlatStyle = FlatStyle.Popup;
            btnCustomer.Location = new Point(344, 254);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(183, 79);
            btnCustomer.TabIndex = 3;
            btnCustomer.Text = "Quản lý khách hàng";
            btnCustomer.UseVisualStyleBackColor = false;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // btnInvoice
            // 
            btnInvoice.BackColor = SystemColors.GradientInactiveCaption;
            btnInvoice.FlatStyle = FlatStyle.Popup;
            btnInvoice.Location = new Point(80, 377);
            btnInvoice.Name = "btnInvoice";
            btnInvoice.Size = new Size(183, 79);
            btnInvoice.TabIndex = 4;
            btnInvoice.Text = "Quản lý hóa đơn";
            btnInvoice.UseVisualStyleBackColor = false;
            btnInvoice.Click += btnInvoice_Click;
            // 
            // btnMoneyReport
            // 
            btnMoneyReport.BackColor = SystemColors.ButtonHighlight;
            btnMoneyReport.Location = new Point(344, 377);
            btnMoneyReport.Name = "btnMoneyReport";
            btnMoneyReport.Size = new Size(185, 79);
            btnMoneyReport.TabIndex = 5;
            btnMoneyReport.Text = "Báo cáo doanh thu";
            btnMoneyReport.UseVisualStyleBackColor = false;
            btnMoneyReport.Click += btnMoneyReport_Click;
            // 
            // btnStaff
            // 
            btnStaff.BackColor = SystemColors.ButtonHighlight;
            btnStaff.Location = new Point(346, 132);
            btnStaff.Name = "btnStaff";
            btnStaff.Size = new Size(183, 83);
            btnStaff.TabIndex = 6;
            btnStaff.Text = "Quản lý nhân viên ";
            btnStaff.UseVisualStyleBackColor = false;
            btnStaff.Click += btnStaff_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.shop;
            ClientSize = new Size(625, 516);
            Controls.Add(btnStaff);
            Controls.Add(btnMoneyReport);
            Controls.Add(btnInvoice);
            Controls.Add(btnCustomer);
            Controls.Add(btnProduct);
            Controls.Add(btnCategory);
            Controls.Add(label1);
            Name = "frmMain";
            Text = "frmMain";
            Load += frmMain_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnCategory;
        private Button btnProduct;
        private Button btnCustomer;
        private Button btnInvoice;
        private Button btnMoneyReport;
        private Button btnStaff;
    }
}