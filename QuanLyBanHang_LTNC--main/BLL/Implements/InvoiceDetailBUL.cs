using System;
using System.Collections.Generic;
using System.Text;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;
using DAL.Implements;

namespace BLL.Implements
{
    public class InvoiceDetailBUL: IInvoiceDetailBUL
    {
        private readonly IInvoiceDetail _invoiceDetailDAL;
        public InvoiceDetailBUL()
        {
            _invoiceDetailDAL = new InvoiceDetailDAL();
        }
        public void Insert(InvoiceDetail detail)
        {
            _invoiceDetailDAL.Insert(detail);
        }
        public List<InvoiceDetail> GetDetailByInvoiceId(int invoiceId)
        {
            return _invoiceDetailDAL.GetDetailByInvoiceId(invoiceId);
        }
    }
}
