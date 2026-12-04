
using Microsoft.Data.SqlClient;
using PO.Models;
using PO.Repository;

namespace PO.Dal
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly string _connectionString;

        public CustomerRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // GET ALL CUSTOMERS
        public List<Customer> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Customers";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Customer customer = new Customer();

                    customer.CustomerId = Convert.ToInt32(reader["CustomerId"]);
                    customer.CustomerName = reader["CustomerName"].ToString();
                    customer.Email = reader["Email"].ToString();
                    customer.Phone = reader["Phone"].ToString();
                    customer.City = reader["City"].ToString();

                    customers.Add(customer);
                }
            }

            return customers;
        }

        // GET CUSTOMER BY ID
        public Customer GetCustomerById(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Customers WHERE CustomerId = @CustomerId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Customer customer = new Customer();

                    customer.CustomerId = Convert.ToInt32(reader["CustomerId"]);
                    customer.CustomerName = reader["CustomerName"].ToString();
                    customer.Email = reader["Email"].ToString();
                    customer.Phone = reader["Phone"].ToString();
                    customer.City = reader["City"].ToString();

                    return customer;
                }
            }

            return null;
        }

        // REGISTER CUSTOMER
        public int RegisterNewCustomer(Customer customer)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Customers
                (CustomerName, Email, Phone, City)
                VALUES
                (@CustomerName, @Email, @Phone, @City)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerName", customer.CustomerName);
                cmd.Parameters.AddWithValue("@Email", customer.Email);
                cmd.Parameters.AddWithValue("@Phone", customer.Phone);
                cmd.Parameters.AddWithValue("@City", customer.City);

                con.Open();

                return cmd.ExecuteNonQuery();
            }
        }

        // UPDATE CUSTOMER
        public int ModifyCustomer(Customer customer)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Customers SET
                CustomerName = @CustomerName,
                Email = @Email,
                Phone = @Phone,
                City = @City
                WHERE CustomerId = @CustomerId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerId", customer.CustomerId);
                cmd.Parameters.AddWithValue("@CustomerName", customer.CustomerName);
                cmd.Parameters.AddWithValue("@Email", customer.Email);
                cmd.Parameters.AddWithValue("@Phone", customer.Phone);
                cmd.Parameters.AddWithValue("@City", customer.City);

                con.Open();

                return cmd.ExecuteNonQuery();
            }
        }

        // DELETE CUSTOMER
        public int RemoveCustomer(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Customers WHERE CustomerId = @CustomerId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerId", customerId);

                con.Open();

                return cmd.ExecuteNonQuery();
            }
        }
    }
}
