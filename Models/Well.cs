using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OilRigManagementV8.Models
{
    public class Well
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string WellNumber { get; set; } = string.Empty;
        
        public double Depth { get; set; }
        
        [Required]
        public string Type { get; set; } = string.Empty;
        
        public double DailyProduction { get; set; }
        
        public DateTime DrillingStarted { get; set; }
        
        public DateTime? CompletionDate { get; set; }
        
        public bool IsProducing { get; set; }
        
        public int OilRigId { get; set; }
        
        // Navigation properties
        public virtual OilRig OilRig { get; set; }
        public virtual ICollection<ProductionRecord> ProductionRecords { get; set; } = new List<ProductionRecord>();
    }
}
