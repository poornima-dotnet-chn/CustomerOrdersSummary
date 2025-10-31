using System;
using System.Collections.Generic;
using System.Linq;

namespace CustomerOrdersSummary
{
    class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public decimal Amount { get; set; }
        public DateTime OrderDate { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Seed Customers
            List<Customer> customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "John" },
                new Customer { Id = 2, Name = "Priya" },
                new Customer { Id = 3, Name = "Arun" },
                new Customer { Id = 4, Name = "Meena" },
                new Customer { Id = 5, Name = "Karthik" }
            };

            // Seed Orders
            List<Order> orders = new List<Order>
            {
                new Order { Id = 1, CustomerId = 1, Amount = 5000, OrderDate = DateTime.Now.AddDays(-10) },
                new Order { Id = 2, CustomerId = 1, Amount = 7000, OrderDate = DateTime.Now.AddDays(-40) },
                new Order { Id = 3, CustomerId = 2, Amount = 12000, OrderDate = DateTime.Now.AddDays(-5) },
                new Order { Id = 4, CustomerId = 2, Amount = 8000, OrderDate = DateTime.Now.AddDays(-15) },
                new Order { Id = 5, CustomerId = 2, Amount = 6000, OrderDate = DateTime.Now.AddDays(-2) },
                new Order { Id = 6, CustomerId = 3, Amount = 3000, OrderDate = DateTime.Now.AddDays(-1) },
                new Order { Id = 7, CustomerId = 3, Amount = 4000, OrderDate = DateTime.Now.AddDays(-60) },
                new Order { Id = 8, CustomerId = 4, Amount = 9500, OrderDate = DateTime.Now.AddDays(-20) },
                new Order { Id = 9, CustomerId = 4, Amount = 10500, OrderDate = DateTime.Now.AddDays(-3) },
                new Order { Id = 10, CustomerId = 5, Amount = 15000, OrderDate = DateTime.Now.AddDays(-8) },
            };

            // JOIN customers with orders
            var customerOrders = from c in customers
                                 join o in orders on c.Id equals o.CustomerId
                                 select new { c.Name, o.Amount, o.OrderDate };

            Console.WriteLine("=== Joined Data (Customers with Orders) ===");
            foreach (var co in customerOrders)
            {
                Console.WriteLine($"Customer: {co.Name} | Amount: ₹{co.Amount} | Date: {co.OrderDate.ToShortDateString()}");
            }

            Console.WriteLine("\n=== Customer Summary (Grouped by Customer) ===");

            // GROUP by Customer and calculate totals
            var groupedData = from o in orders
                              group o by o.CustomerId into orderGroup
                              join c in customers on orderGroup.Key equals c.Id
                              select new
                              {
                                  CustomerName = c.Name,
                                  OrderCount = orderGroup.Count(),
                                  TotalSpent = orderGroup.Sum(x => x.Amount),
                                  AvgSpent = orderGroup.Average(x => x.Amount)
                              };

            // FILTER customers with more than 2 orders
            var filteredData = groupedData.Where(g => g.OrderCount > 2);

            foreach (var g in filteredData)
            {
                Console.WriteLine($"Customer: {g.CustomerName} | Orders: {g.OrderCount} | Total: ₹{g.TotalSpent} | Avg: ₹{g.AvgSpent}");
            }

            Console.WriteLine("\n=== Orders in Last 30 Days ===");
            DateTime cutoffDate = DateTime.Now.AddDays(-30);

            var recentOrders = from o in orders
                               where o.OrderDate >= cutoffDate
                               join c in customers on o.CustomerId equals c.Id
                               select new { c.Name, o.Amount, o.OrderDate };

            foreach (var ro in recentOrders)
            {
                Console.WriteLine($"Customer: {ro.Name} | Amount: ₹{ro.Amount} | Date: {ro.OrderDate.ToShortDateString()}");
            }

            Console.WriteLine("\n=== End of Report ===");
        }
    }
}
