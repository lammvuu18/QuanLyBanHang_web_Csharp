namespace UI
{
    partial class frmStaff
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
            label3 = new Label();
            txtSearch = new TextBox();
            label2 = new Label();
            btnClear = new Button();
            btnSearch = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtPhone = new TextBox();
            txtFullName = new TextBox();
            lblPhone = new Label();
            lblFullName = new Label();
            txtStaffId = new TextBox();
            lblCustomerId = new Label();
            dgvStaff = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvStaff).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(501, 24);
            label3.Name = "label3";
            label3.Size = new Size(304, 38);
            label3.TabIndex = 36;
            label3.Text = "QUẢN LÝ NHÂN VIÊN";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(311, 273);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(524, 31);
            txtSearch.TabIndex = 35;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(46, 279);
            label2.Name = "label2";
            label2.Size = new Size(200, 25);
            label2.TabIndex = 34;
            label2.Text = "Tìm theo Tên/SDT/Email";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(1094, 184);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(135, 65);
            btnClear.TabIndex = 33;
            btnClear.Text = "Làm mới";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(892, 286);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(337, 46);
            btnSearch.TabIndex = 32;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(892, 184);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(135, 65);
            btnDelete.TabIndex = 31;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(1094, 84);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(135, 65);
            btnUpdate.TabIndex = 30;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(892, 84);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(135, 65);
            btnAdd.TabIndex = 29;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(622, 104);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(213, 31);
            txtEmail.TabIndex = 26;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(483, 107);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 25);
            lblEmail.TabIndex = 25;
            lblEmail.Text = "Email";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(622, 184);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(213, 31);
            txtPhone.TabIndex = 24;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(219, 181);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(213, 31);
            txtFullName.TabIndex = 23;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(479, 184);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(117, 25);
            lblPhone.TabIndex = 22;
            lblPhone.Text = "Số điện thoại";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(46, 181);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(119, 25);
            lblFullName.TabIndex = 21;
            lblFullName.Text = "Tên nhân viên";
            // 
            // txtStaffId
            // 
            txtStaffId.Location = new Point(219, 105);
            txtStaffId.Name = "txtStaffId";
            txtStaffId.ReadOnly = true;
            txtStaffId.Size = new Size(213, 31);
            txtStaffId.TabIndex = 20;
            // 
            // lblCustomerId
            // 
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(46, 108);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(118, 25);
            lblCustomerId.TabIndex = 19;
            lblCustomerId.Text = "Mã nhân viên";
            // 
            // dgvStaff
            // 
            dgvStaff.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStaff.Dock = DockStyle.Bottom;
            dgvStaff.Location = new Point(0, 369);
            dgvStaff.Name = "dgvStaff";
            dgvStaff.RowHeadersWidth = 62;
            dgvStaff.Size = new Size(1283, 449);
            dgvStaff.TabIndex = 37;
            dgvStaff.CellClick += dgvStaff_CellClick;
            // 
            // frmStaff
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1283, 818);
            Controls.Add(dgvStaff);
            Controls.Add(label3);
            Controls.Add(txtSearch);
            Controls.Add(label2);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtPhone);
            Controls.Add(txtFullName);
            Controls.Add(lblPhone);
            Controls.Add(lblFullName);
            Controls.Add(txtStaffId);
            Controls.Add(lblCustomerId);
            Name = "frmStaff";
            Text = "frmStaff";
            Load += frmStaff_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStaff).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private TextBox txtSearch;
        private Label label2;
        private Button btnClear;
        private Button btnSearch;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private TextBox txtEmail;
        private Label lblEmail;
        private TextBox txtPhone;
        private TextBox txtFullName;
        private Label lblPhone;
        private Label lblFullName;
        private TextBox txtStaffId;
        private Label lblCustomerId;
        private DataGridView dgvStaff;
    }
}