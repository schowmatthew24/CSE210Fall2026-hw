using System;
class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("1734 Shook Street", "Rexburg", "ID", "USA");
        Customer customer1 = new Customer("Sadie Satch", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Electric Scooter", "KB-141", 265.50, 1));
        order1.AddProduct(new Product("Lightning Charger (4 ft)", "CB-432", 9.99, 1));
        order1.AddProduct(new Product("Adidas Slip on Shoes", "DR-745", 48.00, 1));
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"\nTotal Price (incl. $5 USA shipping): ${order1.CalculateTotalCost():F2}");
        Console.WriteLine("\n========================================\n");
        
        Address address2 = new Address("1225 31st Street", "Toronto", "ON", "CANADA");
        Customer customer2 = new Customer("Connor Liam", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Nike Air Force 1", "MK-447", 89.99, 1));
        order2.AddProduct(new Product("Feastables Chocolate Bars", "OP-322", 3.50, 4));
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"\nTotal Price (incl. $35 Int'l shipping): ${order2.CalculateTotalCost():F2}");
    }
}