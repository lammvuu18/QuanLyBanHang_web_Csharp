using BLL.Interfaces;
using DAL.Contexts;
using DAL.DTO;
using DAL.Entities;
using DAL.Implements;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace BLL.Implements
{
    public class InvoiceBUL : IInvoiceBUL 
    {

        private readonly IInvoice _invoiceDAL;
        private readonly ICustomer _customerDAL;
        private readonly IStaff _staffDAL;

        public InvoiceBUL(
            IInvoice invoiceDAL,
            ICustomer customerDAL,
            IStaff staffDAL)
        {
            _invoiceDAL = invoiceDAL;
            _customerDAL = customerDAL;
            _staffDAL = staffDAL;
        }

        public void CreateInvoice(CreateInvoiceDTO dto) //trừ tồn khi lập hóa đơn 
        {
            if (dto.Items == null || dto.Items.Count == 0)
                throw new Exception("Hóa đơn không có sản phẩm");

            using var context = new AppDBContext();
            using var transaction = context.Database.BeginTransaction(); //hoặc tất cả thành công hoặc tất cả thất bại

            try
            {
                var invoice = new Invoice
                {
                    InvoiceDate = dto.InvoiceDate,
                    CustomerId = dto.CustomerId,
                    StaffId = dto.StaffId,
                    TotalAmount = dto.Items.Sum(i => i.Price * i.Quantity)
                };

                context.Invoices.Add(invoice); //tạo hóa đơn
                context.SaveChanges(); //save để lấy được InvoiceId

                foreach (var item in dto.Items)
                {
                    var product = context.Products.Find(item.ProductId)
                        ?? throw new Exception("Sản phẩm không tồn tại");

                    if (product.QuantityInStock < item.Quantity)
                        throw new Exception("Không đủ tồn kho");

                    product.QuantityInStock -= item.Quantity; //trừ tồn 

                    context.InvoiceDetails.Add(new InvoiceDetail
                    {
                        InvoiceId = invoice.InvoiceId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Price
                    }); //thêm chi tiết hóa đơn
                }

                context.SaveChanges();
                transaction.Commit(); //ok 
            }
            catch
            {
                transaction.Rollback(); //lỗi 
                throw;
            }
        }

        public List<Invoice> GetAllInvoices()
        {
            using var context = new AppDBContext();
            return context.Invoices.ToList();
        }

        public Invoice? GetInvoiceById(int id)
        {
            using var context = new AppDBContext();
            return context.Invoices.Find(id);
        }

        public List<InvoiceListDTO> GetInvoiceViewList()
        {
            /*
            var invoices = _invoiceDAL.GetAllInvoices();
            var result = new List<InvoiceListDTO>();

            foreach (var inv in invoices)
            {
                var customer = inv.CustomerId.HasValue ? _customerDAL.GetCustomerById(inv.CustomerId.Value) : null;
                var staff = _staffDAL.GetStaffById(inv.StaffId);

                result.Add(new InvoiceListDTO
                {
                    InvoiceId = inv.InvoiceId,
                    InvoiceDate = inv.InvoiceDate,
                    CustomerName = customer?.FullName,
                    StaffName = staff?.FullName,
                    TotalAmount = inv.TotalAmount
                });
            }

            return result;
            */
            return _invoiceDAL.GetInvoiceViewList();
        }

        public async Task<List<MoneyReportDTO>> GetIncomeByDate(DateTime fromDate, DateTime toDate)
        {
            if (fromDate > toDate)
                throw new Exception("Trời ơi! Ngày bắt đầu phải nhỏ hơn ngày kết thúc chứ!");

            return await Task.Run(() =>
                _invoiceDAL.GetIncomeByDate(fromDate, toDate));
        }

        public async Task<List<MoneyReportDTO>> GetIncomeByMonthAsync(int year)
        {
            return await _invoiceDAL.GetIncomeByMonthAsync(year);
        }



    }
}

