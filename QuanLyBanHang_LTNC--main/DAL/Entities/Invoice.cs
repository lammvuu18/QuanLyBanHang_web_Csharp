using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DAL.Entities
{
    [Table("Invoices")]
    public class Invoice
    {
        [Key]
        public int InvoiceId { get; set; }

        [Required]
        public int StaffId { get; set; }

        public int? CustomerId { get; set; }

        public DateTime InvoiceDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; } //total amount là số tiền tổng

        // Navigation
        public Staff? Staff { get; set; }
        public Customer? Customer { get; set; }
        public ICollection<InvoiceDetail>? InvoiceDetails { get; set; }
    }
}
