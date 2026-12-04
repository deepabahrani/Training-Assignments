using System.Data; // Dataset, DataTable, DataRow, DataColumn, DataRelation, DataView
using Microsoft.Data.SqlClient; // SqlConnection, SqlCommand, SqlDataReader, SqlParameter // provider for microsoft SQL Server




namespace DisconnectApp

{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Disconnected Example!");
            string connectionString = "Server= localhost\\SQLEXPRESS; Database=AdoDotNetDb; Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
            using (SqlConnection CN= new SqlConnection(connectionString))
            {
                using(SqlDataAdapter DA= new SqlDataAdapter("SELECT * FROM Customers", CN))
                {
                    DataSet DS = new DataSet();
                    DA.Fill(DS,"dtCustomers");



                    foreach(DataRow row in DS.Tables["dtCustomers"].Rows)
                    {
                        Console.WriteLine($"Customer ID is {row[0]},Contact Name: {row[1]} and City: {row[2]}");
                    }
                }
            }
        }
    }
}
