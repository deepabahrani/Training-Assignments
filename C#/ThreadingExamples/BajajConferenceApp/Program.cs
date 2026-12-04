
using Microsoft.Data.SqlClient;
using System.Data;
// using PO.Models;  // Uncomment if Customer class is in PO.Models

namespace BajajConferenceApp;

internal class Program
{
    // FIX 1: Declare connection string
    private readonly string _connectionString =
        @"Server=localhost\SQLEXPRESS;Database=AdoDotNetDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

    // FIX 2: Create Program object instead of object type
    private static Program customerCrud = new Program();

    static void Main(string[] args)
    {
        Console.WriteLine("Arrange Conference");
        Console.WriteLine("Delete Customer Information!");

        int updateResult = customerCrud.DeleteCustomer(7);

        if (updateResult > 0)
        {
            Console.WriteLine("Customer Removed Successful!");
        }
        else
        {
            Console.WriteLine("Customer Not Removed!");
        }
    }

    public int InsertCustomer(Customer customer)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "InsertCustomer";

                CMD.Parameters.AddWithValue("@p_ContactName", customer.ContactName);
                CMD.Parameters.AddWithValue("@p_City", customer.City);

                int result = CMD.ExecuteNonQuery();

                CN.Close();

                if (result > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
        }
    }

    public int UpdateCustomer(Customer customer)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "UpdateCustomer";

                CMD.Parameters.AddWithValue("@p_CustomerId", customer.CustomerId);
                CMD.Parameters.AddWithValue("@p_ContactName", customer.ContactName);
                CMD.Parameters.AddWithValue("@p_City", customer.City);

                int result = CMD.ExecuteNonQuery();

                CN.Close();

                if (result > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
        }
    }

    public int DeleteCustomer(int customerId)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "DeleteCustomer";

                CMD.Parameters.AddWithValue("@p_CustomerId", customerId);

                int result = CMD.ExecuteNonQuery();

                CN.Close();

                if (result > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
        }
    }

    //----------------- Main()

    // Register New Customer

    // Customer cust1 = new Customer()
    // {
    //     ContactName = "John Mark",
    //     City = "Berlin"
    // };

    // int result = customerCrud.InsertCustomer(cust1);

    // if (result > 0)
    // {
    //     Console.WriteLine("Customer Registration Successful!");
    // }
    // else
    // {
    //     Console.WriteLine("Customer Registration unsuccessful!");
    // }


    // Modify Customer Information!

    // Customer cust2 = new Customer()
    // {
    //     CustomerId = 7,
    //     ContactName = "John Mark",
    //     City = "Delhi"
    // };

    // int updateResult = customerCrud.UpdateCustomer(cust2);

    // if (updateResult > 0)
    // {
    //     Console.WriteLine("Customer Update Successful!");
    // }
    // else
    // {
    //     Console.WriteLine("Customer Update unsuccessful!");
    // }

}
