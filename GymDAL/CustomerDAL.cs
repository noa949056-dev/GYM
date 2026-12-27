using Gym;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace GymDAL
{
    public class CustomerDAL:ICustomerDAL
    {

        //החזרת כל הלקוחות מהמסד נתונים כולל החבילה והאימונים האישיים שלהם
        public  List<Entities.Customer> GetAllCustomers()
        {
            GymContext ctx = new GymContext();

            try
            {
                List<Entities.Customer> customers = ctx.Customers
                    .Include(c => c.SubscriptionPackage)
                    .Include(c => c.PersonalTrainingSessions)
                    .ToList();

                return customers;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting customers: {ex.Message}");
                return new List<Entities.Customer>();
            }
        }

        public Entities.Customer GetCustomerById(int id)
        {
            using (GymContext ctx = new GymContext())
            {
                try
                {
                    var customer = ctx.Customers
                        .Include(c => c.SubscriptionPackage)
                        .Include(c => c.PersonalTrainingSessions)
                        .FirstOrDefault(c => c.Id == id);

                    return customer;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error getting customer by ID: {ex.Message}");
                    return null;
                }
            }
        }

        public bool AddCustomer(Entities.Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

            using (GymContext ctx = new GymContext())
            {
                ctx.Customers.Add(customer);
                return ctx.SaveChanges() > 0;
            }
        }

        public bool UpdateCustomer(Entities.Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

            using (GymContext ctx = new GymContext())
            {
                try
                {
                    ctx.Customers.Update(customer);
                    return ctx.SaveChanges() > 0;
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    Console.WriteLine($"Error updating customer: {ex.Message}");
                    return false;
                }
            }
        }

        public bool DeleteCustomer(int id)
        {
            using (GymContext ctx = new GymContext())
            {
                try
                {
                    var customer = ctx.Customers.Find(id);
                    if (customer == null)
                    {
                        return false;
                    }

                    ctx.Customers.Remove(customer);
                    return ctx.SaveChanges() > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting customer: {ex.Message}");
                    return false;
                }
            }
        }
    }
}
