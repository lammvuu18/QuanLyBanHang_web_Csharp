using DAL.DTO;
using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Interfaces
{
    public interface IInvoiceBUL
    {
        void CreateInvoice(CreateInvoiceDTO dto);
        List<Invoice> GetAllInvoices();
        Invoice GetInvoiceById(int invoiceId);
        List<InvoiceListDTO> GetInvoiceViewList();
        Task<List<MoneyReportDTO>> GetIncomeByDate(DateTime fromDate, DateTime toDate);
        Task<List<MoneyReportDTO>> GetIncomeByMonthAsync(int year);

    }
}
