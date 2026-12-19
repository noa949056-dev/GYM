using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Entities;

namespace Gym
{
    public class GymContext : DbContext
    {
        public DbSet<Entities.Customer> Customers { get; set; }

        public DbSet<Entities.Trainer> Trainers { get; set; }

        public DbSet<Entities.PersonalTrainingSession> PersonalTraining { get; set; }

        public DbSet<Entities.SubscriptionPackage> SubscriptionPackages { get; set; }

        public DbSet<Entities.ActiveHours> ActiveHours { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");

            }
            

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // נתוני Seed לחבילות מנוי (מותאם למאפייני SubscriptionPackage שלך)
            modelBuilder.Entity<Entities.SubscriptionPackage>().HasData(
                new Entities.SubscriptionPackage
                {
                    Id = 1,
                    Name = "מנוי חופשי חודשי",
                    Description = "גישה חופשית למתקני חדר הכושר",
                    Price = 220m,
                    DurationInMonths = 1
                },
                new Entities.SubscriptionPackage
                {
                    Id = 2,
                    Name = "חבילת PRO + חוגים",
                    Description = "גישה חופשית + כניסה ללא הגבלה לכל החוגים",
                    Price = 320m,
                    DurationInMonths = 3
                }
            );

            // נתוני Seed ללקוחות (מותאם למאפייני Customer שלך)
            modelBuilder.Entity<Entities.Customer>().HasData(
                new Entities.Customer
                {
                    Id = 1,
                    FirstName = "נועה",
                    LastName = "כהן",
                    IdentityNumber = "214567890",
                    PhoneNumber = "052-1234567",
                    Email = "noa@example.com",
                    City = "ירושלים",
                    SubscriptionPackageId = 2,
                    SubscriptionStartDate = new DateTime(2026, 11, 24),
                    SubscriptionEndDate = new DateTime(2027, 2, 24),
                    IsSubscriptionActive = true
                },
                new Entities.Customer
                {
                    Id = 2,
                    FirstName = "מאיה",
                    LastName = "לוי",
                    IdentityNumber = "318945612",
                    PhoneNumber = "054-9876543",
                    Email = "maya@example.com",
                    City = "תל אביב",
                    SubscriptionPackageId = 1,
                    SubscriptionStartDate = new DateTime(2026, 11, 1),
                    SubscriptionEndDate = new DateTime(2026, 12, 1),
                    IsSubscriptionActive = true
                }
            );
        }




    }
}
