
using PO.Models;

namespace PO.Repository
{
    public interface ICustomerRepository
    {
        List<Customer> GetAllCustomers();

        Customer GetCustomerById(int id);

        int RegisterNewCustomer(Customer customer);

        int ModifyCustomer(Customer customer);

        int RemoveCustomer(int customerId);
    }
}
