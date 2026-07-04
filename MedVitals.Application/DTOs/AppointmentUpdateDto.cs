using System;

namespace MedVitals.Application.DTOs
{
    public class AppointmentUpdateDto
    {
        public DateTime? ScheduledAt { get; set; }
        public string? Reason { get; set; }
        public bool? IsCompleted { get; set; }
    }
}
