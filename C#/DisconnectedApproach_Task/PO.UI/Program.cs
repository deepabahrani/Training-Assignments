
using System.Data;
using PO.DAL;

namespace PO.UI;

internal class Program
{
    static void Main(string[] args)
    {
        // Create objects of all DAL classes
        CustomerCrudOperation customer = new CustomerCrudOperation();
        EmployeeCrudOperations employee = new EmployeeCrudOperations();
        ProductCrudOperations product = new ProductCrudOperations();
        CategoryCrudOperations category = new CategoryCrudOperations();

        int choice;

        do
        {
            Console.WriteLine("\n=================================");
            Console.WriteLine("       DISCONNECTED APP");
            Console.WriteLine("=================================");
            Console.WriteLine("1. Display Customers");
            Console.WriteLine("2. Display Employees");
            Console.WriteLine("3. Display Products");
            Console.WriteLine("4. Display Categories");
            Console.WriteLine("5. Get Customer Details");
            Console.WriteLine("6. Get Employee Details");
            Console.WriteLine("7. Get Product Details");
            Console.WriteLine("8. Get Category Details");
            Console.WriteLine("9. Insert Customer");
            Console.WriteLine("10. Insert Employee");
            Console.WriteLine("11. Insert Product");
            Console.WriteLine("12. Insert Category");
            Console.WriteLine("13. Update Customer");
            Console.WriteLine("14. Update Employee");
            Console.WriteLine("15. Update Product");
            Console.WriteLine("16. Update Category");
            Console.WriteLine("17. Delete Customer");
            Console.WriteLine("18. Delete Employee");
            Console.WriteLine("19. Delete Product");
            Console.WriteLine("20. Delete Category");
            Console.WriteLine("21. Display Customers using DataSet");
            Console.WriteLine("22. Display Employees using DataSet");
            Console.WriteLine("23. Display Products using DataSet");
            Console.WriteLine("24. Display Categories using DataSet");
            Console.WriteLine("0. Exit");

            Console.Write("\nEnter your choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                // =====================================
                // 1. DISPLAY ALL CUSTOMERS
                // =====================================

                case 1:
                    {
                        DataTable DT = customer.GetAllCustomers();

                        Console.WriteLine("\n===== CUSTOMER LIST =====");

                        foreach (DataRow DR in DT.Rows)
                        {
                            Console.WriteLine(
                                $"ID: {DR["CustomerId"]} | " +
                                $"Name: {DR["ContactName"]} | " +
                                $"City: {DR["City"]}");
                        }

                        break;
                    }

                // =====================================
                // 2. DISPLAY ALL EMPLOYEES
                // =====================================

                case 2:
                    {
                        DataTable DT = employee.GetAllEmployees();

                        Console.WriteLine("\n===== EMPLOYEE LIST =====");

                        foreach (DataRow DR in DT.Rows)
                        {
                            Console.WriteLine(
                                $"ID: {DR["EmployeeId"]} | " +
                                $"Name: {DR["EmployeeName"]} | " +
                                $"Department: {DR["Department"]} | " +
                                $"Salary: {DR["Salary"]}");
                        }

                        break;
                    }

                // =====================================
                // 3. DISPLAY ALL PRODUCTS
                // =====================================

                case 3:
                    {
                        DataTable DT = product.GetAllProducts();

                        Console.WriteLine("\n===== PRODUCT LIST =====");

                        foreach (DataRow DR in DT.Rows)
                        {
                            Console.WriteLine(
                                $"ID: {DR["ProductId"]} | " +
                                $"Name: {DR["ProductName"]} | " +
                                $"Price: {DR["Price"]} | " +
                                $"Category: {DR["CategoryName"]}");
                        }

                        break;
                    }

                // =====================================
                // 4. DISPLAY ALL CATEGORIES
                // =====================================

                case 4:
                    {
                        DataTable DT = category.GetAllCategories();

                        Console.WriteLine("\n===== CATEGORY LIST =====");

                        foreach (DataRow DR in DT.Rows)
                        {
                            Console.WriteLine(
                                $"ID: {DR["CategoryId"]} | " +
                                $"Name: {DR["CategoryName"]}");
                        }

                        break;
                    }

                // =====================================
                // 5. GET CUSTOMER DETAILS
                // =====================================

                case 5:
                    {
                        Console.Write("Enter Customer ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        DataTable DT = customer.GetCustomerDetails(id);

                        if (DT.Rows.Count > 0)
                        {
                            foreach (DataRow DR in DT.Rows)
                            {
                                Console.WriteLine(
                                    $"{DR["CustomerId"]} | " +
                                    $"{DR["ContactName"]} | " +
                                    $"{DR["City"]}");
                            }
                        }
                        else
                            Console.WriteLine("Customer not found!");

                        break;
                    }

                // =====================================
                // 6. GET EMPLOYEE DETAILS
                // =====================================

                case 6:
                    {
                        Console.Write("Enter Employee ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        DataTable DT = employee.GetEmployeeDetails(id);

                        if (DT.Rows.Count > 0)
                        {
                            foreach (DataRow DR in DT.Rows)
                            {
                                Console.WriteLine(
                                    $"{DR["EmployeeId"]} | " +
                                    $"{DR["EmployeeName"]} | " +
                                    $"{DR["Department"]} | " +
                                    $"{DR["Salary"]}");
                            }
                        }
                        else
                            Console.WriteLine("Employee not found!");

                        break;
                    }

                // =====================================
                // 7. GET PRODUCT DETAILS
                // =====================================

                case 7:
                    {
                        Console.Write("Enter Product ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        DataTable DT = product.GetProductDetails(id);

                        if (DT.Rows.Count > 0)
                        {
                            foreach (DataRow DR in DT.Rows)
                            {
                                Console.WriteLine(
                                    $"{DR["ProductId"]} | " +
                                    $"{DR["ProductName"]} | " +
                                    $"{DR["Price"]} | " +
                                    $"{DR["CategoryName"]}");
                            }
                        }
                        else
                            Console.WriteLine("Product not found!");

                        break;
                    }

                // =====================================
                // 8. GET CATEGORY DETAILS
                // =====================================

                case 8:
                    {
                        Console.Write("Enter Category ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        DataTable DT = category.GetCategoryDetails(id);

                        if (DT.Rows.Count > 0)
                        {
                            foreach (DataRow DR in DT.Rows)
                            {
                                Console.WriteLine(
                                    $"{DR["CategoryId"]} | " +
                                    $"{DR["CategoryName"]}");
                            }
                        }
                        else
                            Console.WriteLine("Category not found!");

                        break;
                    }

                // =====================================
                // 9. INSERT CUSTOMER
                // =====================================

                case 9:
                    {
                        Console.Write("Enter Contact Name: ");
                        string name = Console.ReadLine() ?? "";

                        Console.Write("Enter City: ");
                        string city = Console.ReadLine() ?? "";

                        int id = customer.InsertCustomer(name, city);

                        Console.WriteLine($"Customer inserted! ID: {id}");

                        break;
                    }

                // =====================================
                // 10. INSERT EMPLOYEE
                // =====================================

                case 10:
                    {
                        Console.Write("Enter Employee Name: ");
                        string name = Console.ReadLine() ?? "";

                        Console.Write("Enter Department: ");
                        string department = Console.ReadLine() ?? "";

                        Console.Write("Enter Salary: ");
                        decimal salary = Convert.ToDecimal(Console.ReadLine());

                        int id = employee.InsertEmployee(name, department, salary);

                        Console.WriteLine($"Employee inserted! ID: {id}");

                        break;
                    }

                // =====================================
                // 11. INSERT PRODUCT
                // =====================================

                case 11:
                    {
                        Console.Write("Enter Product Name: ");
                        string name = Console.ReadLine() ?? "";

                        Console.Write("Enter Price: ");
                        decimal price = Convert.ToDecimal(Console.ReadLine());

                        Console.Write("Enter Category ID: ");
                        int categoryId = Convert.ToInt32(Console.ReadLine());

                        int id = product.InsertProduct(name, price, categoryId);

                        Console.WriteLine($"Product inserted! ID: {id}");

                        break;
                    }

                // =====================================
                // 12. INSERT CATEGORY
                // =====================================

                case 12:
                    {
                        Console.Write("Enter Category Name: ");
                        string name = Console.ReadLine() ?? "";

                        int id = category.InsertCategory(name);

                        Console.WriteLine($"Category inserted! ID: {id}");

                        break;
                    }

                // =====================================
                // 13. UPDATE CUSTOMER
                // =====================================

                case 13:
                    {
                        Console.Write("Enter Customer ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter New Name: ");
                        string name = Console.ReadLine() ?? "";

                        Console.Write("Enter New City: ");
                        string city = Console.ReadLine() ?? "";

                        int result = customer.UpdateCustomer(id, name, city);

                        Console.WriteLine(result > 0
                            ? "Customer updated!"
                            : "Customer not found!");

                        break;
                    }

                // =====================================
                // 14. UPDATE EMPLOYEE
                // =====================================

                case 14:
                    {
                        Console.Write("Enter Employee ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter New Name: ");
                        string name = Console.ReadLine() ?? "";

                        Console.Write("Enter New Department: ");
                        string department = Console.ReadLine() ?? "";

                        Console.Write("Enter New Salary: ");
                        decimal salary = Convert.ToDecimal(Console.ReadLine());

                        int result = employee.UpdateEmployee(
                            id, name, department, salary);

                        Console.WriteLine(result > 0
                            ? "Employee updated!"
                            : "Employee not found!");

                        break;
                    }

                // =====================================
                // 15. UPDATE PRODUCT
                // =====================================

                case 15:
                    {
                        Console.Write("Enter Product ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter New Product Name: ");
                        string name = Console.ReadLine() ?? "";

                        Console.Write("Enter New Price: ");
                        decimal price = Convert.ToDecimal(Console.ReadLine());

                        Console.Write("Enter New Category ID: ");
                        int categoryId = Convert.ToInt32(Console.ReadLine());

                        int result = product.UpdateProduct(
                            id, name, price, categoryId);

                        Console.WriteLine(result > 0
                            ? "Product updated!"
                            : "Product not found!");

                        break;
                    }

                // =====================================
                // 16. UPDATE CATEGORY
                // =====================================

                case 16:
                    {
                        Console.Write("Enter Category ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter New Category Name: ");
                        string name = Console.ReadLine() ?? "";

                        int result = category.UpdateCategory(id, name);

                        Console.WriteLine(result > 0
                            ? "Category updated!"
                            : "Category not found!");

                        break;
                    }

                // =====================================
                // 17. DELETE CUSTOMER
                // =====================================

                case 17:
                    {
                        Console.Write("Enter Customer ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        int result = customer.DeleteCustomer(id);

                        Console.WriteLine(result > 0
                            ? "Customer deleted!"
                            : "Customer not found!");

                        break;
                    }

                // =====================================
                // 18. DELETE EMPLOYEE
                // =====================================

                case 18:
                    {
                        Console.Write("Enter Employee ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        int result = employee.DeleteEmployee(id);

                        Console.WriteLine(result > 0
                            ? "Employee deleted!"
                            : "Employee not found!");

                        break;
                    }

                // =====================================
                // 19. DELETE PRODUCT
                // =====================================

                case 19:
                    {
                        Console.Write("Enter Product ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        int result = product.DeleteProduct(id);

                        Console.WriteLine(result > 0
                            ? "Product deleted!"
                            : "Product not found!");

                        break;
                    }

                // =====================================
                // 20. DELETE CATEGORY
                // =====================================

                case 20:
                    {
                        Console.Write("Enter Category ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        int result = category.DeleteCategory(id);

                        Console.WriteLine(result > 0
                            ? "Category deleted!"
                            : "Category not found!");

                        break;
                    }

                // =====================================
                // 21. CUSTOMERS USING DATASET
                // =====================================

                case 21:
                    {
                        DataSet DS = customer.GetCustomersDataSet();

                        DataTable DT = DS.Tables["Customers"]!;

                        foreach (DataRow DR in DT.Rows)
                        {
                            Console.WriteLine(
                                $"{DR["CustomerId"]} | " +
                                $"{DR["ContactName"]} | " +
                                $"{DR["City"]}");
                        }

                        break;
                    }

                // =====================================
                // 22. EMPLOYEES USING DATASET
                // =====================================

                case 22:
                    {
                        DataSet DS = employee.GetEmployeesDataSet();

                        DataTable DT = DS.Tables["Employees"]!;

                        foreach (DataRow DR in DT.Rows)
                        {
                            Console.WriteLine(
                                $"{DR["EmployeeId"]} | " +
                                $"{DR["EmployeeName"]} | " +
                                $"{DR["Department"]} | " +
                                $"{DR["Salary"]}");
                        }

                        break;
                    }

                // =====================================
                // 23. PRODUCTS USING DATASET
                // =====================================

                case 23:
                    {
                        DataSet DS = product.GetProductsDataSet();

                        DataTable DT = DS.Tables["Products"]!;

                        foreach (DataRow DR in DT.Rows)
                        {
                            Console.WriteLine(
                                $"{DR["ProductId"]} | " +
                                $"{DR["ProductName"]} | " +
                                $"{DR["Price"]} | " +
                                $"{DR["CategoryName"]}");
                        }

                        break;
                    }

                // =====================================
                // 24. CATEGORIES USING DATASET
                // =====================================

                case 24:
                    {
                        DataSet DS = category.GetCategoriesDataSet();

                        DataTable DT = DS.Tables["Categories"]!;

                        foreach (DataRow DR in DT.Rows)
                        {
                            Console.WriteLine(
                                $"{DR["CategoryId"]} | " +
                                $"{DR["CategoryName"]}");
                        }

                        break;
                    }

                case 0:
                    Console.WriteLine("Exiting DisconnectedApp...");
                    break;

                default:
                    Console.WriteLine("Invalid choice! Try again.");
                    break;
            }

        } while (choice != 0);
    }
}
