class OrderProcessing
{
    static void Main()
    {

        string userName;
        string productName;
        int quantity;
        double price;

        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"--- Order {i} ---");

            Console.Write("Customer name: ");
            userName = Console.ReadLine();

            Console.Write("Product name: ");
            productName = Console.ReadLine();

            Console.Write("Amount: ");
            quantity = Convert.ToInt32(Console.ReadLine());

            Console.Write("Price: ");
            price = Convert.ToDouble(Console.ReadLine());

            double total = quantity * price;

            Console.WriteLine("\nThe Order info:");
            Console.WriteLine($"Customer: {userName}");
            Console.WriteLine($"Product: {productName}");
            Console.WriteLine($"Amoubt: {quantity}");
            Console.WriteLine($"Price: {price}");
            Console.WriteLine($"Total price: {total}");

            Console.WriteLine("--------------------------\n");
        }

        Console.WriteLine("Done.");
    }
}