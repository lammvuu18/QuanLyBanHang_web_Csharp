using BLL.Implements;
using BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using DAL.Entities;
using DAL.DTO;

namespace UI
{
    public partial class frmInvoice : Form
    {
        private readonly IProductBUL _productBUL;
        private readonly ICategoryBUL _categoryBUL;
        private readonly ICustomerBUL _customerBUL;
        private readonly IStaffBUL _staffBUL;
        private readonly IInvoiceBUL _invoiceBUL;

        private bool _isFormLoad = false;

        public frmInvoice(
            ICategoryBUL categoryBUL,
            IProductBUL productBUL,
            ICustomerBUL customerBUL,
            IInvoiceBUL invoiceBUL,
            IStaffBUL staffBUL)
        {
            InitializeComponent();

            dgvInvoiceDetails.AutoGenerateColumns = false;//ko tự động tạo cột từ nguồn dữ liệu

            _productBUL = productBUL;
            _categoryBUL = categoryBUL;
            _customerBUL = customerBUL;
            _staffBUL = staffBUL;
            _invoiceBUL = invoiceBUL;


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
        private void frmInvoice_Load(object sender, EventArgs e)
        {
            LoadFormData();
            _isFormLoad = true;
        }
        private void lblTotalAmount_Click(object sender, EventArgs e)
        {
        }

        private void LoadFormData()
        {
            LoadCustomers();
            LoadStaffs();
            LoadProducts();
        }

        private void LoadCustomers() //load khách hàng vào cbo
        {
            var customers = _customerBUL.GetAllCustomers().ToList();

            //thêm khách lẻ 
            customers.Insert(0, new Customer
            {
                CustomerId = 0,
                FullName = "Khách lẻ"
            });

            cboCustomer.DataSource = customers;
            cboCustomer.DisplayMember = "FullName";   // tên hiển thị
            cboCustomer.ValueMember = "CustomerId";  // khóa chính

            cboCustomer.SelectedIndex = 0; //mặc định chọn khách lẻ
        }

        private void LoadStaffs() //load nhân viên vào cbo
        {
            cboStaff.DataSource = _staffBUL.GetAllStaffs();
            cboStaff.DisplayMember = "FullName";
            cboStaff.ValueMember = "StaffId";
        }

        private void LoadProducts()
        {
            cboProduct.DataSource = _productBUL.GetAllProducts();
            cboProduct.DisplayMember = "ProductName";
            cboProduct.ValueMember = "ProductId";
        }

        private void cboProduct_SelectedIndexChanged(object sender, EventArgs e) //khi chọn sp tự hiện giá 
        {
            if (!_isFormLoad) //nếu form chưa load xong thì thôi
                return;

            if (cboProduct.SelectedItem is not Product product) //nếu ko phải sp thì thôi
                return;

            txtPrice.Text = product.Price.ToString("N0"); //giá 
            txtStock.Text = product.QuantityInStock.ToString(); //tồn kho

            if (product.QuantityInStock <= 0)
            {
                nudQuantity.Enabled = false;
                nudQuantity.Minimum = 0;
                nudQuantity.Value = 0;

                MessageBox.Show("Sản phẩm này đã hết hàng!");
                return;
            }

            nudQuantity.Enabled = true;
            nudQuantity.Minimum = 1;
            nudQuantity.Maximum = product.QuantityInStock;

            nudQuantity.Value = nudQuantity.Minimum;
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (cboProduct.SelectedItem is not Product product) return;

            int quantity = (int)nudQuantity.Value;
            if (quantity <= 0)
            {
                MessageBox.Show("Số lượng phải > 0 nhá!");
                return;
            }

            if (quantity > product.QuantityInStock)
            {
                MessageBox.Show("Số lượng vượt quá tồn kho!");
                return;
            }

            // Nếu đã có sản phẩm này trong grid -> cộng dồn
            foreach (DataGridViewRow row in dgvInvoiceDetails.Rows)
            {
                if (row.IsNewRow) continue;

                int existingProductId = Convert.ToInt32(row.Cells["ProductId"].Value);
                if (existingProductId == product.ProductId) //tránh trùng dòng 
                {
                    int oldQty = Convert.ToInt32(row.Cells["Quantity"].Value);
                    int newQty = oldQty + quantity;

                    row.Cells["Quantity"].Value = newQty;
                    row.Cells["Price"].Value = product.Price;
                    row.Cells["Total"].Value = newQty * product.Price;

                    TinhTongTien();
                    return;
                }
            }

            // Chưa có -> thêm dòng mới
            dgvInvoiceDetails.Rows.Add(
                product.ProductId,
                product.ProductName,
                quantity,
                product.Price,
                quantity * product.Price);

            TinhTongTien();
        }

        private void TinhTongTien()
        {
            decimal sum = 0;

            foreach (DataGridViewRow row in dgvInvoiceDetails.Rows)
            {
                if (row.IsNewRow) continue; //bỏ qua dòng mới
                if (row.Cells["Total"].Value == null) continue;

                sum += Convert.ToDecimal(row.Cells["Total"].Value);
            }
            txtTotalAmount.Text = sum.ToString("N0");
            //sao ko tính tổng trong sql? vì hóa đơn chưa lưu db và đang ở bộ nhớ UI
        }

        private void btnSaveInvoice_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvInvoiceDetails.Rows.Count == 0 || dgvInvoiceDetails.Rows.Cast<DataGridViewRow>().All(r => r.IsNewRow))
                {
                    MessageBox.Show("Chưa có sản phẩm trong hóa đơn!");
                    return;
                }

                if (cboStaff.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn nhân viên bán hàng");
                    return;

                }

                var dto = new CreateInvoiceDTO
                {
                    InvoiceDate = dtpInvoiceDate.Value,
                    CustomerId = (int)cboCustomer.SelectedValue == 0
                        ? (int?)null
                        : Convert.ToInt32(cboCustomer.SelectedValue),
                    StaffId = Convert.ToInt32(cboStaff.SelectedValue),
                    Items = new List<InvoiceItemDTO>()
                };

                foreach (DataGridViewRow row in dgvInvoiceDetails.Rows)
                {
                    if (row.IsNewRow) continue;

                    int productId = Convert.ToInt32(row.Cells["ProductId"].Value);
                    int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                    decimal price = Convert.ToDecimal(row.Cells["Price"].Value);

                    dto.Items.Add(new InvoiceItemDTO
                    {
                        ProductId = productId,
                        Quantity = quantity,
                        Price = price
                    });
                }

                _invoiceBUL.CreateInvoice(dto);

                MessageBox.Show("Lưu hóa đơn thành công!");

                // Reset form sau khi lưu
                dgvInvoiceDetails.Rows.Clear();

                // reset nud 
                nudQuantity.Minimum = 0;
                nudQuantity.Value = 0;
                nudQuantity.Enabled = false;

                txtPrice.Clear();
                txtTotalAmount.Clear();
                txtStock.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
        }

        private void btnInvoiceList_Click(object sender, EventArgs e)
        {
            new frmInvoiceList(_invoiceBUL).ShowDialog();
        }

        private void btnXoaSp_Click(object sender, EventArgs e)
        {
            if (dgvInvoiceDetails.CurrentRow == null ||
                dgvInvoiceDetails.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            dgvInvoiceDetails.Rows.Remove(dgvInvoiceDetails.CurrentRow);

            TinhTongTien();
        }

        








    }
}
