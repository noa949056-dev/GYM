using System;
using System.Collections.Generic;
using System.Text;

namespace Entities

{
   public class ActiveHours
    {
        public int Id { get; set; }
       
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}
