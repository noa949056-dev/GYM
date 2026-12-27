using System.Collections.Generic;

namespace GymDAL
{
    public interface ICustomerDAL
    {
        List<Entities.Customer> GetAllCustomers();
        Entities.Customer GetCustomerById(int id);
        bool AddCustomer(Entities.Customer customer);
        bool UpdateCustomer(Entities.Customer customer);
        bool DeleteCustomer(int id);
    }
}

