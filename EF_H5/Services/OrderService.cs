using Dapper;
using EF_H5.DbContext;
using EF_H5.Models;
using EF_H5.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_H5.Services
{
    public class OrderService : IOrderRepository
    {
        private readonly DapperContext _context;

        public OrderService(DapperContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(Order order)
        {
            var sql = """
                INSERT INTO Orders(CustomerName, OrderDate)
                VALUES(@CustomerName, @OrderDate);

                SELECT CAST(SCOPE_IDENTITY() as int);
                """;

            using var connection = _context.CreateConnection();

            var id = await connection.ExecuteScalarAsync<int>(sql, order);

            return id;
        }

        public async Task DeleteAsync(int id)
        {
            var sql = "DELETE FROM Orders WHERE Id = @Id";

            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            var sql = """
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

            using var connection = _context.CreateConnection();

            var ordersDictionary = new Dictionary<int, Order>();

            var orders = await connection.QueryAsync<Order, Product, Order>(
                sql,
                (order, product) =>
                {
                    if (!ordersDictionary.TryGetValue(order.Id, out var currentOrder))
                    {
                        currentOrder = order;
                        currentOrder.Products = [];

                        ordersDictionary.Add(currentOrder.Id, currentOrder);
                    }

                    if (product is not null)
                    {
                        currentOrder.Products.Add(product);
                    }

                    return currentOrder;
                },
                splitOn: "Id"
                );

            return ordersDictionary.Values;
        }

        public async Task<IEnumerable<Order>> GetAsync()
        {
            var sql = "SELECT * FROM Orders";

            using var connection = _context.CreateConnection();

            var orders = await connection.QueryAsync<Order>(sql);

            return orders;
        }

        public async Task<Order> GetByIdAsync(int id)
        {
            var sql = """
                SELECT *
                FROM Orders
                WHERE Id = @Id
                """;

            using var connection = _context.CreateConnection();

            var order = await connection.QueryFirstOrDefaultAsync<Order>(
                sql,
                new { Id = id });

            return order;
        }

        public async Task UpdateAsync(Order order)
        {
            var sql = """
                UPDATE Orders
                SET
                    CustomerName = @CustomerName,
                    OrderDate = @OrderDate
                WHERE Id = @Id
                """;

            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(sql, order);
        }

        public async Task<Order> GetByCustomerNameAsync(string customerName)
        {
            var sql = """
                SELECT *
                FROM Orders
                WHERE CustomerName = @CustomerName
                """;

            using var connection = _context.CreateConnection();

            var order = await connection.QueryFirstOrDefaultAsync<Order>(
                sql,
                new { CustomerName = customerName });

            return order;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            var sql = "SELECT * FROM Products";

            using var connection = _context.CreateConnection();

            var products = await connection.QueryAsync<Product>(sql);

            return products;
        }
    }
}
