
using PO.Models;
using PO.Repository;

namespace PO.Application
{
    public class CustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public List<Customer> GetAllCustomers()
        {
            return _customerRepository.GetAllCustomers();
        }

        public Customer GetCustomerById(int id)
        {
            return _customerRepository.GetCustomerById(id);
        }

        public int RegisterNewCustomer(Customer customer)
        {
            return _customerRepository.RegisterNewCustomer(customer);
        }

        public int ModifyCustomer(Customer customer)
        {
            return _customerRepository.ModifyCustomer(customer);
        }

        public int RemoveCustomer(int customerId)
        {
            return _customerRepository.RemoveCustomer(customerId);
        }
    }
}
