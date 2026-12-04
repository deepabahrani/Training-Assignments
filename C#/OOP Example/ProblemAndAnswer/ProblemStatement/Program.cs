

//namespace ProblemStatement;

//internal class Customer
//{
//    public int CustomerId { get; set; }
//    public string ContactName { get; set; }
//    public string City { get; set; }
//}

//internal class Program
//{
//    static void Main(string[] args)
//    {
//        Console.WriteLine("Customer Count City Wise");

//        // Calling the method
//        List<Customer> customers = GetAllCustomers();

//        // Dictionary stores City and its customer count
//        Dictionary<string, int> cityCount = new Dictionary<string, int>();

//        // Foreach loop to check each customer
//        foreach (Customer customer in customers)
//        {
//            // Check whether city already exists
//            if (cityCount.ContainsKey(customer.City))
//            {
//                // Increase count by 1
//                cityCount[customer.City]++;
//            }
//            else
//            {
//                // Add new city with count 1
//                cityCount.Add(customer.City, 1);
//            }
//        }

//        // Display total customers in each city
//        foreach (var city in cityCount)
//        {
//            Console.WriteLine(city.Key + " : " + city.Value);
//        }
//    }

//    // Method to return all customers
//    private static List<Customer> GetAllCustomers()
//    {
//        List<Customer> customers = new List<Customer>()
//        {
//            new Customer { CustomerId = 1, ContactName = "Deepa", City = "Mumbai" },
//            new Customer { CustomerId = 2, ContactName = "Rahul", City = "Pune" },
//            new Customer { CustomerId = 3, ContactName = "Priya", City = "Mumbai" },
//            new Customer { CustomerId = 4, ContactName = "Amit", City = "Delhi" },
//            new Customer { CustomerId = 5, ContactName = "Neha", City = "Pune" },
//            new Customer { CustomerId = 6, ContactName = "Raj", City = "Mumbai" },
//            new Customer { CustomerId = 7, ContactName = "Sneha", City = "Delhi" }
//        };

//        return customers;
//    }
//}
//// other way is list city and count 


//var finalResult = from customer in GetAllCustomers()
//                  group customer by customer.City into customerGroup
//                  select new
//                  {
//                      City = CustomerGroup.key,
//                      Count = customerGroup.Count()
//                  };
//    foreach (var res in finalResult){
//    Console.WriteLine($"In ");
//    }


namespace ProblemStatement;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Problem Statement - Find total numbers of customers in each city!");
        Dictionary<string, int> cityCount = new Dictionary<string, int>();

        //foreach (var customer in GetAllCustomers())
        //{

        //    if (cityCount.ContainsKey(customer.City))
        //    {
        //        cityCount[customer.City]++;
        //    }
        //    else
        //    {
        //        cityCount[customer.City] = 1;
        //    }
        //}

        //foreach (var item in cityCount)
        //{
        //    Console.WriteLine($"City is: {item.Key} Customers are: {item.Value}");
        //}

        //Console.WriteLine();

        //var finalResult = from customer in GetAllCustomers()
        //                  group customer by customer.City into cityGroup
        //                  select new
        //                  {
        //                      City = cityGroup.Key,
        //                      Count = cityGroup.Count()
        //                  };

        //foreach (var item in finalResult)
        //{
        //    Console.WriteLine($"City is: {item.City} Customers are: {item.Count}");
        //}

        //var query1 = from customer in GetAllCustomers()
        //             select customer;


        //var query1 = from customer in GetAllCustomers() where customer.City == "Chicago"
        //             select customer;

        //var query1 = from customer in GetAllCustomers() orderby customer.City, customer.ContactName descending select customer;
        var query1 = from customer in GetAllCustomers()
                     group customer by customer.City into cityGroup
                     select new
                     {
                         City = cityGroup.Key,
                         Count = cityGroup.Count()
                     };
        foreach (var item in query1)
        {
            Console.WriteLine($"City: {item.City} Customers: {item.Count}");
        }
    }
    var query2 = from order in GetAllOrders()
                 join customer in GetAllCustomers() on order.CustomerId equals customer.CustomerId
                 select new
                 {
                     OrderId = order.OrderId,
                     CustomerName = customer.ContactName,
                     City = customer.City,
                     OrderDate = order.OrderDate,
                     ShipDate = order.RequiredDate
                 };
    private static List<Customer> GetAllCustomers()
    {
        return new List<Customer>
        {
            new() { CustomerId = 1, ContactName = "John Doe", City = "Chicago" },
            new() { CustomerId = 2, ContactName = "Jane Smith", City = "Los Angeles" },
            new Customer { CustomerId = 3, ContactName = "Michael Johnson", City = "Chicago" },
            new Customer { CustomerId = 4, ContactName = "Sarah Williams", City = "Los Angeles" }
        };
    }


    private static List<Order> GetAllOrders()
    {
        return new List<Order>
        {
             new() {OrderId = 101, OrderDate= DateTime.Now, RequiredDate = DateTime.Now, CustomerId = 2},
             new() {OrderId = 201, OrderDate= DateTime.Now, RequiredDate = DateTime.Now, CustomerId = 2},
             new Order () {OrderId = 301, OrderDate= DateTime.Now, RequiredDate = DateTime.Now, CustomerId = 1},
             new Order () {OrderId = 401, OrderDate= DateTime.Now, RequiredDate = DateTime.Now, CustomerId = 3},

        };

    }
}

private static IEnumberable<Product> GetAllProducts()
    {
       
    }
private static List<OrderItem>(){

    }





