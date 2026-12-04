namespace OneDArray;

internal class Order
{
    // Order class
   
    
        public int OrderId { get; set; }
        public string CustomerName { get; set; }

        // Constructor
        public Order(int orderId, string customerName)
        {
            OrderId = orderId;
            CustomerName = customerName;
        }

        public void Display()
        {
            Console.WriteLine("Order ID: " + OrderId);
            Console.WriteLine("Customer Name: " + CustomerName);
            Console.WriteLine("-------------------");
        }
    }
