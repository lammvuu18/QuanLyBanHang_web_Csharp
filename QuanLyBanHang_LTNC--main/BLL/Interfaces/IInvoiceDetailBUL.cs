using System;
using System.Collections.Generic;
using System.Text;
using DAL.Entities;

namespace BLL.Interfaces
{
    public interface IInvoiceDetailBUL
    {
        void Insert(InvoiceDetail detail);
        List<InvoiceDetail> GetDetailByInvoiceId(int invoiceId);
    }
}
