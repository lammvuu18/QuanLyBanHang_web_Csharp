namespace UI
{
    partial class frmCategory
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
            dgvCategory = new DataGridView();
            lblCategoryId = new Label();
            txtCategoryId = new TextBox();
            lblCategoryName = new Label();
            lblDescription = new Label();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnTim = new Button();
            txtSearch = new TextBox();
            lblTim = new Label();
            label1 = new Label();
            btnLamMoi = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCategory).BeginInit();
            SuspendLayout();
            // 
            // dgvCategory
            // 
            dgvCategory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategory.Location = new Point(0, 60);
            dgvCategory.Name = "dgvCategory";
            dgvCategory.RowHeadersWidth = 62;
            dgvCategory.Size = new Size(1258, 516);
            dgvCategory.TabIndex = 0;
            dgvCategory.CellClick += dgvCategory_CellClick_1;
            // 
            // lblCategoryId
            // 
            lblCategoryId.AutoSize = true;
            lblCategoryId.Location = new Point(38, 598);
            lblCategoryId.Name = "lblCategoryId";
            lblCategoryId.Size = new Size(121, 25);
            lblCategoryId.TabIndex = 1;
            lblCategoryId.Text = "Mã danh mục";
            lblCategoryId.Click += label1_Click;
            // 
            // txtCategoryId
            // 
            txtCategoryId.Location = new Point(203, 598);
            txtCategoryId.Name = "txtCategoryId";
            txtCategoryId.ReadOnly = true;
            txtCategoryId.Size = new Size(150, 31);
            txtCategoryId.TabIndex = 2;
            // 
            // lblCategoryName
            // 
            lblCategoryName.AutoSize = true;
            lblCategoryName.Location = new Point(37, 665);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(122, 25);
            lblCategoryName.TabIndex = 3;
            lblCategoryName.Text = "Tên danh mục";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(38, 725);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(59, 25);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Mô tả";
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(203, 659);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(345, 31);
            txtCategoryName.TabIndex = 5;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(203, 725);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(345, 31);
            txtDescription.TabIndex = 6;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(617, 610);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(162, 64);
            btnThem.TabIndex = 7;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(617, 737);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(162, 64);
            btnSua.TabIndex = 8;
            btnSua.Text = "Sửa/Cập nhật";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(826, 610);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(162, 64);
            btnXoa.TabIndex = 9;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(826, 737);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(162, 64);
            btnTim.TabIndex = 10;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(203, 786);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(345, 31);
            txtSearch.TabIndex = 11;
            // 
            // lblTim
            // 
            lblTim.AutoSize = true;
            lblTim.Location = new Point(37, 789);
            lblTim.Name = "lblTim";
            lblTim.Size = new Size(141, 25);
            lblTim.TabIndex = 12;
            lblTim.Text = "Điền tên cần tìm";
            lblTim.Click += label1_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(412, 9);
            label1.Name = "label1";
            label1.Size = new Size(461, 38);
            label1.TabIndex = 13;
            label1.Text = "QUẢN LÝ DANH MỤC SẢN PHẨM";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(1051, 674);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(162, 64);
            btnLamMoi.TabIndex = 14;
            btnLamMoi.Text = "Làm mới ";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // frmCategory
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1258, 844);
            Controls.Add(btnLamMoi);
            Controls.Add(label1);
            Controls.Add(lblTim);
            Controls.Add(txtSearch);
            Controls.Add(btnTim);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(txtDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(lblDescription);
            Controls.Add(lblCategoryName);
            Controls.Add(txtCategoryId);
            Controls.Add(lblCategoryId);
            Controls.Add(dgvCategory);
            Name = "frmCategory";
            Text = "frmCategory";
            Load += frmCategory_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCategory;
        private Label lblCategoryId;
        private TextBox txtCategoryId;
        private Label lblCategoryName;
        private Label lblDescription;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnTim;
        private TextBox txtSearch;
        private Label lblTim;
        private Label label1;
        private Button btnLamMoi;
    }
}