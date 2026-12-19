using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        [Required]
        public string IdentityNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(15)]
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string? City { get; set; }

        // פרטי המנוי של הלקוח
        public int SubscriptionPackageId { get; set; }
        public DateTime SubscriptionStartDate { get; set; }
        public DateTime SubscriptionEndDate { get; set; }
        public bool IsSubscriptionActive { get; set; } = true;

        // Navigation Properties
        public SubscriptionPackage? SubscriptionPackage { get; set; }
        public ICollection<PersonalTrainingSession> PersonalTrainingSessions { get; set; } = new List<PersonalTrainingSession>();
    }
}
