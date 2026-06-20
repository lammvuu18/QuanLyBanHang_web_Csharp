namespace UI
{
    partial class frmInvoice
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            lblInvoiceId = new Label();
            txtInvoiceId = new TextBox();
            cboCustomer = new ComboBox();
            cboStaff = new ComboBox();
            lblCustomer = new Label();
            lblStaff = new Label();
            dtpInvoiceDate = new DateTimePicker();
            lblInvoiceDate = new Label();
            cboProduct = new ComboBox();
            txtPrice = new TextBox();
            nudQuantity = new NumericUpDown();
            btnAddProduct = new Button();
            lblProduct = new Label();
            lblPrice = new Label();
            lblQuantity = new Label();
            dgvInvoiceDetails = new DataGridView();
            ProductId = new DataGridViewTextBoxColumn();
            ProductName = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            txtTotalAmount = new TextBox();
            lblTotalAmount = new Label();
            btnSaveInvoice = new Button();
            btnInvoiceList = new Button();
            label1 = new Label();
            txtStock = new TextBox();
            label2 = new Label();
            btnXoaSp = new Button();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInvoiceDetails).BeginInit();
            SuspendLayout();
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // lblInvoiceId
            // 
            lblInvoiceId.AutoSize = true;
            lblInvoiceId.Location = new Point(46, 30);
            lblInvoiceId.Name = "lblInvoiceId";
            lblInvoiceId.Size = new Size(109, 25);
            lblInvoiceId.TabIndex = 0;
            lblInvoiceId.Text = "Mã hóa đơn";
            // 
            // txtInvoiceId
            // 
            txtInvoiceId.Location = new Point(187, 27);
            txtInvoiceId.Name = "txtInvoiceId";
            txtInvoiceId.ReadOnly = true;
            txtInvoiceId.Size = new Size(182, 31);
            txtInvoiceId.TabIndex = 1;
            // 
            // cboCustomer
            // 
            cboCustomer.FormattingEnabled = true;
            cboCustomer.Location = new Point(187, 84);
            cboCustomer.Name = "cboCustomer";
            cboCustomer.Size = new Size(182, 33);
            cboCustomer.TabIndex = 2;
            // 
            // cboStaff
            // 
            cboStaff.FormattingEnabled = true;
            cboStaff.Location = new Point(583, 84);
            cboStaff.Name = "cboStaff";
            cboStaff.Size = new Size(182, 33);
            cboStaff.TabIndex = 3;
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(46, 92);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(105, 25);
            lblCustomer.TabIndex = 4;
            lblCustomer.Text = "Chọn khách";
            // 
            // lblStaff
            // 
            lblStaff.AutoSize = true;
            lblStaff.Location = new Point(414, 87);
            lblStaff.Name = "lblStaff";
            lblStaff.Size = new Size(140, 25);
            lblStaff.TabIndex = 5;
            lblStaff.Text = "Chọn nhân viên ";
            // 
            // dtpInvoiceDate
            // 
            dtpInvoiceDate.Location = new Point(583, 24);
            dtpInvoiceDate.Name = "dtpInvoiceDate";
            dtpInvoiceDate.Size = new Size(300, 31);
            dtpInvoiceDate.TabIndex = 6;
            // 
            // lblInvoiceDate
            // 
            lblInvoiceDate.AutoSize = true;
            lblInvoiceDate.Location = new Point(414, 27);
            lblInvoiceDate.Name = "lblInvoiceDate";
            lblInvoiceDate.Size = new Size(89, 25);
            lblInvoiceDate.TabIndex = 7;
            lblInvoiceDate.Text = "Ngày bán";
            // 
            // cboProduct
            // 
            cboProduct.FormattingEnabled = true;
            cboProduct.Location = new Point(583, 153);
            cboProduct.Name = "cboProduct";
            cboProduct.Size = new Size(182, 33);
            cboProduct.TabIndex = 8;
            cboProduct.SelectedIndexChanged += cboProduct_SelectedIndexChanged;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(583, 289);
            txtPrice.Name = "txtPrice";
            txtPrice.ReadOnly = true;
            txtPrice.Size = new Size(182, 31);
            txtPrice.TabIndex = 9;
            // 
            // nudQuantity
            // 
            nudQuantity.BackColor = SystemColors.ButtonHighlight;
            nudQuantity.Location = new Point(585, 223);
            nudQuantity.Name = "nudQuantity";
            nudQuantity.ReadOnly = true;
            nudQuantity.Size = new Size(180, 31);
            nudQuantity.TabIndex = 10;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Location = new Point(59, 181);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(186, 73);
            btnAddProduct.TabIndex = 11;
            btnAddProduct.Text = "Thêm sản phẩm";
            btnAddProduct.UseVisualStyleBackColor = true;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Location = new Point(414, 157);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(137, 25);
            lblProduct.TabIndex = 12;
            lblProduct.Text = "Chọn sản phẩm";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(414, 289);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(71, 25);
            lblPrice.TabIndex = 13;
            lblPrice.Text = "Giá tiền";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(414, 223);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(85, 25);
            lblQuantity.TabIndex = 14;
            lblQuantity.Text = "Số lượng";
            // 
            // dgvInvoiceDetails
            // 
            dgvInvoiceDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInvoiceDetails.Columns.AddRange(new DataGridViewColumn[] { ProductId, ProductName, Quantity, Price, Total });
            dgvInvoiceDetails.Dock = DockStyle.Bottom;
            dgvInvoiceDetails.Location = new Point(0, 410);
            dgvInvoiceDetails.Name = "dgvInvoiceDetails";
            dgvInvoiceDetails.RowHeadersWidth = 62;
            dgvInvoiceDetails.Size = new Size(1297, 373);
            dgvInvoiceDetails.TabIndex = 15;
            dgvInvoiceDetails.CellContentClick += dataGridView1_CellContentClick;
            // 
            // ProductId
            // 
            ProductId.HeaderText = "Mã sản phẩm ";
            ProductId.MinimumWidth = 8;
            ProductId.Name = "ProductId";
            ProductId.ReadOnly = true;
            ProductId.Visible = false;
            ProductId.Width = 150;
            // 
            // ProductName
            // 
            ProductName.HeaderText = "Tên sản phẩm ";
            ProductName.MinimumWidth = 8;
            ProductName.Name = "ProductName";
            ProductName.ReadOnly = true;
            ProductName.Width = 150;
            // 
            // Quantity
            // 
            Quantity.HeaderText = "Số lượng ";
            Quantity.MinimumWidth = 8;
            Quantity.Name = "Quantity";
            Quantity.Width = 150;
            // 
            // Price
            // 
            dataGridViewCellStyle1.Format = "N0";
            Price.DefaultCellStyle = dataGridViewCellStyle1;
            Price.HeaderText = "Giá tiền ";
            Price.MinimumWidth = 8;
            Price.Name = "Price";
            Price.Width = 150;
            // 
            // Total
            // 
            dataGridViewCellStyle2.Format = "N0";
            Total.DefaultCellStyle = dataGridViewCellStyle2;
            Total.HeaderText = "Thành tiền ";
            Total.MinimumWidth = 8;
            Total.Name = "Total";
            Total.ReadOnly = true;
            Total.Width = 150;
            // 
            // txtTotalAmount
            // 
            txtTotalAmount.Location = new Point(583, 348);
            txtTotalAmount.Name = "txtTotalAmount";
            txtTotalAmount.ReadOnly = true;
            txtTotalAmount.Size = new Size(300, 31);
            txtTotalAmount.TabIndex = 16;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(414, 354);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(111, 25);
            lblTotalAmount.TabIndex = 17;
            lblTotalAmount.Text = "Tổng số tiền";
            lblTotalAmount.Click += lblTotalAmount_Click;
            // 
            // btnSaveInvoice
            // 
            btnSaveInvoice.Location = new Point(989, 223);
            btnSaveInvoice.Name = "btnSaveInvoice";
            btnSaveInvoice.Size = new Size(233, 65);
            btnSaveInvoice.TabIndex = 18;
            btnSaveInvoice.Text = "Lưu hóa đơn";
            btnSaveInvoice.UseVisualStyleBackColor = true;
            btnSaveInvoice.Click += btnSaveInvoice_Click;
            // 
            // btnInvoiceList
            // 
            btnInvoiceList.Location = new Point(989, 306);
            btnInvoiceList.Name = "btnInvoiceList";
            btnInvoiceList.Size = new Size(233, 73);
            btnInvoiceList.TabIndex = 19;
            btnInvoiceList.Text = "Xem danh sách hóa đơn";
            btnInvoiceList.UseVisualStyleBackColor = true;
            btnInvoiceList.Click += btnInvoiceList_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(961, 24);
            label1.Name = "label1";
            label1.Size = new Size(281, 38);
            label1.TabIndex = 20;
            label1.Text = "QUẢN LÝ HÓA ĐƠN";
            // 
            // txtStock
            // 
            txtStock.Location = new Point(999, 155);
            txtStock.Name = "txtStock";
            txtStock.ReadOnly = true;
            txtStock.Size = new Size(182, 31);
            txtStock.TabIndex = 21;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(830, 158);
            label2.Name = "label2";
            label2.Size = new Size(160, 25);
            label2.TabIndex = 22;
            label2.Text = "Tồn kho sản phẩm";
            // 
            // btnXoaSp
            // 
            btnXoaSp.Location = new Point(59, 289);
            btnXoaSp.Name = "btnXoaSp";
            btnXoaSp.Size = new Size(186, 73);
            btnXoaSp.TabIndex = 23;
            btnXoaSp.Text = "Xóa sản phẩm";
            btnXoaSp.UseVisualStyleBackColor = true;
            btnXoaSp.Click += btnXoaSp_Click;
            // 
            // frmInvoice
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Menu;
            ClientSize = new Size(1297, 783);
            Controls.Add(btnXoaSp);
            Controls.Add(label2);
            Controls.Add(txtStock);
            Controls.Add(label1);
            Controls.Add(btnInvoiceList);
            Controls.Add(btnSaveInvoice);
            Controls.Add(lblTotalAmount);
            Controls.Add(txtTotalAmount);
            Controls.Add(dgvInvoiceDetails);
            Controls.Add(lblQuantity);
            Controls.Add(lblPrice);
            Controls.Add(lblProduct);
            Controls.Add(btnAddProduct);
            Controls.Add(nudQuantity);
            Controls.Add(txtPrice);
            Controls.Add(cboProduct);
            Controls.Add(lblInvoiceDate);
            Controls.Add(dtpInvoiceDate);
            Controls.Add(lblStaff);
            Controls.Add(lblCustomer);
            Controls.Add(cboStaff);
            Controls.Add(cboCustomer);
            Controls.Add(txtInvoiceId);
            Controls.Add(lblInvoiceId);
            Name = "frmInvoice";
            Text = "frmInvoice";
            Load += frmInvoice_Load;
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInvoiceDetails).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Label lblInvoiceId;
        private TextBox txtInvoiceId;
        private ComboBox cboCustomer;
        private ComboBox cboStaff;
        private Label lblCustomer;
        private Label lblStaff;
        private DateTimePicker dtpInvoiceDate;
        private Label lblInvoiceDate;
        private ComboBox cboProduct;
        private TextBox txtPrice;
        private NumericUpDown nudQuantity;
        private Button btnAddProduct;
        private Label lblProduct;
        private Label lblPrice;
        private Label lblQuantity;
        private DataGridView dgvInvoiceDetails;
        private TextBox txtTotalAmount;
        private Label lblTotalAmount;
        private Button btnSaveInvoice;
        private Button btnInvoiceList;
        private DataGridViewTextBoxColumn ProductId;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn Total;
        private Label label1;
        private TextBox txtStock;
        private Label label2;
        private Button btnXoaSp;
    }
}