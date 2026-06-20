using System;
using System.Collections.Generic;
using System.Text;
using DAL.Entities;

namespace BLL.Interfaces
{
    public interface ICategoryBUL
    {
        List<Category> GetAllCategories();
        Category? GetById(int id);
        void Insert(Category category);
        void Update(Category category);
        void Delete(int id);
        List<Category> Search(string keyword);
    }
}
