//ВНИМАНИЕ!!!
//Если программа при запуске выдала ошибку рантайма, то перезапустите её и всё наладится
//Изначально пыталась реализовать 2-е задание в отдельном .cs файле, но тогда вылезали непонятные ошибки конфликты методов и т.д. 

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;

namespace tasks
{
    public class task1
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 1");
            string path = "Products.json"; // задание 1
            string jsonStr = "";
            int fastStrToInt()
            {
                Console.WriteLine("Вводите индекс товара");
                return Convert.ToInt32(Console.ReadLine());
            }
            double fastStrToDouble()
            {
                Console.WriteLine("Вводите цену товара");
                return Convert.ToDouble(Console.ReadLine());
            }
            string fastStrToStr()
            {
                Console.WriteLine("Вводите название товара");
                return Console.ReadLine();
            }

            Console.WriteLine("Вводите свойства товара 1");
            Product product1 = new Product(fastStrToInt(), fastStrToStr(), fastStrToDouble());
            Console.WriteLine("Вводите свойства товара 2");
            Product product2 = new Product(fastStrToInt(), fastStrToStr(), fastStrToDouble());
            Console.WriteLine("Вводите свойства товара 3");
            Product product3 = new Product(fastStrToInt(), fastStrToStr(), fastStrToDouble());
            Console.WriteLine("Вводите свойства товара 4");
            Product product4 = new Product(fastStrToInt(), fastStrToStr(), fastStrToDouble());
            Console.WriteLine("Вводите свойства товара 5");
            Product product5 = new Product(fastStrToInt(), fastStrToStr(), fastStrToDouble());
            Product[] products = { product1, product2, product3, product4, product5 };

            jsonStr = JsonSerializer.Serialize(products);
            //Console.WriteLine(jsonStr);

            if (!File.Exists(path))
            {
                File.Create(path);
            }

            File.WriteAllText(path, jsonStr);

            Console.WriteLine("Задание 2"); //задание 2
            Product productJson1 = new Product();
            Product productJson2 = new Product();
            Product productJson3 = new Product();
            Product productJson4 = new Product();
            Product productJson5 = new Product();
            Product[] productsJson = JsonSerializer.Deserialize<Product[]>(File.ReadAllText(path));
            double[] prices = new double[productsJson.Length];
            for (int i = 0; i < productsJson.Length; i++)
            {
                prices[i] = productsJson[i].Price;
            }
            for (int i = 0; i < productsJson.Length; i++)
            {
                if (productsJson[i].Price == prices.Max())
                {
                    Console.WriteLine("Самый дорогой продукт {0}", productsJson[i].Name);

                }
            }
        }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }

        public Product(int id = -1, string name = "", double price = -1)
        {
            Id = id;
            Name = name;
            Price = price;
        }
    }
}
