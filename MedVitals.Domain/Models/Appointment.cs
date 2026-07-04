using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedVitals.Domain.Models
{
    [Table("App_Appointment")]
    public class Appointment
    {
        [Key]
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
