using Microsoft.Data.SqlClient;
using System.Data;

namespace CUDDisconnectedApp;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Disconnected Insert/update/delete Example!");
      
        string connectionString = "Server= localhost\\SQLEXPRESS; Database=AdoDotNetDb; Integrated Security=True;Encrypt=True;Trust Server Certificate=True";// connection string to connect to the database
        using (SqlConnection CN = new SqlConnection(connectionString))// create a connection object to connect to the database
        {
            using (SqlDataAdapter DA = new SqlDataAdapter("SELECT * FROM Customers", CN))// create a data adapter object to fill the dataset with data from the database // adaptor is used to fill the dataset with data from the database
            {
                SqlCommandBuilder CMD_BLD = new SqlCommandBuilder(DA);// create a command builder object to generate the insert, update and delete commands for the data adapter
                DataSet DS = new DataSet();// create a dataset object to hold the data from the database
                DA.Fill(DS, "dtCustomers");// fill the dataset with data from the database and name the table as dtCustomers



                foreach (DataRow row in DS.Tables["dtCustomers"].Rows)
                {
                    Console.WriteLine($"Customer ID is {row[0]},Contact Name: {row[1]} and City: {row[2]}");
                }
                //Console.WriteLine("Inserting new row in DataTable");
                //DataRow newRow = DS.Tables[0].NewRow();// create a new row in the datatable
                //newRow["ContactName"] = "Deeps Behrani";// set the value of the ContactName column
                //newRow["City"] = "Bangalore";// set the value of the City column
                //DS.Tables[0].Rows.Add(newRow);// add the new row to the datatable
                //DA.Update(DS.Tables[0]);// update the database with the changes made to the datatable


                //Console.WriteLine("Updating data in DataTable");
                //DataRow existingRow = DS.Tables[0].Rows[5];// get the first row in the datatable
                //existingRow["City"] = "Mumbai";// update the value of the City column
                //DA.Update(DS.Tables[0]);// update the database with the changes made to the datatable

                Console.WriteLine("Deleting data in DataTable");
                DS.Tables[0].Rows[5].Delete();// delete the first row in the datatable
                DA.Update(DS.Tables[0]);// update the database with the changes made to the datatable

            }
        }
    }
}

