using System;
using System.Collections.Generic;
using System.Linq;

namespace StoreInventory
{
    public enum ProductCategory
    {
        Electronics,
        Clothing,
        Food,
        Books,
        Sports
    }

    public enum MainMenuOption
    {
        AddProduct = 1,
        RemoveProduct = 2,
        OrderSupply = 3,
        SellProduct = 4,
        ShowAllProducts = 5,
        SearchProducts = 6,
        SalesHistory = 7,
        SalesReport = 8,
        Exit = 0
    }

    public enum SearchMenuOption
    {
        ByCode = 1,
        ByName = 2,
        ByCategory = 3
    }

    public class Product
    {
        public string Code { get; private set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public bool InStock => Quantity > 0;
        public ProductCategory Category { get; set; }

        public Product(string name, decimal price, int quantity, ProductCategory category)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название товара не может быть пустым");
            if (price <= 0)
                throw new ArgumentException("Цена должна быть положительной");
            if (quantity < 0)
                throw new ArgumentException("Количество не может быть отрицательным");

            Code = GenerateProductCode();
            Name = name;
            Price = price;
            Quantity = quantity;
            Category = category;
        }

        private string GenerateProductCode()
        {
            return "1" + DateTime.Now.Ticks.ToString().Substring(10);
        }

        public override string ToString()
        {
            return $"Код: {Code}, Название: {Name}, Цена: {Price:C}, " +
                   $"Количество: {Quantity}, В наличии: {(InStock ? "Да" : "Нет")}, " +
                   $"Категория: {Category}";
        }
    }
    public class SaleRecord
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalAmount => UnitPrice * Quantity;
        public DateTime SaleDate { get; set; }

