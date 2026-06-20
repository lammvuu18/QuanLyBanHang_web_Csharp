using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BLL.Implements;
using DAL.Entities;
using BLL.Interfaces;

namespace UI
{
    public partial class frmCustomer : Form
    {
        private readonly ICustomerBUL _customerBUL;

        public frmCustomer(ICustomerBUL customerBUL) //DI
        {
            InitializeComponent();
            _customerBUL = customerBUL;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmCustomer_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            dgvCustomers.DataSource = _customerBUL.GetAllCustomers();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvCustomers.Rows[e.RowIndex];

            txtCustomerId.Text = row.Cells["CustomerId"].Value.ToString();
            txtFullName.Text = row.Cells["FullName"].Value?.ToString();
            txtPhone.Text = row.Cells["Phone"].Value?.ToString();
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
            txtAddress.Text = row.Cells["Address"].Value?.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var customer = new Customer
                {
                    FullName = txtFullName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Address = txtAddress.Text.Trim()
                };

                _customerBUL.Insert(customer);
                LoadCustomers();
                ClearInput();

                MessageBox.Show("Thêm khách hàng thành công rồi nha bé!");

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void ClearInput()
        {
            txtCustomerId.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();

            dgvCustomers.ClearSelection();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCustomerId.Text))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần cập nhật.");
                    return;
                }

                var customer = new Customer
                {
                    CustomerId = int.Parse(txtCustomerId.Text),
                    FullName = txtFullName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Address = txtAddress.Text.Trim()
                };

                _customerBUL.Update(customer);
                LoadCustomers();
                ClearInput();
                MessageBox.Show("Cập nhật khách hàng thành công rồi nha bé!");
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerId.Text)) return;

            int id = int.Parse(txtCustomerId.Text);

            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa khách hàng này?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _customerBUL.Delete(id);
                    LoadCustomers();
                    ClearInput();
                    MessageBox.Show("Xóa khách hàng thành công rồi nha bé!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            dgvCustomers.DataSource = _customerBUL.Search(txtSearch.Text.Trim());
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInput();
            LoadCustomers();

            txtFullName.Focus();
        }







    }
}
