using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.DTO
{
    public class CreateInvoiceDTO
    {
        public DateTime InvoiceDate { get; set; }
        public int StaffId { get; set; }
        public int? CustomerId { get; set; }
        public List<InvoiceItemDTO> Items { get; set; } = new();
    }
}
