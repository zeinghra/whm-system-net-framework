using System.Collections.Generic;
using System.Linq.Expressions;
using WHMsystemDAL;
using WHMsystemModels;

namespace WHMsystemBLL
{
    public class CustomerService
    {
        private CustomerRepository _customersRepo = new CustomerRepository();

        public Customer GetCustomerById(int id)
        {
            return _customersRepo.GetCustomerById(id);
        }
        public bool AddNewCustomer(Customer customer)
        {
            return _customersRepo.AddNewCustomer(customer);
        }
        public bool DeleteCustomerById(int id)
        {
            return _customersRepo.DeleteCustomer(id);
        }
        
        public bool UpdateCustomer(Customer customer)
        {
            return _customersRepo.UpdateCustomer(customer);
        }

        public List<Customer> GetAllCustomers()
        {
            return _customersRepo.GetAllCustomers();
        }
    }
}
