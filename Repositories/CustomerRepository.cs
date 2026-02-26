using FirstDotNetProject.Interfaces;
using FirstDotNetProject.Models; 
using System.Collections.Generic;
using System.Linq;

namespace FirstDotNetProject.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly List<Customer> _customers = new();

        public IEnumerable<Customer> GetAll() => _customers;

        public Customer? GetById(int id) => _customers.FirstOrDefault(c => c.Id == id);

        public void Add(Customer customer)
        {
            customer.Id = _customers.Count + 1;
            _customers.Add(customer);
        }
    }
}