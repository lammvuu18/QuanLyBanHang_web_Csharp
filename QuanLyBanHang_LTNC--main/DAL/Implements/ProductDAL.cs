using System;
using System.Collections.Generic;
using System.Text;
using DAL.Entities;
using DAL.Interfaces;
using DAL.Contexts;
using DAL.DTO;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace DAL.Implements
{
    public class ProductDAL : IProduct
    {
        private readonly AppDBContext _context;

        public ProductDAL()
        {
            _context = new AppDBContext();
        }

        public List<Product> GetAllProducts()
        {
            return _context.Products.Include(p => p.Category).ToList(); //khi hiển thị sp sẽ có productname và categoryname
        }

        public Product? GetProductById(int productId)
        {
            return _context.Products.Find(productId);
        }

        public void Insert(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void Update(Product product)
        {
            var existingProduct = _context.Products.Find(product.ProductId);
            if (existingProduct == null) return;

            existingProduct.ProductName = product.ProductName;
            existingProduct.Price = product.Price;
            existingProduct.QuantityInStock = product.QuantityInStock;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.Description = product.Description;

            _context.SaveChanges();
        }

        public void Delete(int productId)
        {
            var product = _context.Products.Find(productId);
            if (product == null) return;

            _context.Products.Remove(product);
            _context.SaveChanges();
        }

        public List<Product> Search(string keyword)
        {
            return _context.Products //tìm theo tên sp hoặc mô tả
                .Where(p => p.ProductName.Contains(keyword) || (p.Description != null && p.Description.Contains(keyword)))
                .ToList();
        }

        public bool HasInvoice(int productId)
        {
            return _context.InvoiceDetails.Any(d => d.ProductId == productId);
        }

        public List<ProductListDTO> GetAllProductList() //trả về DTO 
        {
            return (from p in _context.Products
                    join c in _context.Categories
                        on p.CategoryId equals c.CategoryId
                    select new ProductListDTO
                    {
                        ProductId = p.ProductId,
                        ProductName = p.ProductName,
                        Price = p.Price,
                        QuantityInStock = p.QuantityInStock,
                        Description = p.Description,
                        CategoryId = c.CategoryId,
                        CategoryName = c.CategoryName
                    }).ToList();
        }



    }
}
