using System;
using System.ComponentModel.DataAnnotations;

namespace OilRigManagementV8.Models
{
    public class ProductionRecord
    {
        [Key]
        public int Id { get; set; }
        
        public DateTime Date { get; set; }
        
        public double OilProduced { get; set; }
        
        public double GasProduced { get; set; }
        
        public double WaterProduced { get; set; }
        
        public double OperatingHours { get; set; }
        
        public int WellId { get; set; }
        
        public int OilRigId { get; set; }
        
        // Navigation properties
        public virtual Well Well { get; set; }
        public virtual OilRig OilRig { get; set; }
    }
}
