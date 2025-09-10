using Shopping;
using System.Drawing;
using System.Text;

internal class ShoppingCartSystem
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        ShoppingCart cart = new ShoppingCart();

        Console.WriteLine("Welcome to the Shopping Cart\n");

        bool adding = true;
        while (adding)
        {
            try
            {
                Console.Write("Enter Product ID: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Enter Product Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter Product Price: ");
                decimal price = decimal.Parse(Console.ReadLine());

                Console.Write("Enter Quantity: ");
                int qty = int.Parse(Console.ReadLine());

                if (qty <= 0)
                {
                    Console.WriteLine("Quantity must be greater than 0. Item not added.\n");
                }
                else
                {
                    Product product = new Product(id, name, price);
                    cart.AddItem(product, qty);
                }

                Console.Write("Add another item? (y/n): ");
                string more = Console.ReadLine().ToLower();
                adding = (more == "y");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input. Please enter correct data types.\n");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n");
            }
        }

        cart.DisplayCart();
    }

}
