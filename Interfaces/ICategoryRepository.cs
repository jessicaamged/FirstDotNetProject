using FirstDotNetProject.Models;

namespace FirstDotNetProject.Interfaces;

public interface ICategoryRepository
{
    List<Category> GetAll();
    Category? GetById(int id);
    void Add(Category category);
}