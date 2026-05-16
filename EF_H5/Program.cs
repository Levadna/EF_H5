using EF_H5.DbContext;
using EF_H5.Models;
using EF_H5.Services;

namespace EF_C7
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            var orderService = new OrderService(new DapperContext());
            var orders_with_products = await orderService.GetAllAsync();
            foreach (var order in orders_with_products)
            {
                Console.WriteLine(order);

                foreach (var product in order.Products)
                {
                    Console.WriteLine(product);
                }
            }
            Console.WriteLine();
            
            var newOrder = new Order
            {
                CustomerName = "Olga",
                OrderDate = DateTime.Now
            };
            var id = await orderService.CreateAsync(newOrder);
            Console.WriteLine($"Created Id: {id}");
            Console.WriteLine();
            var order1 = await orderService.GetByIdAsync(1);
            Console.WriteLine(order1);
            Console.WriteLine();
            order1.CustomerName = "Updated Olga";
            await orderService.UpdateAsync(order1);
            Console.WriteLine("Updated");
            Console.WriteLine();
            Console.WriteLine("GetByCustomerNameAsync:");
            var order2 = await orderService.GetByCustomerNameAsync("Anna");
            Console.WriteLine(order2);
            Console.WriteLine();
            Console.WriteLine("GetAllProductsAsync:");
            var products = await orderService.GetAllProductsAsync();

            foreach (var product in products)
            {
                Console.WriteLine(product);
            }
            Console.WriteLine();
            await orderService.DeleteAsync(id);
            Console.WriteLine("Deleted");


            Console.ReadKey();
        }
    }
}