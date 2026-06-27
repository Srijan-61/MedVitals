using System;
using System.Collections.Generic;
using System.Text;

namespace MedVitals.Application.DTOs
{
    public class AppointmentResponseDto
    {
        public Guid Id { get; set; }
        public DateTime ScheduledAt { get; set; }
        public string Reason { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
    }
}
