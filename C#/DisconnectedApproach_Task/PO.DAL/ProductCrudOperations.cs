
using Microsoft.Data.SqlClient;
using System.Data;

namespace PO.DAL
{
    public class ProductCrudOperations
    {
        // Connection string
        string CN = @"Data Source=localhost\SQLEXPRESS;
                      Initial Catalog=DisconnectedApp;
                      Integrated Security=True;
                      TrustServerCertificate=True;";

        // GET ALL PRODUCTS
        public DataTable GetAllProducts()
        {
            DataTable DT = new DataTable();

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("GetAllProducts", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter DA = new SqlDataAdapter(CMD)) // adapter is used to fill the DataTable with data from the database
                    {
                        DA.Fill(DT); // Fill the DataTable with data from the database
                    }
                    
                }
            }

            return DT;
        }

        // GET PRODUCT DETAILS
        public DataTable GetProductDetails(int ProductId)
        {
            DataTable DT = new DataTable();

            using (SqlConnection CON = new SqlConnection(CN)) // sql connection is used to connect to the database
            {
                using (SqlCommand CMD = new SqlCommand("GetProductDetails", CON)) // sql command is used to execute the stored procedure
                {
                    CMD.CommandType = CommandType.StoredProcedure;// set the command type to stored procedure
                    CMD.Parameters.AddWithValue("@p_ProductId", ProductId); // add the parameter to the command

                    using (SqlDataAdapter DA = new SqlDataAdapter(CMD)) // adapter is used to fill the DataTable with data from the database
                    {
                        DA.Fill(DT);
                    }
                }
            }

            return DT;
        }

        // INSERT PRODUCT
        public int InsertProduct(string ProductName, decimal Price, int CategoryId)
        {
            int ProductId = 0;

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("InsertProduct", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;

                    CMD.Parameters.AddWithValue("@p_ProductName", ProductName);
                    CMD.Parameters.AddWithValue("@p_Price", Price);
                    CMD.Parameters.AddWithValue("@p_CategoryId", CategoryId);

                    CON.Open();

                    ProductId = Convert.ToInt32(CMD.ExecuteScalar());
                }
            }

            return ProductId;
        }

        // UPDATE PRODUCT
        public int UpdateProduct(int ProductId, string ProductName,
                                 decimal Price, int CategoryId)
        {
            int rowsAffected = 0;

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("UpdateProduct", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;

                    CMD.Parameters.AddWithValue("@p_ProductId", ProductId);
                    CMD.Parameters.AddWithValue("@p_ProductName", ProductName);
                    CMD.Parameters.AddWithValue("@p_Price", Price);
                    CMD.Parameters.AddWithValue("@p_CategoryId", CategoryId);

                    CON.Open();

                    rowsAffected = CMD.ExecuteNonQuery();
                }
            }

            return rowsAffected;
        }

        // DELETE PRODUCT
        public int DeleteProduct(int ProductId)
        {
            int rowsAffected = 0;

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("DeleteProduct", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;
                    CMD.Parameters.AddWithValue("@p_ProductId", ProductId);

                    CON.Open();

                    rowsAffected = CMD.ExecuteNonQuery();
                }
            }

            return rowsAffected;
        }

        // GET PRODUCTS USING DATASET
        public DataSet GetProductsDataSet()
        {
            DataSet DS = new DataSet();

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("GetAllProducts", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter DA = new SqlDataAdapter(CMD))
                    {
                        DA.Fill(DS, "Products");
                    }
                }
            }

            return DS;
        }
    }
}
