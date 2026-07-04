using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedVitals.Domain.Models
{
    // Mapped explicitly to avoid SQL reserved word conflicts
    [Table("App_User")]
    public class AppUser
    {
        [Key]
        public int UserId { get; set; }
        
        [Required]
        public string Username { get; set; } = string.Empty;
        
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        
        public string FullName { get; set; } = string.Empty;
        
        public string Role { get; set; } = string.Empty; // e.g., "Patient", "Doctor"

        // Must use virtual and concrete List for EF Core lazy loading compatibility
        public virtual List<VitalLog> VitalLogs { get; set; } = new List<VitalLog>();
    }
}
