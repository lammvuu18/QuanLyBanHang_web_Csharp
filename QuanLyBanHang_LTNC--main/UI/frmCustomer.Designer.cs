namespace UI
{
    partial class frmCustomer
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
            lblCustomerId = new Label();
            txtCustomerId = new TextBox();
            lblFullName = new Label();
            lblPhone = new Label();
            txtFullName = new TextBox();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            label1 = new Label();
            txtAddress = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            dgvCustomers = new DataGridView();
            label2 = new Label();
            txtSearch = new TextBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // lblCustomerId
            // 
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(60, 106);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(138, 25);
            lblCustomerId.TabIndex = 0;
            lblCustomerId.Text = "Mã khách hàng ";
            // 
            // txtCustomerId
            // 
            txtCustomerId.Location = new Point(233, 103);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(213, 31);
            txtCustomerId.TabIndex = 1;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(60, 179);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(134, 25);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Tên khách hàng";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(60, 251);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(117, 25);
            lblPhone.TabIndex = 3;
            lblPhone.Text = "Số điện thoại";
            lblPhone.Click += label1_Click;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(233, 179);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(213, 31);
            txtFullName.TabIndex = 4;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(233, 251);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(213, 31);
            txtPhone.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(497, 105);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 25);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(603, 105);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(213, 31);
            txtEmail.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(497, 179);
            label1.Name = "label1";
            label1.Size = new Size(65, 25);
            label1.TabIndex = 8;
            label1.Text = "Địa chỉ";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(603, 179);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(213, 31);
            txtAddress.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(906, 98);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(135, 65);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(1108, 98);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(135, 65);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(906, 198);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(135, 65);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(906, 310);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(337, 46);
            btnSearch.TabIndex = 13;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(1108, 198);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(135, 65);
            btnClear.TabIndex = 14;
            btnClear.Text = "Làm mới";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dgvCustomers
            // 
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Dock = DockStyle.Bottom;
            dgvCustomers.Location = new Point(0, 406);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.RowHeadersWidth = 62;
            dgvCustomers.Size = new Size(1301, 407);
            dgvCustomers.TabIndex = 15;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 331);
            label2.Name = "label2";
            label2.Size = new Size(200, 25);
            label2.TabIndex = 16;
            label2.Text = "Tìm theo Tên/SDT/Email";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(325, 325);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(524, 31);
            txtSearch.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(515, 22);
            label3.Name = "label3";
            label3.Size = new Size(334, 38);
            label3.TabIndex = 18;
            label3.Text = "QUẢN LÝ KHÁCH HÀNG";
            // 
            // frmCustomer
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1301, 813);
            Controls.Add(label3);
            Controls.Add(txtSearch);
            Controls.Add(label2);
            Controls.Add(dgvCustomers);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtAddress);
            Controls.Add(label1);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtPhone);
            Controls.Add(txtFullName);
            Controls.Add(lblPhone);
            Controls.Add(lblFullName);
            Controls.Add(txtCustomerId);
            Controls.Add(lblCustomerId);
            Name = "frmCustomer";
            Text = "frmCustomer";
            Load += frmCustomer_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCustomerId;
        private TextBox txtCustomerId;
        private Label lblFullName;
        private Label lblPhone;
        private TextBox txtFullName;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label label1;
        private TextBox txtAddress;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvCustomers;
        private Label label2;
        private TextBox txtSearch;
        private Label label3;
    }
}