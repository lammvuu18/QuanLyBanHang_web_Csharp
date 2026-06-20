using System;
using System.Collections.Generic;
using System.Text;
using DAL.Contexts;
using DAL.Entities;
using DAL.Interfaces;
using System.Linq;

namespace DAL.Implements
{
    public class InvoiceDetailDAL : IInvoiceDetail
    {
        private readonly AppDBContext _context;

        public InvoiceDetailDAL()
        {
            _context = new AppDBContext();
        }

        public void Insert(InvoiceDetail detail)
        {
            _context.InvoiceDetails.Add(detail);
            _context.SaveChanges();
        }

        public List<InvoiceDetail> GetDetailByInvoiceId(int invoiceId)
        {
            return _context.InvoiceDetails
                           .Where(d => d.InvoiceId == invoiceId)
                           .ToList();
        }
    }
}
