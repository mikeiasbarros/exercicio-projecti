using System.Globalization;
using projecti.Entities;

namespace projecti;

class Program
{
    public static void Main(string[] args)
    {
        List<Product> values = new List<Product>();
        Console.Write("Enter the number of products: ");
        int qteOptions = int.Parse(Console.ReadLine() ?? "Inválido");
        for (int c = 1; c <= qteOptions; c++)
        {
            Console.WriteLine($"Product #{c} data:");
            Console.Write("Common, used or imported (c/u/i)? ");
            string isImported = Console.ReadLine() ?? "Invalid value";
            if (isImported == "c")
            {
                // caso o produto seja comum
                Console.Write("Name: ");
                string productName = Console.ReadLine() ?? "Invalid value";
                Console.Write("Price: ");
                double priceProduct = double.Parse(Console.ReadLine() ?? "Invalid value");

                Product commonProduct = new Product();
                commonProduct.ProductName = productName;
                commonProduct.Price = priceProduct;

                values.Add(commonProduct);
            }
            else if (isImported == "u")
            {
                //caso o produto seja usado
                Console.Write("Name: ");
                string productName = Console.ReadLine() ?? "Invalid value";
                Console.Write("Price: ");
                double priceProduct = double.Parse(Console.ReadLine() ?? "Invalid value");
                Console.Write("Manufacture date (DD/MM/YYYY): ");
                DateTime manufactureDate = DateTime.Parse(Console.ReadLine() ?? "");

                // instancia
                UsedProduct usedProduct = new UsedProduct();
                usedProduct.ProductName = productName;
                usedProduct.Price = priceProduct;
                usedProduct.ManufactureDate = manufactureDate;
                
                values.Add(usedProduct);
            } else if (isImported == "i")
            {
                Console.Write("Name: ");
                string productName = Console.ReadLine() ?? "Invalid value";
                Console.Write("Price: ");
                double priceProduct = double.Parse(Console.ReadLine() ?? "Invalid value"1);
                Console.Write("Customs fee: ");
                double customsFee = double.Parse(Console.ReadLine() ?? "");

                ImportedProduct importedProduct = new ImportedProduct();
                importedProduct.ProductName = productName;
                importedProduct.Price = priceProduct;
                importedProduct.CustomsFee = customsFee;
                
                values.Add(importedProduct);


            }
            else
            {
                Console.WriteLine("Ocorreu um erro");
            }
        }

        foreach (var i in values)
        {
            Console.WriteLine(i);
        }
        
    }
}

// string name = Console.ReadLine() ?? "Invalid";
// double price = double.Parse(Console.ReadLine() ?? "Invalid");