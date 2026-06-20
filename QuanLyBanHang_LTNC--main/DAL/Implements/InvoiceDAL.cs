using DAL.Contexts;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DAL.DTO;

namespace DAL.Implements
{
    public class InvoiceDAL : IInvoice
    {
        private readonly AppDBContext _context;

        public InvoiceDAL()
        {
            _context = new AppDBContext();
        }

        public int InsertInvoice(Invoice invoice) //thêm hóa đơn
        {
            _context.Invoices.Add(invoice);
            _context.SaveChanges();
            return invoice.InvoiceId;
        }

        public Invoice GetInvoiceById(int invoiceId)
        {
            return _context.Invoices.Find(invoiceId);
        }

        public List<Invoice> GetAllInvoices()
        {
            using var context = new AppDBContext();
            return context.Invoices
                .Include(i => i.Customer)
                .Include(i => i.Staff)
                .ToList(); 
        }

        public Customer GetCustomerById (int customerId)
        {
            using var context = new AppDBContext();
            return _context.Customers.Find(customerId);
        }

        public Staff GetStaffById(int id)
        {
            using var context = new AppDBContext();
            return context.Staffs.Find(id);
        }

        public List<InvoiceListDTO> GetInvoiceViewList()
        {
            using var context = new AppDBContext();

            var query =
                from i in context.Invoices
                join c in context.Customers on i.CustomerId equals c.CustomerId into cj
                from c in cj.DefaultIfEmpty()
                join s in context.Staffs on i.StaffId equals s.StaffId into sj
                from s in sj.DefaultIfEmpty()
                select new InvoiceListDTO
                {
                    InvoiceId = i.InvoiceId,
                    InvoiceDate = i.InvoiceDate,
                    CustomerName = c != null ? c.FullName : "",
                    StaffName = s != null ? s.FullName : "",
                    TotalAmount = i.TotalAmount
                };

            return query.ToList();
        }


        //thống kê doanh thu theo ngày
        public List<MoneyReportDTO> GetIncomeByDate(DateTime fromDate, DateTime toDate)
        {
            return _context.Invoices
                .Where(i => i.InvoiceDate.Date >= fromDate.Date
                         && i.InvoiceDate.Date <= toDate.Date)
                .GroupBy(i => i.InvoiceDate.Date) //gom hóa đơn theo ngày
                .Select(g => new MoneyReportDTO
                {
                    Date = g.Key,
                    TotalIncome = g.Sum(x => x.TotalAmount) //tổng doanh thu trong ngày
                })
                .OrderBy(r => r.Date)
                .ToList();
        }

        //thống kê doanh thu theo tháng
        public async Task<List<MoneyReportDTO>> GetIncomeByMonthAsync(int year)
        {
            var invoices = await _context.Invoices
                .Where(i => i.InvoiceDate.Year == year) //linq 
                .ToListAsync(); //ko block UI 

            return invoices
                .GroupBy(i => new { i.InvoiceDate.Year, i.InvoiceDate.Month }) //linq: gom hóa đơn theo năm, tháng
                .Select(g => new MoneyReportDTO //linq: map dl từ entity -> DTO
                {
                    Date = new DateTime(g.Key.Year, g.Key.Month, 1),
                    TotalIncome = g.Sum(x => x.TotalAmount) //lnq: tổng doanh thu trong tháng
                })
                .OrderBy(r => r.Date) //linq: sắp xếp theo ngày
                .ToList();
        }



    }
}
