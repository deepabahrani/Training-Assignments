
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace PO.DAL
{
    public class EmployeeCrudOperations
    {
        // Connection string
        string CN = @"Data Source=localhost\SQLEXPRESS;
                      Initial Catalog=DisconnectedApp;
                      Integrated Security=True;
                      TrustServerCertificate=True;";

        // GET ALL EMPLOYEES
        public DataTable GetAllEmployees()
        {
            DataTable DT = new DataTable();

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("dbo.GetAllEmployees", CON))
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

        // GET EMPLOYEE DETAILS
        public DataTable GetEmployeeDetails(int EmployeeId)
        {
            DataTable DT = new DataTable();

            using (SqlConnection CON = new SqlConnection(CN))
            {
                // FIXED: Use GetEmployeeDetails instead of GetAllEmployees
                using (SqlCommand CMD = new SqlCommand("dbo.GetEmployeeDetails", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;

                    CMD.Parameters.AddWithValue("@p_EmployeeId", EmployeeId);

                    using (SqlDataAdapter DA = new SqlDataAdapter(CMD))
                    {
                        DA.Fill(DT);
                    }
                }
            }

            return DT;
        }

        // INSERT EMPLOYEE
        public int InsertEmployee(string EmployeeName, string Department, decimal Salary)
        {
            int EmployeeId = 0;

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("dbo.InsertEmployee", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;

                    CMD.Parameters.AddWithValue("@p_EmployeeName", EmployeeName);
                    CMD.Parameters.AddWithValue("@p_Department", Department);
                    CMD.Parameters.AddWithValue("@p_Salary", Salary);

                    CON.Open();

                    EmployeeId = Convert.ToInt32(CMD.ExecuteScalar());
                }
            }

            return EmployeeId;
        }

        // UPDATE EMPLOYEE
        public int UpdateEmployee(int EmployeeId, string EmployeeName,
                                  string Department, decimal Salary)
        {
            int rowsAffected = 0;

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("dbo.UpdateEmployee", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;

                    CMD.Parameters.AddWithValue("@p_EmployeeId", EmployeeId);
                    CMD.Parameters.AddWithValue("@p_EmployeeName", EmployeeName);
                    CMD.Parameters.AddWithValue("@p_Department", Department);
                    CMD.Parameters.AddWithValue("@p_Salary", Salary);

                    CON.Open();

                    rowsAffected = CMD.ExecuteNonQuery();
                }
            }

            return rowsAffected;
        }

        // DELETE EMPLOYEE
        public int DeleteEmployee(int EmployeeId)
        {
            int rowsAffected = 0;

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("dbo.DeleteEmployee", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;

                    CMD.Parameters.AddWithValue("@p_EmployeeId", EmployeeId);

                    CON.Open();

                    rowsAffected = CMD.ExecuteNonQuery();
                }
            }

            return rowsAffected;
        }

        // GET EMPLOYEES USING DATASET
        public DataSet GetEmployeesDataSet()
        {
            DataSet DS = new DataSet();

            using (SqlConnection CON = new SqlConnection(CN))
            {
                using (SqlCommand CMD = new SqlCommand("dbo.GetAllEmployees", CON))
                {
                    CMD.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter DA = new SqlDataAdapter(CMD))
                    {
                        DA.Fill(DS, "Employees");
                    }
                }
            }

            return DS;
        }
    }
}
