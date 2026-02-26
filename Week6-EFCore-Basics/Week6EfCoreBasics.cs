using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using OilRigManagementV8.Data;
using OilRigManagementV8.Models;

namespace Week6_EFCore_Basics
{
    class Week6EfCoreBasics
    {
        public static void Run()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("WEEK 6: ENTITY FRAMEWORK CORE BASICS");
            Console.WriteLine("==========================================");
            
            string connectionString = @"Server=(localdb)\mssqllocaldb;Database=OilRigV8;Trusted_Connection=True;TrustServerCertificate=True;";
            
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(connectionString)
                .Options;
                
            using (var context = new AppDbContext(options))
            {
                // 1. Basic Query - GetAll
                Console.WriteLine("\n1. Basic Query - GetAll():");
                var allRigs = context.OilRigs.ToList();
                Console.WriteLine($"   Found {allRigs.Count} rigs");
                
                // 2. Filtering with Where
                Console.WriteLine("\n2. Filtering with Where:");
                var activeRigs = context.OilRigs.Where(r => r.IsActive).ToList();
                Console.WriteLine($"   Active rigs: {activeRigs.Count}");
                
                // 3. Projection with Select
                Console.WriteLine("\n3. Projection with Select:");
                var rigNames = context.OilRigs
                    .Select(r => new { r.Name, r.Location })
                    .ToList();
                    
                foreach (var rig in rigNames.Take(3))
                {
                    Console.WriteLine($"   {rig.Name} - {rig.Location}");
                }
                
                // 4. Eager Loading (Include)
                Console.WriteLine("\n4. Eager Loading with Include:");
                var rigsWithWells = context.OilRigs
                    .Include(r => r.Wells)
                    .ToList();
                    
                foreach (var rig in rigsWithWells.Take(2))
                {
                    Console.WriteLine($"   {rig.Name} has {rig.Wells.Count} wells");
                }
                
                // 5. Ordering
                Console.WriteLine("\n5. Ordering:");
                var sortedRigs = context.OilRigs
                    .OrderByDescending(r => r.Depth)
                    .ToList();
                    
                foreach (var rig in sortedRigs.Take(3))
                {
                    Console.WriteLine($"   {rig.Name}: {rig.Depth}m");
                }
                
                // 6. Aggregation
                Console.WriteLine("\n6. Aggregation:");
                var avgDepth = context.OilRigs.Average(r => r.Depth);
                var totalRigs = context.OilRigs.Count();
                Console.WriteLine($"   Average depth: {avgDepth:F2}m");
                Console.WriteLine($"   Total rigs: {totalRigs}");
                
                // 7. Add new entity
                Console.WriteLine("\n7. Adding new entity:");
                var newRig = new OilRig
                {
                    Name = "EF Core Demo Rig",
                    Location = "Demo Location",
                    Depth = 1750,
                    InstalledDate = DateTime.Now,
                    IsActive = true,
                    DailyOperatingCost = 22000,
                    Status = "Operational"
                };
                
                context.OilRigs.Add(newRig);
                int saveResult = context.SaveChanges();
                Console.WriteLine($"   Added new rig with ID: {newRig.Id} ({saveResult} row(s) saved)");
                
                // 8. Update entity
                Console.WriteLine("\n8. Updating entity:");
                var rigToUpdate = context.OilRigs.Find(1);
                if (rigToUpdate != null)
                {
                    rigToUpdate.Depth = 1550;
                    context.SaveChanges();
                    Console.WriteLine($"   Updated rig {rigToUpdate.Name} depth to {rigToUpdate.Depth}m");
                }
                
                // 9. Delete entity
                Console.WriteLine("\n9. Deleting entity:");
                var rigToDelete = context.OilRigs.Find(newRig.Id);
                if (rigToDelete != null)
                {
                    context.OilRigs.Remove(rigToDelete);
                    context.SaveChanges();
                    Console.WriteLine($"   Deleted rig {rigToDelete.Name}");
                }
                
                // 10. First/FirstOrDefault
                Console.WriteLine("\n10. First/FirstOrDefault:");
                var firstRig = context.OilRigs.FirstOrDefault();
                Console.WriteLine($"   First rig: {firstRig?.Name}");
                
                // 11. Any/All
                Console.WriteLine("\n11. Any/All:");
                bool hasActive = context.OilRigs.Any(r => r.IsActive);
                bool allDeep = context.OilRigs.All(r => r.Depth > 1000);
                Console.WriteLine($"   Any active? {hasActive}");
                Console.WriteLine($"   All deeper than 1000m? {allDeep}");
                
                // 12. Raw SQL Queries
                Console.WriteLine("\n12. Raw SQL Queries:");
                var sqlRigs = context.OilRigs
                    .FromSqlRaw("SELECT * FROM OilRigs WHERE Location LIKE {0}", "%North%")
                    .ToList();
                Console.WriteLine($"   Rigs in North: {sqlRigs.Count}");
                
                // 13. Execute SQL Command
                Console.WriteLine("\n13. Execute SQL Command:");
                int rows = context.Database.ExecuteSqlRaw(
                    "UPDATE OilRigs SET IsActive = 1 WHERE Location = 'North Sea'");
                Console.WriteLine($"   Updated {rows} rigs");
            }
            
            Console.WriteLine("\n? Week 6 Demo Complete!");
        }
    }
}


