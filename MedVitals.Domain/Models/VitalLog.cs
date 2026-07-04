using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedVitals.Domain.Models
{
    [Table("App_VitalLog")]
    public class VitalLog
    {
        [Key]
        public int LogId { get; set; }
        
        public int HeartRate { get; set; }
        
        public int BloodPressureSystolic { get; set; }
        
        public bool IsCritical { get; set; }

        // Foreign Key
        public int AppUserId { get; set; }
        
        public virtual AppUser User { get; set; } = null!;
    }
}
