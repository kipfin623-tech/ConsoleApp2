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
