using System;
using WHMsystem.Models;
using WHMsystemBLL;

namespace TestLayer
{
    public class Program
    {
        static void Main(string[] args)
        {

            CustomerService customerService = new CustomerService();

            Customer customer = customerService.GetCustomerById(1000);

            Customer newCustomer = new Customer()
            {
                FirstName = "Zein",
                LastName = "Gh",
                Email = "zeinghra@gmail.com",
                Phone = "09239876348",
                Address = "tishreen suburb"
            };
            customerService.AddNewCustomer(newCustomer);

            Console.WriteLine(newCustomer.CustomerId);
            Console.ReadLine();
        }
    }
}
