using FirstDotNetProject.Interfaces;
using FirstDotNetProject.Models;

namespace FirstDotNetProject.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly List<Category> _categories = new();

    public List<Category> GetAll() => _categories;

    public Category? GetById(int id) => _categories.FirstOrDefault(c => c.Id == id);

    public void Add(Category category) => _categories.Add(category);
}