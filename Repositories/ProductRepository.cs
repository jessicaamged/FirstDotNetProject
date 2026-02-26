using FirstDotNetProject.Interfaces;
using FirstDotNetProject.Models;

namespace FirstDotNetProject.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly List<Product> _products = new();

    public List<Product> GetAll() => _products;

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public void Add(Product product) => _products.Add(product);
}