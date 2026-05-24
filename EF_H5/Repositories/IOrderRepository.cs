using EF_H5.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_H5.Repositories
{
    public interface IOrderRepository
    {
        public Task<IEnumerable<Order>> GetAllAsync();
        public Task<IEnumerable<Order>> GetAsync();
        public Task<Order> GetByIdAsync(int id);
        public Task<int> CreateAsync(Order order);
        public Task UpdateAsync(Order order);
        public Task DeleteAsync(int id);
        Task<Order> GetByCustomerNameAsync(string customerName);
        Task<IEnumerable<Product>> GetAllProductsAsync();
    }
}
