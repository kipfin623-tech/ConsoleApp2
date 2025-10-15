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
