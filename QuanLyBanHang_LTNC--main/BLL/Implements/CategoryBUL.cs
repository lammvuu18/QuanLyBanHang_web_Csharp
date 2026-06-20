using System;
using System.Collections.Generic;
using System.Text;
using DAL.Entities;
using DAL.Interfaces;
using DAL.Implements;
using BLL.Interfaces;

namespace BLL.Implements
{
    public class CategoryBUL : ICategoryBUL
    {
        private readonly ICategory _categoryDAL; //UI ko đc truy cập DAL trực tiếp mà phải qua BUL
        public CategoryBUL(ICategory categoryDAL)
        {
            _categoryDAL = categoryDAL; 
        }
        public List<Category> GetAllCategories()
        {
            return _categoryDAL.GetAllCategories();
        }
        public Category? GetById(int id)
        {
            return _categoryDAL.GetById(id);
        }
        public void Insert(Category category)
        {
            _categoryDAL.Insert(category);
        }
        public void Update(Category category)
        {
            _categoryDAL.Update(category);
        }
        public void Delete(int id)
        {
            _categoryDAL.Delete(id);
        }
        public List<Category> Search(string keyword)
        {
            return _categoryDAL.Search(keyword);
        }
    }
}
