using Microsoft.Data.SqlClient;
using System.Data;

namespace PO.DAL;

public class CategoryCrudOperations
{
    // Connection string
    string CN = @"Data Source=localhost\SQLEXPRESS;
                      Initial Catalog=DisconnectedApp;
                      Integrated Security=True;
                      TrustServerCertificate=True;";

    // GET ALL CATEGORIES
    public DataTable GetAllCategories()
    {
        DataTable DT = new DataTable();

        using (SqlConnection CON = new SqlConnection(CN))
        {
            using (SqlCommand CMD = new SqlCommand("GetAllCategories", CON))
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

    // GET CATEGORY DETAILS
    public DataTable GetCategoryDetails(int CategoryId)
    {
        DataTable DT = new DataTable();

        using (SqlConnection CON = new SqlConnection(CN))
        {
            using (SqlCommand CMD = new SqlCommand("GetCategoryDetails", CON))
            {
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.Parameters.AddWithValue("@p_CategoryId", CategoryId);

                using (SqlDataAdapter DA = new SqlDataAdapter(CMD))
                {
                    DA.Fill(DT);
                }
            }
        }

        return DT;
    }

    // INSERT CATEGORY
    public int InsertCategory(string CategoryName)
    {
        int CategoryId = 0;

        using (SqlConnection CON = new SqlConnection(CN))
        {
            using (SqlCommand CMD = new SqlCommand("InsertCategory", CON))
            {
                CMD.CommandType = CommandType.StoredProcedure;

                CMD.Parameters.AddWithValue("@p_CategoryName", CategoryName);

                CON.Open();

                CategoryId = Convert.ToInt32(CMD.ExecuteScalar());
            }
        }

        return CategoryId;
    }

    // UPDATE CATEGORY
    public int UpdateCategory(int CategoryId, string CategoryName)
    {
        int rowsAffected = 0;

        using (SqlConnection CON = new SqlConnection(CN))
        {
            using (SqlCommand CMD = new SqlCommand("UpdateCategory", CON))
            {
                CMD.CommandType = CommandType.StoredProcedure;

                CMD.Parameters.AddWithValue("@p_CategoryId", CategoryId);
                CMD.Parameters.AddWithValue("@p_CategoryName", CategoryName);

                CON.Open();

                rowsAffected = CMD.ExecuteNonQuery();
            }
        }

        return rowsAffected;
    }

    // DELETE CATEGORY
    public int DeleteCategory(int CategoryId)
    {
        int rowsAffected = 0;

        using (SqlConnection CON = new SqlConnection(CN))
        {
            using (SqlCommand CMD = new SqlCommand("DeleteCategory", CON))
            {
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.Parameters.AddWithValue("@p_CategoryId", CategoryId);

                CON.Open();

                rowsAffected = CMD.ExecuteNonQuery();
            }
        }

        return rowsAffected;
    }

    // GET CATEGORIES USING DATASET
    public DataSet GetCategoriesDataSet()
    {
        DataSet DS = new DataSet();

        using (SqlConnection CON = new SqlConnection(CN))
        {
            using (SqlCommand CMD = new SqlCommand("GetAllCategories", CON))
            {
                CMD.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter DA = new SqlDataAdapter(CMD))
                {
                    DA.Fill(DS, "Categories");
                }
            }
        }

        return DS;
    }
}
