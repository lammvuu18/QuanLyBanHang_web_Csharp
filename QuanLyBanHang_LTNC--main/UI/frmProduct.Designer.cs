namespace UI
{
    partial class frmProduct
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
            dgvProducts = new DataGridView();
            txtProductId = new TextBox();
            txtProductName = new TextBox();
            txtPrice = new TextBox();
            txtQuantity = new TextBox();
            txtDescription = new TextBox();
            txtTim = new TextBox();
            lblProductId = new Label();
            lblProductName = new Label();
            lblPrice = new Label();
            lblQuantity = new Label();
            lblDescription = new Label();
            lblSearch = new Label();
            cboCategory = new ComboBox();
            lblCategory = new Label();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnTim = new Button();
            label1 = new Label();
            btnLamMoi = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Dock = DockStyle.Bottom;
            dgvProducts.Location = new Point(0, 397);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowHeadersWidth = 62;
            dgvProducts.Size = new Size(1278, 412);
            dgvProducts.TabIndex = 0;
            dgvProducts.CellClick += dgvProducts_CellClick;
            // 
            // txtProductId
            // 
            txtProductId.Location = new Point(228, 98);
            txtProductId.Name = "txtProductId";
            txtProductId.ReadOnly = true;
            txtProductId.Size = new Size(215, 31);
            txtProductId.TabIndex = 1;
            txtProductId.TextChanged += textBox1_TextChanged;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(228, 167);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(215, 31);
            txtProductName.TabIndex = 2;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(228, 240);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(215, 31);
            txtPrice.TabIndex = 3;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(668, 97);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(215, 31);
            txtQuantity.TabIndex = 4;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(668, 167);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(215, 31);
            txtDescription.TabIndex = 5;
            // 
            // txtTim
            // 
            txtTim.Location = new Point(228, 334);
            txtTim.Name = "txtTim";
            txtTim.Size = new Size(655, 31);
            txtTim.TabIndex = 6;
            // 
            // lblProductId
            // 
            lblProductId.AutoSize = true;
            lblProductId.Location = new Point(72, 101);
            lblProductId.Name = "lblProductId";
            lblProductId.Size = new Size(113, 25);
            lblProductId.TabIndex = 7;
            lblProductId.Text = "ID sản phẩm";
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(72, 170);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(121, 25);
            lblProductName.TabIndex = 8;
            lblProductName.Text = "Tên sản phẩm";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(72, 240);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(37, 25);
            lblPrice.TabIndex = 9;
            lblPrice.Text = "Giá";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(512, 97);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(85, 25);
            lblQuantity.TabIndex = 10;
            lblQuantity.Text = "Số lượng";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(512, 167);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(59, 25);
            lblDescription.TabIndex = 11;
            lblDescription.Text = "Mô tả";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(72, 337);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(89, 25);
            lblSearch.TabIndex = 12;
            lblSearch.Text = "Tìm kiếm ";
            lblSearch.Click += lblSearch_Click;
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(668, 240);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(215, 33);
            cboCategory.TabIndex = 13;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(510, 243);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(138, 25);
            lblCategory.TabIndex = 14;
            lblCategory.Text = "Chọn danh mục";
            lblCategory.Click += lblCategory_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(968, 38);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(142, 52);
            btnThem.TabIndex = 15;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(968, 140);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(142, 52);
            btnSua.TabIndex = 16;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(968, 232);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(142, 52);
            btnXoa.TabIndex = 17;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(968, 329);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(142, 52);
            btnTim.TabIndex = 18;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(510, 19);
            label1.Name = "label1";
            label1.Size = new Size(297, 38);
            label1.TabIndex = 19;
            label1.Text = "QUẢN LÝ SẢN PHẨM";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(1150, 159);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(106, 106);
            btnLamMoi.TabIndex = 20;
            btnLamMoi.Text = "Làm mới ";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // frmProduct
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1278, 809);
            Controls.Add(btnLamMoi);
            Controls.Add(label1);
            Controls.Add(btnTim);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(lblCategory);
            Controls.Add(cboCategory);
            Controls.Add(lblSearch);
            Controls.Add(lblDescription);
            Controls.Add(lblQuantity);
            Controls.Add(lblPrice);
            Controls.Add(lblProductName);
            Controls.Add(lblProductId);
            Controls.Add(txtTim);
            Controls.Add(txtDescription);
            Controls.Add(txtQuantity);
            Controls.Add(txtPrice);
            Controls.Add(txtProductName);
            Controls.Add(txtProductId);
            Controls.Add(dgvProducts);
            Name = "frmProduct";
            Text = "frmProduct";
            Load += frmProduct_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProducts;
        private TextBox txtProductId;
        private TextBox txtProductName;
        private TextBox txtPrice;
        private TextBox txtQuantity;
        private TextBox txtDescription;
        private TextBox txtTim;
        private Label lblProductId;
        private Label lblProductName;
        private Label lblPrice;
        private Label lblQuantity;
        private Label lblDescription;
        private Label lblSearch;
        private ComboBox cboCategory;
        private Label lblCategory;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnTim;
        private Label label1;
        private Button btnLamMoi;
    }
}