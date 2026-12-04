using Microsoft.Data.SqlClient;
using System.Data;

namespace PO.Dal
{
    public class Class1
    {
        public class Customer
        {
            public int CustomerId { get; set; }
            public string ContactName { get; set; } = string.Empty;
            public string City { get; set; } = string.Empty;
        }


    
    }
}
