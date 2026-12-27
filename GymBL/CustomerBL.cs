using GymDAL;
using System.Collections.Generic;

namespace GymBL
{
    public class CustomerBL : ICustomerBL
    {
        private readonly ICustomerDAL _customerDAL;

        // הזרקת תלות של ה-DAL דרך הבנאי
        public CustomerBL(ICustomerDAL customerDAL)
        {
            _customerDAL = customerDAL;
        }

        public List<Entities.Customer> GetCustomers()
        {
            return _customerDAL.GetAllCustomers();
        }

        public Entities.Customer GetCustomerById(int id)
        {
            return _customerDAL.GetCustomerById(id);
        }

        public bool AddCustomer(Entities.Customer customer)
        {
            return _customerDAL.AddCustomer(customer);
        }

        public bool UpdateCustomer(Entities.Customer customer)
        {
            return _customerDAL.UpdateCustomer(customer);
        }

        public bool DeleteCustomer(int id)
        {
            return _customerDAL.DeleteCustomer(id);
        }
    }
}