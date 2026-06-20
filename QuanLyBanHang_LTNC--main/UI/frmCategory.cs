using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BLL.Implements;
using BLL.Interfaces;
using DAL.Entities; 

namespace UI
{
    public partial class frmCategory : Form
    {

        private readonly ICategoryBUL _categoryBUL; //biến thành viên để gọi các phương thức từ lớp BUL

        public frmCategory(ICategoryBUL categoryBUL)
        {
            InitializeComponent();
            _categoryBUL = categoryBUL;
        }


        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }
        private void label1_Click_1(object sender, EventArgs e)
        {
        }



        //bắt đầu combat từ đây !!!!!!!!!!!!!!!!!!!!!

        //load dl lên dgv 
        private void LoadCategories()
        {
            dgvCategory.DataSource = _categoryBUL.GetAllCategories();
        }
        private void frmCategory_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }


        private void btnThem_Click(object sender, EventArgs e) //nút thêm 
        {
            try
            {
                if (string.IsNullOrEmpty(txtCategoryName.Text))
                {
                    MessageBox.Show("Tên danh mục không được để trống!");
                    return;
                }

                Category category = new Category
                {
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                _categoryBUL.Insert(category);
                LoadCategories();
                ClearInput();

                MessageBox.Show("Thêm thành công rồi nha bé!");

            }

            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                Category category = new Category
                {
                    CategoryId = int.Parse(txtCategoryId.Text),
                    CategoryName = txtCategoryName.Text,
                    Description = txtDescription.Text
                };

                _categoryBUL.Update(category);
                LoadCategories();
                ClearInput();

                MessageBox.Show("Cập nhật thành công rồi nha bé!");
            }

            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCategoryId.Text)) return;

            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa danh mục sản phẩm này không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                int id = int.Parse(txtCategoryId.Text);

                _categoryBUL.Delete(id);

                LoadCategories();
                ClearInput();

                MessageBox.Show("Xoá thành công rồi nha bé!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                ClearInput();
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            dgvCategory.DataSource = null;
            dgvCategory.DataSource = _categoryBUL.Search(txtSearch.Text);
        }



        private void dgvCategory_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategory.Rows[e.RowIndex];
                txtCategoryId.Text = row.Cells["CategoryId"].Value.ToString();
                txtCategoryName.Text = row.Cells["CategoryName"].Value.ToString();
                txtDescription.Text = row.Cells["Description"].Value.ToString();
            }
        }

        private void ClearInput() //clear form sau khi thao tác thành công hehehe
        {
            txtCategoryId.Text = "";
            txtCategoryName.Text = "";
            txtDescription.Text = "";
            txtSearch.Text = "";
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadCategories();
        }








    }
}
