using System;
using System.Collections.Generic;
using System.Text;

namespace MedVitals.Domain.Models
{
    public class Patient
    {
        public Guid Id { get; set; }

        public Guid AppuserId { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string BloodType { get; set; } = string.Empty;

        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
