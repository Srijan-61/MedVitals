using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedVitals.Domain.Models
{
    [Table("App_Patient")]
    public class Patient
    {
        [Key]
        public Guid Id { get; set; }

        public int AppUserId { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string BloodType { get; set; } = string.Empty;

        public virtual AppUser AppUser { get; set; } = null!;

        public virtual List<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
