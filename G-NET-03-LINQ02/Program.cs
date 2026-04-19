using G_NET_03_LINQ01;

namespace G_NET_03_LINQ02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var productList = Source.ProductList;
            var customerList = Source.CustomerList;
            #region Q1
            Console.WriteLine($"---------------------------Question 1");
            var most3ExpensiveProdusts= productList.OrderByDescending(p=>p.UnitPrice).Take(3);
            foreach(var product in most3ExpensiveProdusts)
            {
                Console.WriteLine($"name: {product.ProductName} price: {product.UnitPrice}");
            }
            #endregion
            #region Q2
            Console.WriteLine($"---------------------------Question 2");
            int pageNumber = 2;
            int pageSize = 5;
            var pageTwoFromProduct = productList
                                     .Skip((pageNumber - 1) * pageSize)
                                     .Take(pageSize);
            foreach (var product in pageTwoFromProduct)
            {
                Console.WriteLine($"name: {product.ProductName} price: {product.UnitPrice}");
            }
            #endregion
            #region Q3
            Console.WriteLine($"---------------------------Question 3");
            var productLessThan25 = productList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);
            foreach (var product in productLessThan25)
            {
                Console.WriteLine($"name: {product.ProductName} price: {product.UnitPrice}");
            }

            #endregion
            #region Q4
            Console.WriteLine($"---------------------------Question 4");
            var checkinAllProductSeaFood=productList.All(p => p.Category == "Seafood");
            Console.WriteLine($"All Product is Seafood : {checkinAllProductSeaFood}");

            #endregion
            #region Q5
            Console.WriteLine($"---------------------------Question 5");
            int[] ids = { 3, 9, 13, 18 };
            bool containsNine = ids.Contains(9);

            Console.WriteLine(containsNine);
            #endregion
            #region Q6
            Console.WriteLine($"---------------------------Question 6");
            var productGroupedByCategory =productList.GroupBy(p => p.Category);
         
            foreach (var group in productGroupedByCategory)
            {
                Console.WriteLine("-----------------");
                Console.WriteLine($"Group name : {group.Key}    Group Count : {group.Count()}");
               
               
            }
            #endregion
            #region Q7
            Console.WriteLine($"---------------------------Question 7");
            var productGroupedByCategory2 = productList.GroupBy(p => p.Category);
            int count = 0;
            Console.WriteLine("{{{{{");
            foreach (var group in productGroupedByCategory)
            {
                Console.WriteLine("-----------------");
                Console.WriteLine($"Group name : {group.Key}");
                Console.WriteLine("-----------------");
                foreach (var product in group)
                {
                    Console.WriteLine($"name: {product.ProductName} price: {product.UnitPrice}");
                }
                count++;
            }
            Console.WriteLine("}}}}}");
 
            #endregion
            #region Q8
            Console.WriteLine($"---------------------------Question 8");
            var productGroupedCountMoreThan3= productList.GroupBy(p => p.Category).Where(p=>p.Count()>3);
            Console.WriteLine("{{{{{");
            int count2 = 0;
            foreach (var group in productGroupedCountMoreThan3)
            {
                Console.WriteLine("-----------------");
                Console.WriteLine($"Group name : {group.Key}");
                Console.WriteLine("-----------------");
                foreach (var product in group)
                {
                    Console.WriteLine($"name: {product.ProductName} price: {product.UnitPrice}");
                }
                count2++;
            }
            Console.WriteLine("}}}}}");

            #endregion
            #region Q9
            Console.WriteLine($"---------------------------Question 9");
            var customerGroupedByCity = from c in customerList
                                        group c by c.Country into cityGroup
                                        select new
                                        {
                                            City = cityGroup.Key,
                                            Customers = cityGroup.ToList()
                                        };
            foreach (var group in customerGroupedByCity)
            {
                Console.WriteLine($"City: {group.City}");

                foreach (var customer in group.Customers)
                {
                    Console.WriteLine($"Customer: {customer.CustomerID}");
                }

                Console.WriteLine("---------------");
            }
            Console.WriteLine("}}}}}");
            #endregion
            #region Q10
            Console.WriteLine($"---------------------------Question 10");
            var totalUniteInStock= productList.Sum(p => p.UnitsInStock);
            Console.WriteLine($"Sum of Unit In Stock : {totalUniteInStock}");
            #endregion
            #region Q11
            Console.WriteLine($"---------------------------Question 11");
            var productListOrders =productList.OrderBy(p => p.UnitPrice);
            var cheapestProduct = productListOrders.FirstOrDefault();
            var mostExpensiveProduct = productListOrders.LastOrDefault();
            Console.WriteLine($"Cheapest Product : {cheapestProduct} \nMost Expensive Product : {mostExpensiveProduct}");
            #endregion
            #region Q12
            Console.WriteLine($"---------------------------Question 12");
            var produstDistinct=productList.Distinct();
            foreach(var product in produstDistinct)
            {
                Console.WriteLine($"name: {product.ProductName} price: {product.UnitPrice}");
            }
            #endregion
            #region Q13
            Console.WriteLine($"---------------------------Question 13");
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            var setAExpectSetB= setA.Except(setB);
            Console.Write("[");
            foreach(var product in setAExpectSetB)
            {
                Console.Write($" {product} ");
            }
            Console.Write("]");
            #endregion
            #region Q14
            Console.WriteLine($"\n---------------------------Question 14");
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
            var list1ExceptList2 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            Console.Write("[");
            foreach (var item in list1ExceptList2)
            {
                Console.Write($" {item} ");
            }
            Console.Write("]");
            #endregion
            #region Q15
            Console.WriteLine($"\n---------------------------Question 15");
            var productDictionary = productList.ToDictionary(p => p.ProductID);
            Console.WriteLine(productDictionary[18]);
            #endregion
            #region Q16
            Console.WriteLine($"---------------------------Question 16");
            var firstProduct =productList.FirstOrDefault(p => p.UnitPrice > 50);
            Console.WriteLine(firstProduct);
            #endregion
            #region Q17
            Console.WriteLine($"---------------------------Question 17");
            var productGreaterThan500 =productList.FirstOrDefault(p => p.UnitPrice > 500);

            if (productGreaterThan500 != null)
            {
                Console.WriteLine($"{productGreaterThan500.ProductName} - {productGreaterThan500.UnitPrice}");
            }
            else
            {
                Console.WriteLine("No product found");
            }
            #endregion
            #region Q18
            Console.WriteLine($"---------------------------Question 18");
            var row = Enumerable.Range(1, 10)
                        .Select(x => $"7 x {x} = {7 * x}");

            foreach (var item in row)
            {
                Console.WriteLine(item);
            }
            #endregion
            #region Q19
            Console.WriteLine($"---------------------------Question 19");
            var evenNumbers = Enumerable.Range(1, 30)
                .Where(x => x % 2 == 0);

            foreach (var number in evenNumbers)
            {
                Console.WriteLine(number);
            }
            #endregion
            #region Q20
            Console.WriteLine($"---------------------------Question 20");

            var combinedSequence = productList
                                     .Take(3)
                                     .Select(p => p.ProductName)
                                     .Concat(
                                         customerList
                                             .Take(3)
                                             .Select(c => c.CompanyName)
                                     );

            foreach (var item in combinedSequence)
            {
                Console.WriteLine(item);
            }
            #endregion
            #region Q21
            Console.WriteLine($"---------------------------Question 21");

            var result = productList.Zip(customerList,
             (product, customer) => $"{product.ProductName} sold to {customer.CompanyName}");

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            #endregion
        }
    }
}
