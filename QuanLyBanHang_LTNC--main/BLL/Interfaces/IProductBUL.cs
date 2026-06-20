using System;
using System.Collections.Generic;
using System.Text;
using DAL.Entities;
using DAL.DTO;

namespace BLL.Interfaces
{
    public interface IProductBUL
    {
        List<Product> GetAllProducts();
        Product? GetProductById(int product);
        void Insert(Product product);
        void Update(Product product);
        void Delete(int productId);
        List<Product> Search(string keyword);
        List<ProductListDTO> GetAllProductList();
    }
}
