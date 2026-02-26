using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OilRigManagementV8.Models
{
    public class OilRig
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        public string Location { get; set; } = string.Empty;
        
        public double Depth { get; set; }
        
        public DateTime InstalledDate { get; set; }
        
        public bool IsActive { get; set; }
        
        public decimal DailyOperatingCost { get; set; }
        
        public string Status { get; set; } = "Operational";
        
        [Timestamp]
        public byte[]? RowVersion { get; set; }
        
        // Navigation properties
        public virtual ICollection<Well> Wells { get; set; } = new List<Well>();
        public virtual ICollection<MaintenanceLog> MaintenanceLogs { get; set; } = new List<MaintenanceLog>();
        public virtual ICollection<ProductionRecord> ProductionRecords { get; set; } = new List<ProductionRecord>();
    }
}
