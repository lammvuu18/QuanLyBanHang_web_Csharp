using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BLL.Implements;
using BLL.Interfaces;

namespace UI
{
    public partial class frmInvoiceList : Form
    {
        private readonly IInvoiceBUL _invoiceBUL;
        public frmInvoiceList(IInvoiceBUL invoiceBUL)
        {
            InitializeComponent();
            _invoiceBUL = invoiceBUL;
            
            dgvInvoices.AutoGenerateColumns = false;
            SetupGrid();
            LoadInvoice();
        }

        private void frmInvoiceList_Load(object sender, EventArgs e)
        {
        }

        private void LoadInvoice()
        {
            /*
            var invoices = _invoiceBUL.GetAllInvoices();

            dgvInvoices.Rows.Clear();

            foreach (var i in invoices)
            {
                dgvInvoices.Rows.Add(
                    i.InvoiceId,
                    i.InvoiceDate.ToString("dd/MM/yyyy"),
                    i.Customer?.FullName,
                    i.Staff?.FullName,
                    i.TotalAmount
                );
            }*/
            dgvInvoices.DataSource = _invoiceBUL.GetInvoiceViewList();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SetupGrid()
        {
            dgvInvoices.AutoGenerateColumns = false;
            dgvInvoices.Columns.Clear();

            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Ngày bán",
                DataPropertyName = "InvoiceDate",
                Width = 150
            });

            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Tên khách hàng",
                DataPropertyName = "CustomerName",
                Width = 200
            });

            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Tên nhân viên",
                DataPropertyName = "StaffName",
                Width = 200
            });

            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Tổng tiền",
                DataPropertyName = "TotalAmount",
                Width = 150,
                DefaultCellStyle = { Format = "N0" }
            });
        }



    }
}
