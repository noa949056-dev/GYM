using Gym;
using System;
using System.Linq;
namespace GymDAL
{

    class Program
    {
        static void Main(string[] args)
        {
            GymContext ctx = new GymContext();

            if (!ctx.Database.EnsureCreated())
            {
                Console.WriteLine("DB has been exists");
            }
            else {

                Console.WriteLine("DB has created");
            }
           
        }

       
        
    }
}