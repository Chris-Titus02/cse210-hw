using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("123 Main St", "Rexburg", "ID", "USA");
        Customer customer1 = new Customer("John Smith", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Notebook", "N100", 3.00, 5));
        order1.AddProduct(new Product("Pen Pack", "P200", 4.50, 2));
        order1.AddProduct(new Product("Backpack", "B300", 25.00, 1));

        Address address2 = new Address("45 Queen St", "Toronto", "Ontario", "Canada");
        Customer customer2 = new Customer("Emma Brown", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Headphones", "H400", 40.00, 1));
        order2.AddProduct(new Product("Phone Case", "C500", 12.00, 2));

        List<Order> orders = new List<Order>();
        orders.Add(order1);
        orders.Add(order2);

        foreach (Order order in orders)
        {
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine($"Total Price: ${order.GetTotalPrice():0.00}");
            Console.WriteLine("----------------------------------");
        }
    }
}
