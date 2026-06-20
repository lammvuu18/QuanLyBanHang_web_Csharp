using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DAL.Entities
{
    [Table("Products")]
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        [MaxLength(150)]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        public int CategoryId { get; set; } //khóa ngoại tham chiếu đến Category

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        public int QuantityInStock { get; set; }

        [MaxLength(255)]
        public string? Description { get; set; }

        // Navigation property (sẽ dùng sau)
        public Category? Category { get; set; }
    }
}
