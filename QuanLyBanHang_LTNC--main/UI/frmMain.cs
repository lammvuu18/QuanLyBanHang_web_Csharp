using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BLL.Interfaces;

namespace UI
{
    public partial class frmMain : Form
    {
        private readonly ICategoryBUL _categoryBUL;
        private readonly IProductBUL _productBUL;
        private readonly ICustomerBUL _customerBUL;
        private readonly IInvoiceBUL _invoiceBUL;
        private readonly IStaffBUL _staffBUL;

        public frmMain(
            ICategoryBUL categoryBUL,
            IProductBUL productBUL,
            ICustomerBUL customerBUL,
            IInvoiceBUL invoiceBUL,
            IStaffBUL staffBUL)
        {
            InitializeComponent();
            _categoryBUL = categoryBUL;
            _productBUL = productBUL;
            _customerBUL = customerBUL;
            _invoiceBUL = invoiceBUL;
            _staffBUL = staffBUL;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            var frm = new frmCategory(_categoryBUL);
            frm.ShowDialog();
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            new frmProduct(_categoryBUL, _productBUL).ShowDialog();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            new frmCustomer(_customerBUL).ShowDialog();
        }

        private void btnInvoice_Click(object sender, EventArgs e)
        {
            new frmInvoice(_categoryBUL, _productBUL, _customerBUL, _invoiceBUL, _staffBUL)
                .ShowDialog();
        }

        private void btnMoneyReport_Click(object sender, EventArgs e)
        {
            new frmMoneyReport(_invoiceBUL).ShowDialog();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            new frmStaff(_staffBUL).ShowDialog();
        }




    }
}
