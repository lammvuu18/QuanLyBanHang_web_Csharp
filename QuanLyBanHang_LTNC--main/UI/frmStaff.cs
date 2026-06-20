using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DAL.Entities;
using BLL.Interfaces;

namespace UI
{
    public partial class frmStaff : Form
    {
        private readonly IStaffBUL _staffBUL;

        public frmStaff(IStaffBUL staffBUL)
        {
            InitializeComponent();
            _staffBUL = staffBUL;
        }

        private void frmStaff_Load(object sender, EventArgs e)
        {
            LoadStaffs();
        }

        private void LoadStaffs()
        {
            dgvStaff.DataSource = _staffBUL.GetAllStaffs();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var staff = new Staff
                {
                    FullName = txtFullName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                };

                _staffBUL.Insert(staff);
                LoadStaffs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvStaff.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn nhân viên để cập nhật.");
                    return;
                }

                var staff = new Staff
                {
                    StaffId = int.Parse(txtStaffId.Text),
                    FullName = txtFullName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                };
                _staffBUL.Update(staff);
                LoadStaffs();
                ClearInputs();
                MessageBox.Show("Cập nhật nhân viên thành công rồi nha bé !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể sửa nhân viên đã từng lập hóa đơn.",
                    "Lỗi nghiệp vụ",
                    MessageBoxButtons.OK);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtStaffId.Text)) return;

            int id = int.Parse(txtStaffId.Text);

            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhân viên này không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _staffBUL.Delete(id);
                    LoadStaffs();
                    ClearInputs();
                    MessageBox.Show("Xóa nhân viên thành công rồi nha bé !");
                }
                catch (Exception)
                {
                    MessageBox.Show(
                        "Không thể xóa nhân viên đã từng lập hóa đơn.",
                        "Lỗi nghiệp vụ",
                        MessageBoxButtons.OK);
                }
            }

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            dgvStaff.DataSource = _staffBUL.Search(txtSearch.Text.Trim());
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
            LoadStaffs();

            txtFullName.Focus();
        }

        private void ClearInputs()
        {
            txtStaffId.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
        }

        private void dgvStaff_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvStaff.Rows[e.RowIndex];

            txtStaffId.Text = row.Cells["StaffId"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
            txtFullName.Text = row.Cells["FullName"].Value?.ToString();
            txtPhone.Text = row.Cells["Phone"].Value?.ToString();
        }










    }
}
