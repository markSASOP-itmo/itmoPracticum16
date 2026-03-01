//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Text.Json;
//using System.IO;

//namespace tasks
//{
//    public class task2
//    {
//        public static void Main1(string[] args)
//        {
//            string path1 = "Products.json";
//            string deserializzedStr = File.ReadAllText(path1);

//            //Product productJson1 = new Product();
//            //Product productJson2 = new Product();
//            //Product productJson3 = new Product();
//            //Product productJson4 = new Product();
//            //Product productJson5 = new Product();

//            Product[] products = JsonSerializer.Deserialize<Product[]>(File.ReadAllText(path1));
//            double[] prices = new double[products.Length];
//            for (int i = 0; i < products.Length; i++)
//            {
//                prices[i] = products[i].Price;
//            }
//            for (int i = 0; i < products.Length; i++)
//            {
//                if (products[i].Price == prices.Max())
//                {
//                    Console.WriteLine("Самый дорогой продукт {0}", products[i].Name);

//                }
//            }

//        }
       
//    }
 
//}
