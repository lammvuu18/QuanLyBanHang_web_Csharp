using System;
using System.Collections.Generic;
using System.Text;
using DAL.Entities;
using DAL.DTO;

namespace DAL.Interfaces
{
    public interface IInvoice
    {
        int InsertInvoice(Invoice invoice);
        Invoice GetInvoiceById(int invoiceId);
        List<Invoice> GetAllInvoices();
        Customer GetCustomerById(int customerId);
        Staff GetStaffById(int id);
        List<InvoiceListDTO> GetInvoiceViewList();
        List<MoneyReportDTO> GetIncomeByDate(DateTime fromDate, DateTime toDate);
        Task<List<MoneyReportDTO>> GetIncomeByMonthAsync(int year);

    }
}
