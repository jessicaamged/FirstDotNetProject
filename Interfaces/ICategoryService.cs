using FirstDotNetProject.Models;
using System.Collections.Generic;

namespace FirstDotNetProject.Interfaces
{
    public interface ICategoryService
    {
        List<Category> GetAll();
        Category GetById(int id);
        void Add(Category category);
    }
}