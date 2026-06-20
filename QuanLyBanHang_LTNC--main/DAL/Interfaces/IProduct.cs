using System;
using System.Collections.Generic;
using System.Text;
using DAL.DTO;
using DAL.Entities;

namespace DAL.Interfaces
{
    public interface IProduct
    {
        List<Product> GetAllProducts();
        Product? GetProductById(int productId);
        void Insert(Product product);
        void Update(Product product);
        void Delete(int productId);
        List<Product> Search(string keyword);
        bool HasInvoice(int productId);
        List<ProductListDTO> GetAllProductList();
    }
}
