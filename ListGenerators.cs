using System;
using System.Collections.Generic;

namespace ConsoleApp32
{
    public class Product
    {
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }

    public class Order
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }
    }

    public class Customer
    {
        public string CustomerID { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public List<Order> Orders { get; set; } = new List<Order>();
    }

    public static class ListGenerators
    {
        public static List<Product> GetProducts()
        {
            return new List<Product>
            {
                new Product { ProductName = "Chai", Category = "Beverages", UnitPrice = 18.00M, UnitsInStock = 39 },
                new Product { ProductName = "Chang", Category = "Beverages", UnitPrice = 19.00M, UnitsInStock = 17 },
                new Product { ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10.00M, UnitsInStock = 13 },
                new Product { ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22.00M, UnitsInStock = 53 },
                new Product { ProductName = "Chef Anton's Gumbo Mix", Category = "Condiments", UnitPrice = 21.35M, UnitsInStock = 0 },
                new Product { ProductName = "Grandma's Boysenberry Spread", Category = "Condiments", UnitPrice = 25.00M, UnitsInStock = 120 },
                new Product { ProductName = "Uncle Bob's Organic Dried Pears", Category = "Produce", UnitPrice = 30.00M, UnitsInStock = 15 },
                new Product { ProductName = "Northwoods Cranberry Sauce", Category = "Condiments", UnitPrice = 40.00M, UnitsInStock = 6 },
                new Product { ProductName = "Mishi Kobe Niku", Category = "Meat/Poultry", UnitPrice = 97.00M, UnitsInStock = 29 },
                new Product { ProductName = "Ikura", Category = "Seafood", UnitPrice = 31.00M, UnitsInStock = 31 }
            };
        }

        public static List<Customer> GetCustomers()
        {
            return new List<Customer>
            {
                new Customer
                {
                    CustomerID = "ALFKI",
                    CompanyName = "Alfreds Futterkiste",
                    City = "Berlin",
                    Orders = new List<Order>
                    {
                        new Order { OrderID = 10643, OrderDate = new DateTime(1997, 8, 25), Total = 814.50M },
                        new Order { OrderID = 10692, OrderDate = new DateTime(1997, 10, 3), Total = 878.00M },
                        new Order { OrderID = 10702, OrderDate = new DateTime(1997, 10, 13), Total = 330.00M }
                    }
                },
                new Customer
                {
                    CustomerID = "ANATR",
                    CompanyName = "Ana Trujillo Emparedados y helados",
                    City = "México D.F.",
                    Orders = new List<Order>
                    {
                        new Order { OrderID = 10308, OrderDate = new DateTime(1996, 9, 18), Total = 88.80M },
                        new Order { OrderID = 10625, OrderDate = new DateTime(1997, 8, 8), Total = 479.75M },
                        new Order { OrderID = 10759, OrderDate = new DateTime(1997, 11, 28), Total = 320.00M }
                    }
                }
            };
        }
    }
}
