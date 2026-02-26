using FirstDotNetProject.Models; 
using System.Collections.Generic;

namespace FirstDotNetProject.Interfaces
{
    public interface ICustomerRepository
    {
        IEnumerable<Customer> GetAll();
        Customer? GetById(int id);
        void Add(Customer customer);
    }
}