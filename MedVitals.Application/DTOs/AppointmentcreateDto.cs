using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MedVitals.Application.DTOs
{
    public class AppointmentCreateDto
    {
        

        public DateTime ScheduledAt { get; set; }

        public string Reason { get; set; } = string.Empty;

        public Guid PatientId { get; set; }

        public Guid DoctorId { get; set; }

        

    }
}
