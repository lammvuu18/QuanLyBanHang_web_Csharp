using System;
using System.Collections.Generic;
using System.Text;
using DAL.Entities;

namespace DAL.Interfaces
{
    public interface IInvoiceDetail
    {
        void Insert(InvoiceDetail detail);
        List<InvoiceDetail> GetDetailByInvoiceId(int invoiceId);
    }
}
