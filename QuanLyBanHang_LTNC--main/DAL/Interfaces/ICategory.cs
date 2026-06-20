using System;
using System.Collections.Generic;
using System.Text;
using DAL.Entities;

namespace DAL.Interfaces
{
    public interface ICategory
    {
        List<Category> GetAllCategories();
        Category? GetById(int id);
        void Insert(Category category);
        void Update(Category category);
        void Delete(int id);
        List<Category> Search(string keyword); //cái này để làm gì vậy ?????
    }
}
