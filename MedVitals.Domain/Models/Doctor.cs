using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedVitals.Domain.Models
{
    [Table("App_Doctor")]
    public class Doctor
    {
        [Key]
        public Guid Id { get; set; }

        public int AppUserId { get; set; }
        
        public string Specialization { get; set; } = string.Empty;
        
        public string LicenseNumber { get; set; } = string.Empty;

        public virtual AppUser AppUser { get; set; } = null!;
 
        public virtual List<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
