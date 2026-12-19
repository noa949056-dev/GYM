using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class SubscriptionPackage
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationInMonths { get; set; }

        // קשר של אחד-לרבים: לחבילה אחת יש הרבה לקוחות רשומים
        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    }
}
