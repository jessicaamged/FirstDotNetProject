using FirstDotNetProject.Models;
using System.Collections.Generic;

namespace FirstDotNetProject.Interfaces
{
    public interface IProductService
    {
        List<Product> GetAll();
        Product GetById(int id);
        void Add(Product product);
    }
}