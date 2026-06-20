using BLL.Implements;
using BLL.Interfaces;
using DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI
{
    public partial class frmProduct : Form
    {
        private readonly IProductBUL _productBUL;
        private readonly ICategoryBUL _categoryBUL;

        public frmProduct(ICategoryBUL categoryBUL, IProductBUL productBUL)
        {
            InitializeComponent();

            _productBUL = productBUL;
            _categoryBUL = categoryBUL;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblCategory_Click(object sender, EventArgs e)
        {
        }

        private void frmProduct_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadProducts();
        }

        private void LoadCategories() //cbo hiển thị tên nhưng lấy giá trị là khóa ngoại 
        {
            cboCategory.DataSource = _categoryBUL.GetAllCategories();
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";
        }

        private void LoadProducts()
        {
            dgvProducts.DataSource = _productBUL.GetAllProductList();

            dgvProducts.Columns["ProductId"].Visible = false; //ẩn 2 cột này đi 
            dgvProducts.Columns["CategoryId"].Visible = false;
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e) //để sửa xóa 
        {
            //click dòng nào thì hiển thị lên textbox, chọn đúng category trong cbo
            if (e.RowIndex < 0) return;

            var row = dgvProducts.Rows[e.RowIndex];

            txtProductId.Text = Convert.ToString(row.Cells["ProductId"].Value);
            txtProductName.Text = Convert.ToString(row.Cells["ProductName"].Value);
            txtPrice.Text = Convert.ToString(row.Cells["Price"].Value);
            txtQuantity.Text = Convert.ToString(row.Cells["QuantityInStock"].Value);
            txtDescription.Text = Convert.ToString(row.Cells["Description"].Value);

            cboCategory.SelectedValue = row.Cells["CategoryId"].Value;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                Product product = new Product
                {
                    ProductName = txtProductName.Text.Trim(),
                    Price = decimal.Parse(txtPrice.Text),
                    QuantityInStock = int.Parse(txtQuantity.Text),
                    Description = txtDescription.Text.Trim(),
                    CategoryId = (int)cboCategory.SelectedValue
                };

                _productBUL.Insert(product);
                LoadProducts();
                ClearInput();

                MessageBox.Show("Thêm sản phẩm thành công rồi nha bé!");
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
                Product product = new Product
                {
                    ProductId = int.Parse(txtProductId.Text),
                    ProductName = txtProductName.Text.Trim(),
                    Price = decimal.Parse(txtPrice.Text),
                    QuantityInStock = int.Parse(txtQuantity.Text),
                    Description = txtDescription.Text.Trim(),
                    CategoryId = (int)cboCategory.SelectedValue
                };

                _productBUL.Update(product);
                LoadProducts();
                ClearInput();

                MessageBox.Show("Cập nhật thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProductId.Text)) return;

            int id = int.Parse(txtProductId.Text);

            try
            {
                _productBUL.Delete(id);
                LoadProducts();
                ClearInput();

                MessageBox.Show("Xoá thành công rồi nha bé!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            dgvProducts.DataSource = _productBUL.Search(txtTim.Text.Trim());
        }

        private void ClearInput()
        {
            txtProductId.Text = "";
            txtProductName.Text = "";
            txtPrice.Text = "";
            txtQuantity.Text = "";
            txtDescription.Text = "";
        }

        private void lblSearch_Click(object sender, EventArgs e)
        {
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTim.Clear();
            LoadProducts();
        }
    }
}
