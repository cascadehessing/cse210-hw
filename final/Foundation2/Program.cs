
using System;

class Program
{
    static void Main(string[] args)
    {
        // Create first customer and address
        Address address1 = new Address(
            "123 Main Street",
            "Rexburg",
            "Idaho",
            "USA"
        );

        Customer customer1 = new Customer("John Smith", address1);

        // Create first order
        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Laptop", "P100", 800.00, 1));
        order1.AddProduct(new Product("Mouse", "P101", 25.00, 2));
        order1.AddProduct(new Product("Keyboard", "P102", 50.00, 1));


        // Create second customer and address
        Address address2 = new Address(
            "45 Maple Road",
            "Toronto",
            "Ontario",
            "Canada"
        );

        Customer customer2 = new Customer("Sarah Johnson", address2);

        // Create second order
        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Headphones", "P200", 75.00, 1));
        order2.AddProduct(new Product("Phone Case", "P201", 20.00, 2));
        order2.AddProduct(new Product("Charger", "P202", 15.00, 1));


        // Store orders in a list
        List<Order> orders = new List<Order>();

        orders.Add(order1);
        orders.Add(order2);


        // Display order information
        foreach (Order order in orders)
        {
            Console.WriteLine("==============================");

            Console.WriteLine(order.GetPackingLabel());

            Console.WriteLine(order.GetShippingLabel());

            Console.WriteLine($"Total Price: ${order.GetTotalCost():F2}");

            Console.WriteLine("==============================");
            Console.WriteLine();
        }
    }
}
