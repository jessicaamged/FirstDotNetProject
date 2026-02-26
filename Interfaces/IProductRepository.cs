using FirstDotNetProject.Models;

namespace FirstDotNetProject.Interfaces;

public interface IProductRepository
{
    List<Product> GetAll();
    Product? GetById(int id);
    void Add(Product product);
}