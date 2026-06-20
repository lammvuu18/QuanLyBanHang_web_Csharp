using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.DTO
{
    public class ProductListDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }
        public string Description { get; set; } = "";

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = ""; //hiển thị trong dgv 
    }
}
