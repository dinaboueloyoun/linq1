using System;
using System.Linq;

namespace ConsoleApp32
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            string[] Arr1 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            int[] Arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };

            var products = ListGenerators.GetProducts();
            var customers = ListGenerators.GetCustomers();

            // ================================
            // LINQ - Restriction Operators
            // ================================
           
            #region 1. Out of stock
            //var outOfStock = from p in products
            //                 where p.UnitsInStock == 0
            //                 select p;
            //Console.WriteLine("\n1. Out of stock products:");
            //foreach (var p in outOfStock)
            //    Console.WriteLine(p.ProductName);
            #endregion

            #region 2. In stock + price > 3
            //var inStockExpensive = from p in products
            //                       where p.UnitsInStock > 0 && p.UnitPrice > 3.00M
            //                       select p;
            //Console.WriteLine("\n2. In stock & price > 3:");
            //foreach (var p in inStockExpensive)
            //    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            #endregion

            #region 3. Digits name shorter than value
            //var shortNameDigits = from n in Arr.Select((name, index) => new { name, index })
            //                      where n.name.Length < n.index
            //                      select n.name;
            //Console.WriteLine("\n3. Digits shorter than value:");
            //foreach (var n in shortNameDigits)
            //    Console.WriteLine(n);
            #endregion

            // ================================
            // LINQ - Ordering Operators
            // ================================
          

            #region 1. Sort products by name
            //var sortedByName = from p in products
            //                   orderby p.ProductName
            //                   select p;
            //Console.WriteLine("\n1. Products sorted by name:");
            //foreach (var p in sortedByName)
            //    Console.WriteLine(p.ProductName);
            #endregion

            #region 2. Case-insensitive sort
            //var caseInsensitive = Arr1.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
            //Console.WriteLine("\n2. Case-insensitive:");
            //foreach (var w in caseInsensitive)
            //    Console.WriteLine(w);
            #endregion

            #region 3. Sort by stock desc
            //var sortByStock = from p in products
            //                  orderby p.UnitsInStock descending
            //                  select p;
            //Console.WriteLine("\n3. By stock desc:");
            //foreach (var p in sortByStock)
            //    Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");
            #endregion

            #region 4. Sort digits by length then alphabetically
            //var sortDigits = from d in Arr
            //                 orderby d.Length, d
            //                 select d;
            //Console.WriteLine("\n4. Digits by length & alphabet:");
            //foreach (var d in sortDigits)
            //    Console.WriteLine(d);
            #endregion

            #region 5. Sort words by length then case-insensitive
            //var sortWords = from w in Arr1
            //                orderby w.Length, w.ToLower()
            //                select w;
            //Console.WriteLine("\n5. Words by length & case-insensitive:");
            //foreach (var w in sortWords)
            //    Console.WriteLine(w);
            #endregion

            #region 6. Products by category then price desc
            //var sortByCatPrice = from p in products
            //                     orderby p.Category, p.UnitPrice descending
            //                     select p;
            //Console.WriteLine("\n6. By category & price desc:");
            //foreach (var p in sortByCatPrice)
            //    Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");
            #endregion

            #region 7. Sort words desc
            //var descSort = from w in Arr1
            //               orderby w.Length, w.ToLower() descending
            //               select w;
            //Console.WriteLine("\n7. Words length then desc:");
            //foreach (var w in descSort)
            //    Console.WriteLine(w);
            #endregion

            #region 8. Digits second letter 'i' reversed
            //var secondI = (from d in Arr
            //               where d.Length > 1 && d[1] == 'i'
            //               select d).Reverse();
            //Console.WriteLine("\n8. Digits second letter 'i' reversed:");
            //foreach (var d in secondI)
            //    Console.WriteLine(d);
            #endregion

            // ================================
            // LINQ - Transformation Operators
            // ================================
         

            #region 1. Product names
            //var namesList = from p in products
            //                select p.ProductName;
            //Console.WriteLine("\n1. Product names:");
            //foreach (var n in namesList)
            //    Console.WriteLine(n);
            #endregion

            #region 2. Upper/lower
            //var mixCase = from w in words
            //              select new { Upper = w.ToUpper(), Lower = w.ToLower() };
            //Console.WriteLine("\n2. Upper & Lower:");
            //foreach (var w in mixCase)
            //    Console.WriteLine($"{w.Upper} / {w.Lower}");
            #endregion

            #region 3. Rename price
            //var selectProducts = from p in products
            //                     select new { p.ProductName, Price = p.UnitPrice, p.Category };
            //Console.WriteLine("\n3. Name & Price:");
            //foreach (var p in selectProducts)
            //    Console.WriteLine($"{p.ProductName} - {p.Price}");
            #endregion

            #region 4. Value = index
            //var matches = from n in Arr2.Select((num, index) => new { num, index })
            //              where n.num == n.index
            //              select n;
            //Console.WriteLine("\n4. Values = Index:");
            //foreach (var n in matches)
            //    Console.WriteLine($"Num {n.num} at index {n.index}");
            #endregion

            #region 5. Pairs a<b
            //var pairs = from a in numbersA
            //            from b in numbersB
            //            where a < b
            //            select new { a, b };
            //Console.WriteLine("\n5. Pairs (a<b):");
            //foreach (var p in pairs)
            //    Console.WriteLine($"{p.a} < {p.b}");
            #endregion

            #region 6. Orders total < 500
            //var ordersUnder500 = from c in customers
            //                     from o in c.Orders
            //                     where o.Total < 500
            //                     select new { c.CustomerID, o.OrderID, o.Total };
            //Console.WriteLine("\n6. Orders < 500:");
            //foreach (var o in ordersUnder500)
            //    Console.WriteLine($"{o.CustomerID} - {o.OrderID} - {o.Total}");
            #endregion

            #region 7. Orders after 1998
            //var ordersAfter1998 = from c in customers
            //                      from o in c.Orders
            //                      where o.OrderDate >= new DateTime(1998, 1, 1)
            //                      select new { c.CustomerID, o.OrderDate };
            //Console.WriteLine("\n7. Orders 1998+:");
            //foreach (var o in ordersAfter1998)
            //    Console.WriteLine($"{o.CustomerID} - {o.OrderDate}");
            #endregion
        }
    }
}
