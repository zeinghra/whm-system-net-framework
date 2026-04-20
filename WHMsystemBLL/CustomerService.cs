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
    }
}
