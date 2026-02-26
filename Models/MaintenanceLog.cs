using System;
using System.ComponentModel.DataAnnotations;

namespace OilRigManagementV8.Models
{
    public class MaintenanceLog
    {
        [Key]
        public int Id { get; set; }
        
        public DateTime MaintenanceDate { get; set; }
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public string Technician { get; set; } = string.Empty;
        
        public decimal Cost { get; set; }
        
        public TimeSpan Duration { get; set; }
        
        public bool IsCompleted { get; set; }
        
        public int OilRigId { get; set; }
        
        // Navigation property
        public virtual OilRig OilRig { get; set; }
    }
}
