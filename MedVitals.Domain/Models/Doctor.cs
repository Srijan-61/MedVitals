using System;
using System.Collections.Generic;
using System.Text;

namespace MedVitals.Domain.Models
{
    public class Doctor
    {
        public Guid Id { get; set; }

        public Guid AppUserId { get; set; }
        public string specialization { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;

        public virtual AppUser AppUser { get; set; } = null!;
 
        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();


    }
}
