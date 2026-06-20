using System;
using System.Collections.Generic;
using System.Text;
using DAL.Entities;
using DAL.Interfaces;
using DAL.Implements;
using BLL.Interfaces;
using DAL.DTO;

namespace BLL.Implements
{
    public class ProductBUL : IProductBUL
    {
        private readonly IProduct _productDAL;

        public ProductBUL(IProduct productDAL) ////
        {
            _productDAL = productDAL;
        }

        public List<Product> GetAllProducts()
        {
            return _productDAL.GetAllProducts();
        }

        public Product? GetProductById(int productId)
        {
            return _productDAL.GetProductById(productId);
        }

        public void Insert(Product product)
        {
            _productDAL.Insert(product);
        }

        public void Update(Product product)
        {
            _productDAL.Update(product);
        }

        public void Delete(int productId)
        {
            if (_productDAL.HasInvoice(productId))
            {
                throw new Exception("Không thể xóa sản phẩm đã từng được lập hóa đơn.");
            }

            _productDAL.Delete(productId);
        }

        public List<Product> Search(string keyword)
        {
            return _productDAL.Search(keyword);
        }
        public List<ProductListDTO> GetAllProductList()
        {
            return _productDAL.GetAllProductList();
        }

    }
}
