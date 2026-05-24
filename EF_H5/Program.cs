using EF_H5.Data;
using EF_H5.Models;
using EF_H5.Services;

namespace EF_C7
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            var svc = new OrderService(new SqlDataContext());

            var allOrders = await svc.GetAllAsync();
            foreach (var o in allOrders)
            {
                Console.WriteLine(o);
                if (o.Products is not null)
                    foreach (var p in o.Products)
                        Console.WriteLine(p);
            }
            Console.WriteLine();

            var fresh = new Order
            {
                CustomerName = "Olga",
                OrderDate = DateTime.Now
            };
            var createdId = await svc.CreateAsync(fresh);
            Console.WriteLine($"Created Id: {createdId}");
            Console.WriteLine();

            var first = await svc.GetByIdAsync(1);
            Console.WriteLine(first);
            Console.WriteLine();

            first.CustomerName = "Updated Olga";
            await svc.UpdateAsync(first);
            Console.WriteLine("Updated");
            Console.WriteLine();

            Console.WriteLine("GetByCustomerNameAsync:");
            var byName = await svc.GetByCustomerNameAsync("Anna");
            Console.WriteLine(byName);
            Console.WriteLine();

            Console.WriteLine("GetAllProductsAsync:");
            var prods = await svc.GetAllProductsAsync();
            foreach (var pr in prods)
                Console.WriteLine(pr);

            Console.WriteLine();
            await svc.DeleteAsync(createdId);
            Console.WriteLine("Deleted");

            Console.ReadKey();
        }
    }
}