using Dapper;
using EF_H5.Data;
using EF_H5.Models;
using EF_H5.Repositories;

namespace EF_H5.Services
{
    public class OrderService : IOrderRepository
    {
        private readonly SqlDataContext _db;

        public OrderService(SqlDataContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            var query = "SELECT * FROM Products";
            using var conn = _db.GetConn();
            var items = await conn.QueryAsync<Product>(query);
            return items;
        }

        public async Task<Order> GetByCustomerNameAsync(string customerName)
        {
            var query = """
                SELECT *
                FROM Orders
                WHERE CustomerName = @CustomerName
                """;
            using var conn = _db.GetConn();
            var result = await conn.QueryFirstOrDefaultAsync<Order>(
                query, new { CustomerName = customerName });
            return result;
        }

        public async Task<IEnumerable<Order>> GetAsync()
        {
            var query = "SELECT * FROM Orders";
            using var conn = _db.GetConn();
            var list = await conn.QueryAsync<Order>(query);
            return list;
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            var query = """
                SELECT
                    o.Id,
                    o.CustomerName,
                    o.OrderDate,
                    p.Id,
                    p.Name,
                    p.Price,
                    p.OrderId
                FROM Orders o
                LEFT JOIN Products p ON p.OrderId = o.Id
                """;
            using var conn = _db.GetConn();

            var orderLookup = new Dictionary<int, Order>();
            var rows = await conn.QueryAsync<Order, Product, Order>(
                query,
                (order, product) =>
                {
                    if (!orderLookup.TryGetValue(order.Id, out var curr))
                    {
                        curr = order;
                        curr.Products = [];
                        orderLookup.Add(curr.Id, curr);
                    }
                    if (product is not null)
                        curr.Products.Add(product);
                    return curr;
                },
                splitOn: "Id");

            return orderLookup.Values;
        }

        public async Task<Order> GetByIdAsync(int id)
        {
            var query = """
                SELECT *
                FROM Orders
                WHERE Id = @Id
                """;
            using var conn = _db.GetConn();
            var entry = await conn.QueryFirstOrDefaultAsync<Order>(
                query, new { Id = id });
            return entry;
        }

        public async Task<int> CreateAsync(Order order)
        {
            var query = """
                INSERT INTO Orders(CustomerName, OrderDate)
                VALUES(@CustomerName, @OrderDate);
                SELECT CAST(SCOPE_IDENTITY() as int);
                """;
            using var conn = _db.GetConn();
            var newId = await conn.ExecuteScalarAsync<int>(query, order);
            return newId;
        }

        public async Task UpdateAsync(Order order)
        {
            var query = """
                UPDATE Orders
                SET CustomerName = @CustomerName, OrderDate = @OrderDate
                WHERE Id = @Id
                """;
            using var conn = _db.GetConn();
            await conn.ExecuteAsync(query, order);
        }

        public async Task DeleteAsync(int id)
        {
            var query = "DELETE FROM Orders WHERE Id = @Id";
            using var conn = _db.GetConn();
            await conn.ExecuteAsync(query, new { Id = id });
        }
    }
}
