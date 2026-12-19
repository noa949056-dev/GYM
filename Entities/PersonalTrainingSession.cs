using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities
{
    public enum SessionStatus
    {
        Scheduled,
        Completed,
        Canceled
    }
    public class PersonalTrainingSession
    {

        public int Id { get; set; }
        public int CustomerId { get; set; }
        [Required]
        public int TrainerId { get; set; }
        public DateTime SessionDateTime { get; set; }
        public int DurationMinutes { get; set; } = 60;
        public SessionStatus Status { get; set; } = SessionStatus.Scheduled;

        // Navigation Properties
        public Customer? Customer { get; set; }
        public Trainer? Trainer { get; set; }
    }
}