        public SaleRecord(Product product, int quantity)
        {
            ProductCode = product.Code;
            ProductName = product.Name;
            UnitPrice = product.Price;
            Quantity = quantity;
            SaleDate = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{SaleDate:yyyy-MM-dd HH:mm} - {ProductName} ({ProductCode}) - " +
                   $"{Quantity} x {UnitPrice:C} = {TotalAmount:C}";
        }
    }

    public static class InventoryManager
    {
        private static List<Product> products = new List<Product>();

        public static void AddProduct(Product product)
        {
            products.Add(product);
            Console.WriteLine($"Товар '{product.Name}' успешно добавлен!");
        }

        public static bool RemoveProduct(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                Console.WriteLine("Код товара не может быть пустым.");
                return false;
            }

            var product = products.FirstOrDefault(p => p.Code == code);
            if (product != null)
            {
                products.Remove(product);
                Console.WriteLine($"Товар '{product.Name}' успешно удален!");
                return true;
            }
            Console.WriteLine("Товар с указанным кодом не найден.");
            return false;
        }
        public static void OrderSupply(string code, int quantity)
        {
            if (string.IsNullOrEmpty(code))
            {
                Console.WriteLine("Код товара не может быть пустым.");
                return;
            }

            if (quantity <= 0)
            {
                Console.WriteLine("Количество для поставки должно быть положительным.");
                return;
            }

            var product = products.FirstOrDefault(p => p.Code == code);
            if (product != null)
            {
                product.Quantity += quantity;
                Console.WriteLine($"Поставка товара '{product.Name}' на {quantity} единиц выполнена. Новое количество: {product.Quantity}");
            }
            else
            {
                Console.WriteLine("Товар с указанным кодом не найден.");
            }
        }

        public static bool SellProduct(string code, int quantity)
        {
            if (string.IsNullOrEmpty(code))
            {
                Console.WriteLine("Код товара не может быть пустым.");
                return false;
            }

            if (quantity <= 0)
            {
                Console.WriteLine("Количество для продажи должно быть положительным.");
                return false;
            }

            var product = products.FirstOrDefault(p => p.Code == code);
            if (product != null)
            {
                if (product.Quantity >= quantity)
                {
                    product.Quantity -= quantity;
                    Console.WriteLine($"Продажа товара '{product.Name}' в количестве {quantity} единиц выполнена. Остаток: {product.Quantity}");
                    SalesManager.RecordSale(product, quantity);
                    return true;
                }
                else
                {
                    Console.WriteLine($"Недостаточно товара на складе. Доступно: {product.Quantity}, запрошено: {quantity}");
                    return false;
                }
            }
            else
            {
                Console.WriteLine("Товар с указанным кодом не найден.");
                return false;
            }
        }

        public static void DisplayAllProducts()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("Список товаров пуст.");
                return;
            }

            Console.WriteLine("\n=== ВСЕ ТОВАРЫ ===");
            foreach (var product in products)
            {
                Console.WriteLine(product);
            }
        }

        public static void SearchProducts(string searchTerm, SearchMenuOption searchType)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                Console.WriteLine("Поисковый запрос не может быть пустым.");
                return;
            }

            List<Product> results = new List<Product>();

            switch (searchType)
            {
                case SearchMenuOption.ByCode:
                    results = products.Where(p => p.Code.Contains(searchTerm)).ToList();
                    break;
                case SearchMenuOption.ByName:
                    results = products.Where(p => p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
                    break;
                case SearchMenuOption.ByCategory:
                    if (Enum.TryParse(searchTerm, true, out ProductCategory categoryValue))
                    {
                        results = products.Where(p => p.Category == categoryValue).ToList();
                    }
                    else
                    {
                        Console.WriteLine("Неверная категория товара.");
                        return;
                    }
                    break;
            }

            if (results.Count == 0)
            {
                Console.WriteLine("Товары не найдены.");
                return;
            }

            Console.WriteLine($"\n=== РЕЗУЛЬТАТЫ ПОИСКА ({results.Count} найденно) ===");
            foreach (var product in results)
            {
                Console.WriteLine(product);
            }
        }

        public static Product? FindProductByCode(string code)
        {
            if (string.IsNullOrEmpty(code))
                return null;

            return products.FirstOrDefault(p => p.Code == code);
        }

        public static void AddTestData()
        {
            AddProduct(new Product("Ноутбук HP", 50000, 10, ProductCategory.Electronics));
            AddProduct(new Product("Футболка", 1500, 50, ProductCategory.Clothing));
            AddProduct(new Product("Хлеб", 50, 100, ProductCategory.Food));
            AddProduct(new Product("Война и мир", 800, 25, ProductCategory.Books));
            AddProduct(new Product("Футбольный мяч", 2000, 15, ProductCategory.Sports));
        }
    }
    public static class SalesManager
    {
        private static Stack<SaleRecord> salesHistory = new Stack<SaleRecord>();
        private static List<SaleRecord> allSales = new List<SaleRecord>();

        public static void RecordSale(Product product, int quantity)
        {
            var saleRecord = new SaleRecord(product, quantity);
            salesHistory.Push(saleRecord);
            allSales.Add(saleRecord);
        }

        public static void UndoLastSale()
        {
            if (salesHistory.Count == 0)
            {
                Console.WriteLine("История продаж пуста.");
                return;
            }

            var lastSale = salesHistory.Pop();
            var product = InventoryManager.FindProductByCode(lastSale.ProductCode);

            if (product != null)
            {
                product.Quantity += lastSale.Quantity;
                allSales.Remove(lastSale);
                Console.WriteLine($"Отменена последняя продажа: {lastSale.ProductName} x {lastSale.Quantity}");
            }
            else
            {
                Console.WriteLine("Товар из последней продажи не найден в инвентаре.");
            }
        }

        public static void DisplaySalesHistory()
        {
            if (salesHistory.Count == 0)
            {
                Console.WriteLine("История продаж пуста.");
                return;
            }

            Console.WriteLine("\n=== ИСТОРИЯ ПРОДАЖ (последние 10) ===");
            var recentSales = salesHistory.Take(10);
            foreach (var sale in recentSales)
            {
                Console.WriteLine(sale);
            }
        }

        public static void GenerateSalesReport()
        {
            if (allSales.Count == 0)
            {
                Console.WriteLine("Нет данных о продажах.");
                return;
            }

            Console.WriteLine("\n=== ОТЧЕТ О ПРОДАЖАХ ===");
            Console.WriteLine($"Период: {allSales.Min(s => s.SaleDate):yyyy-MM-dd} - {allSales.Max(s => s.SaleDate):yyyy-MM-dd}");
            Console.WriteLine($"Всего продаж: {allSales.Count}");
            Console.WriteLine($"Общее количество проданных товаров: {allSales.Sum(s => s.Quantity)}");
            Console.WriteLine($"Общая сумма продаж: {allSales.Sum(s => s.TotalAmount):C}");

            Console.WriteLine("\nДетали по продажам:");
            foreach (var sale in allSales)
            {
                Console.WriteLine(sale);
            }

            var salesByProduct = allSales.GroupBy(s => s.ProductCode)
                                        .Select(g => new
                                        {
                                            ProductName = g.First().ProductName,
                                            TotalQuantity = g.Sum(s => s.Quantity),
                                            TotalAmount = g.Sum(s => s.TotalAmount)
                                        });

            Console.WriteLine("\nПродажи по товарам:");
            foreach (var productSales in salesByProduct)
            {
                Console.WriteLine($"- {productSales.ProductName}: {productSales.TotalQuantity} шт., {productSales.TotalAmount:C}");
            }
        }
    }
    