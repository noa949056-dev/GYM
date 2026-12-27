using System.Collections.Generic;

namespace GymBL
{
    public interface ICustomerBL
    {
        List<Entities.Customer> GetCustomers();
        Entities.Customer GetCustomerById(int id);
        bool AddCustomer(Entities.Customer customer);
        bool UpdateCustomer(Entities.Customer customer);
        bool DeleteCustomer(int id);
    }
}