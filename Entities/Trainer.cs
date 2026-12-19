using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class Trainer
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Navigation Property
        public ICollection<PersonalTrainingSession> PersonalTrainingSessions { get; set; } = new List<PersonalTrainingSession>();
    }
}

