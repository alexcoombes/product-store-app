using System;

namespace ProductStore
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.Write("How many products do you want to enter? ");
            int numProducts = InputValue(1, 100);

            Product[] products = new Product[numProducts];
            GetProductData(products);

            Console.WriteLine("\n--- Product List ---");
            Product.DisplayAllProducts(products);

            Product.CalculateRevenue(products);

            GetProductLists(products);
        }

        public static int InputValue(int min, int max)
        {
            int number;
            do
            {
                if (int.TryParse(Console.ReadLine(), out number) && number >= min && number <= max)
                    return number;
                Console.WriteLine($"Enter a number between {min} and {max}:");
            } while (true);
        }

        public static double InputDouble(double min, double max)
        {
            double value;
            do
            {
                if (double.TryParse(Console.ReadLine(), out value) && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Enter a value between {min} and {max}:");
            } while (true);
        }

        public static bool CheckString(string id)
        {
            return id.Length == 4 && char.IsLower(id[0]) && id[1] == '-' &&
                   char.IsDigit(id[2]) && char.IsDigit(id[3]);
        }

        private static void GetProductData(Product[] products)
        {
            for (int i = 0; i < products.Length; i++)
            {
                Console.WriteLine($"\nProduct #{i + 1}");
                DisplayCategories();

                string id;
                do
                {
                    Console.Write("Enter product ID (format c-99): ");
                    id = Console.ReadLine();
                    if (!CheckString(id))
                        Console.WriteLine("Invalid format. Example: a-23.");
                } while (!CheckString(id));

                Console.Write("Enter product name: ");
                string name = Console.ReadLine();

                Console.Write("Enter quantity (1-1000): ");
                int quantity = InputValue(1, 1000);

                Console.Write("Enter price (1-10000): ");
                double price = InputDouble(1, 10000);

                products[i] = new Product(id, name, quantity, price);
            }
        }

        private static void GetProductLists(Product[] products)
        {
            Console.WriteLine("\n--- Query Products by Category ---");
            while (true)
            {
                DisplayCategories();
                Console.Write("Enter category code or 'exit': ");
                string input = Console.ReadLine().ToLower();

                if (input == "exit") break;

                int catIndex = FindCategoryIndex(input);
                if (catIndex == -1)
                {
                    Console.WriteLine("Invalid category.");
                    continue;
                }

                string categoryName = Product.categoryNames[catIndex];
                int count = 0;
                Console.WriteLine($"\nProducts in {categoryName}:");
                foreach (var p in products)
                {
                    if (p.ProductCategoryName == categoryName)
                    {
                        Console.WriteLine(p);
                        count++;
                    }
                }
                Console.WriteLine(count == 0
                    ? $"No products found in {categoryName}."
                    : $"Total products: {count}");
            }
        }

        private static void DisplayCategories()
        {
            Console.WriteLine("Valid product categories:");
            for (int i = 0; i < Product.categoryCodes.Length; i++)
                Console.WriteLine($"  {Product.categoryCodes[i]} - {Product.categoryNames[i]}");
        }

        private static int FindCategoryIndex(string code)
        {
            for (int i = 0; i < Product.categoryCodes.Length; i++)
                if (code == Product.categoryCodes[i])
                    return i;
            return -1;
        }
    }

    public class Product
    {
        public static string[] categoryCodes = { "e-", "b-", "a-", "t-", "o-" };
        public static string[] categoryNames = { "Electronics", "Books", "Apparel", "Toys", "Others" };

        private string productID;
        private string productCategoryName;

        public string ProductName { get; set; }
        public int ProductQuantity { get; set; }
        public double ProductPrice { get; set; }

        public string ProductID
        {
            get => productID;
            set
            {
                string code = value.Substring(0, 2);
                string num = value.Substring(2);
                bool found = false;
                for (int i = 0; i < categoryCodes.Length - 1; i++)
                    if (code == categoryCodes[i])
                    {
                        productID = value;
                        productCategoryName = categoryNames[i];
                        found = true;
                        break;
                    }
                if (!found)
                {
                    productID = "o-" + num;
                    productCategoryName = categoryNames[4];
                }
            }
        }

        public string ProductCategoryName => productCategoryName;

        public Product() : this("o-00", "Unknown", 0, 0) { }

        public Product(string id, string name, int qty, double price)
        {
            ProductID = id;
            ProductName = name;
            ProductQuantity = qty;
            ProductPrice = price;
        }

        public override string ToString() =>
            $"ID: {ProductID}, Category: {ProductCategoryName}, Name: {ProductName}, Qty: {ProductQuantity}, Price: ${ProductPrice:F2}";

        public static void DisplayAllProducts(Product[] products)
        {
            foreach (var p in products)
                Console.WriteLine(p);
        }

        public static double CalculateRevenue(Product[] products)
        {
            double total = 0;
            foreach (var p in products)
                total += p.ProductPrice * p.ProductQuantity;
            Console.WriteLine($"\nTotal Revenue: ${total:F2}");
            return total;
        }
    }
}
