using System;
using System.Collections.Generic;
using System.Text;
using DAL.Interfaces;
using DAL.Entities;
using DAL.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implements
{
    public class CategoryDAL : ICategory
    {
        private readonly AppDBContext _context;

        public CategoryDAL()
        {
            _context = new AppDBContext();
        }

        public List<Category> GetAllCategories()
        {
            return _context.Categories.ToList();
        }

        public Category? GetById(int id)
        {
            return _context.Categories.Find(id);
        }

        public void Insert(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
        }

        public void Update(Category category) //Lấy entity đang được EF track, chỉnh trên chính nó, ko tạo entity mới nữa 
        {
            var existing = _context.Categories.Find(category.CategoryId);

            if (existing != null)
            {
                existing.CategoryName = category.CategoryName;
                existing.Description = category.Description;

                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var category = _context.Categories.
                Include(c => c.Products).
                FirstOrDefault(c => c.CategoryId == id);

            if (category == null) return;

            if (category.Products != null && category.Products.Any())
                throw new Exception("Không thể xóa danh mục vì còn sản phẩm liên quan.");

            var productIds = _context.Products
                .Where(p => p.CategoryId == id)
                .Select(p => p.ProductId)
                .ToList();

            if (productIds.Count > 0)
            {
                bool hasInvoiceDetail = _context.InvoiceDetails
                    .Any(d => productIds.Contains(d.ProductId));

                if (hasInvoiceDetail)
                    throw new Exception("Không thể xóa danh mục vì sản phẩm đã được lập hóa đơn.");
            }

            _context.Categories.Remove(category);
            _context.SaveChanges();
        }

        public List<Category> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return _context.Categories.ToList();

            keyword = keyword.Trim();

            return _context.Categories
                .Where(c =>
                    c.CategoryName != null &&
                    c.CategoryName.ToLower().Trim().Contains(keyword.ToLower())
                )
                .ToList();
        }
    }
}
