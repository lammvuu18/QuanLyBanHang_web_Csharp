using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.DTO
{
    //1 dòng sp cho hóa đơn 
    public class InvoiceItemDTO
    {
        public int ProductId { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
