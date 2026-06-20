using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.DTO
{
     public class InvoiceListDTO
    {
        public int InvoiceId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string CustomerName { get; set; }
        public string StaffName { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
