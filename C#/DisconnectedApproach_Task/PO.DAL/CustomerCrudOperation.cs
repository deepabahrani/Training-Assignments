using Microsoft.Data.SqlClient;
using System.Data;

namespace PO.DAL
{
    public class CustomerCrudOperation
    {
        // Connection string
        string CN = @"Data Source=localhost\SQLEXPRESS;
                      Initial Catalog=DisconnectedApp;
                      Integrated Security=True;
                      TrustServerCertificate=True;";

        // GET ALL CUSTOMERS
        public DataTable GetAllCustomers()
        {
            DataTable DT = new DataTable();

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("GetAllCustomers", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter DA = new SqlDataAdapter(CMD))
                    {
                        DA.Fill(DT);
                    }
                }
            }

            return DT;
        }

        // GET CUSTOMER DETAILS
        public DataTable GetCustomerDetails(int CustomerId)
        {
            DataTable DT = new DataTable();

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("GetCustomerDetails", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;
                    CMD.Parameters.AddWithValue("@p_CustomerId", CustomerId);

                    using (SqlDataAdapter DA = new SqlDataAdapter(CMD))
                    {
                        DA.Fill(DT);
                    }
                }
            }

            return DT;
        }

        // INSERT CUSTOMER
        public int InsertCustomer(string ContactName, string City)
        {
            int CustomerId = 0;

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("InsertCustomer", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;

                    CMD.Parameters.AddWithValue("@p_ContactName", ContactName);
                    CMD.Parameters.AddWithValue("@p_City", City);

                    CON.Open();

                    CustomerId = Convert.ToInt32(CMD.ExecuteScalar());
                }
            }

            return CustomerId;
        }

        // UPDATE CUSTOMER
        public int UpdateCustomer(int CustomerId, string ContactName, string City)
        {
            int rowsAffected = 0;

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("UpdateCustomer", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;

                    CMD.Parameters.AddWithValue("@p_CustomerId", CustomerId);
                    CMD.Parameters.AddWithValue("@p_ContactName", ContactName);
                    CMD.Parameters.AddWithValue("@p_City", City);

                    CON.Open();

                    rowsAffected = CMD.ExecuteNonQuery();
                }
            }

            return rowsAffected;
        }

        // DELETE CUSTOMER
        public int DeleteCustomer(int CustomerId)
        {
            int rowsAffected = 0;

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("DeleteCustomer", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;
                    CMD.Parameters.AddWithValue("@p_CustomerId", CustomerId);

                    CON.Open();

                    rowsAffected = CMD.ExecuteNonQuery();
                }
            }

            return rowsAffected;
        }

        // GET CUSTOMERS USING DATASET
        public DataSet GetCustomersDataSet()
        {
            DataSet DS = new DataSet();

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("GetAllCustomers", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter DA = new SqlDataAdapter(CMD))
                    {
                        DA.Fill(DS, "Customers");
                    }
                }
            }

            return DS;
        }
    }
}
