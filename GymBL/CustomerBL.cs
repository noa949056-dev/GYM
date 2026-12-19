using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using GymDAL;
using Gym;
using Entities;

namespace GymBL
{
    public class CustomerBL
    {
        public List<Entities.Customer> GetCustomers()
        { 
            return new CustomerDAL().GetAllCustomers();
        }

        public Entities.Customer GetCustomerById(int id)
        {
            return new CustomerDAL().GetCustomerById(id);
        }

        public bool AddCustomer(Entities.Customer customer)
        {
            return new CustomerDAL().AddCustomer(customer);
        }

        public bool UpdateCustomer(Entities.Customer customer)
        {
            return new CustomerDAL().UpdateCustomer(customer);
        }

        public bool DeleteCustomer(int id)
        {
            return new CustomerDAL().DeleteCustomer(id);
        }
    }
}
