using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using BLL.Interfaces;
using BLL.Implements;
using DAL.Entities;
using ClosedXML.Excel;
using System.Threading.Tasks;

namespace UI
{
    public partial class frmMoneyReport : Form
    {
        private readonly IInvoiceBUL _invoiceBUL;

        public frmMoneyReport(IInvoiceBUL invoiceBUL)
        {
            InitializeComponent();
            _invoiceBUL = invoiceBUL;
        }

        private void frmMoneyReport_Load(object sender, EventArgs e)
        {
            LoadYears();
        }

        private void LoadYears()
        {
            int currentYear = DateTime.Now.Year;
            for (int year = currentYear; year >= currentYear - 5; year--) //tại sao ??????
            {
                cboYear.Items.Add(year);
            }
            cboYear.SelectedIndex = 0;
        }

        private void LamMoi(object dataSource)
        {
            dgvIncome.DataSource = null;
            dgvIncome.Columns.Clear();
            dgvIncome.AutoGenerateColumns = true;

            dgvIncome.DataSource = dataSource;

            dgvIncome.Columns["Date"].HeaderText = "Thời gian";
            dgvIncome.Columns["TotalIncome"].HeaderText = "Doanh thu";
            dgvIncome.Columns["TotalIncome"].DefaultCellStyle.Format = "N0";
        }

        private async void btnReportByDate_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await _invoiceBUL.GetIncomeByDate(dtpFrom.Value, dtpTo.Value);
                LamMoi(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnReportByMonth_Click(object sender, EventArgs e)
        {
            if (cboYear.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn năm.");
                return;
            }

            int year = (int)cboYear.SelectedItem;
            btnReportByMonth.Enabled = false;

            var data = await _invoiceBUL.GetIncomeByMonthAsync(year);
            LamMoi(data);

            btnReportByMonth.Enabled = true;

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }
        private void groupBox2_Enter(object sender, EventArgs e)
        {
        }

        private void ExportToExcel(DataGridView dgv)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất ra file đâu nha bé!.");
                return;
            }

            using SaveFileDialog sfd = new()
            {
                Filter = "Excel Workbook|*.xlsx",
                Title = "BaoCaoDoanhThu.xlxs"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Doanh thu");

            //header
            for (int col = 0; col < dgv.Columns.Count; col++)
            {
                ws.Cell(1, col + 1).Value = dgv.Columns[col].HeaderText;
            }

            //data
            for (int row = 0; row < dgv.Rows.Count; row++)
            {
                for (int col = 0; col < dgv.Columns.Count; col++)
                {
                    var value = dgv.Rows[row].Cells[col].Value;
                    ws.Cell(row + 2, col + 1).Value = value?.ToString() ?? "";
                }
            }

            ws.Columns().AdjustToContents(); //tự động điều chỉnh độ rộng cột
            wb.SaveAs(sfd.FileName);

            MessageBox.Show("Xuất file Excel thành công rồi nha bé!");
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            ExportToExcel(dgvIncome);
        }





    }
}
