using System;
using System.Collections.Generic;
using System.Text;

namespace MedVitals.Domain.Models
{
    public class Appointment
    {
        public Guid Id { get; set; }

        public DateTime ScheduledAt { get; set; }

        public string Reason { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public Guid PatientId { get; set; }

        public Guid DoctorId { get; set; }

        public virtual Doctor Doctor { get; set; } = null!;

        public virtual Patient Patient { get; set; } = null!;


    }
}
