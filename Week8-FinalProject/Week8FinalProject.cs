using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OilRigManagementV8.Data;
using OilRigManagementV8.Interfaces;
using OilRigManagementV8.Models;
using OilRigManagementV8.Repositories;

namespace Week8_FinalProject
{
    class Week8FinalProject
    {
        public static async Task Run()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("WEEK 8: FINAL PROJECT - COMPLETE SYSTEM");
            Console.WriteLine("==========================================");
            
            string connectionString = @"Server=(localdb)\mssqllocaldb;Database=OilRigV8;Trusted_Connection=True;TrustServerCertificate=True;";
            
            // Setup DI
            var services = new ServiceCollection();
            services.AddDbContext<AppDbContext>(options => 
                options.UseSqlServer(connectionString)
                       .UseLazyLoadingProxies());
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IRepository<OilRig>, Repository<OilRig>>();
            
            var serviceProvider = services.BuildServiceProvider();
            
            using (var scope = serviceProvider.CreateScope())
            {
                var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                
                // Ensure database is created
                await context.Database.EnsureCreatedAsync();
                
                // 1. CRUD Operations Overview
                Console.WriteLine("\n1. COMPLETE CRUD OPERATIONS:");
                
                // CREATE
                Console.WriteLine("   • CREATE: Adding new oil rig");
                var newRig = new OilRig
                {
                    Name = "Final Project Rig",
                    Location = "Final Location",
                    Depth = 2000,
                    InstalledDate = DateTime.Now,
                    IsActive = true,
                    DailyOperatingCost = 25000,
                    Status = "Operational"
                };
                uow.OilRigs.Add(newRig);
                await uow.CompleteAsync();
                Console.WriteLine($"     Added rig with ID: {newRig.Id}");
                
                // READ
                Console.WriteLine("   • READ: Retrieving rigs");
                var allRigs = await uow.OilRigs.GetAllAsync();
                Console.WriteLine($"     Total rigs: {allRigs.Count()}");
                
                var rig = await uow.OilRigs.GetByIdAsync(1);
                Console.WriteLine($"     Rig 1: {rig?.Name}");
                
                // UPDATE
                Console.WriteLine("   • UPDATE: Modifying rig");
                if (rig != null)
                {
                    rig.Depth = 2100;
                    uow.OilRigs.Update(rig);
                    await uow.CompleteAsync();
                    Console.WriteLine($"     Updated rig depth to {rig.Depth}m");
                }
                
                // DELETE (soft delete via IsActive)
                Console.WriteLine("   • DELETE: Soft delete via IsActive flag");
                var rigToDeactivate = await uow.OilRigs.GetByIdAsync(2);
                if (rigToDeactivate != null)
                {
                    rigToDeactivate.IsActive = false;
                    await uow.CompleteAsync();
                    Console.WriteLine($"     Deactivated rig {rigToDeactivate.Name}");
                }
                
                // 2. Relationships
                Console.WriteLine("\n2. WORKING WITH RELATIONSHIPS:");
                var rigWithWells = await context.OilRigs
                    .Include(r => r.Wells)
                    .FirstOrDefaultAsync(r => r.Id == 1);
                    
                if (rigWithWells != null)
                {
                    Console.WriteLine($"   Rig: {rigWithWells.Name}");
                    Console.WriteLine($"   Wells: {rigWithWells.Wells.Count}");
                    
                    // Add a new well
                    var newWell = new Well
                    {
                        WellNumber = "W100",
                        Depth = 1800,
                        Type = "Oil",
                        DailyProduction = 600,
                        DrillingStarted = DateTime.Now.AddMonths(-2),
                        IsProducing = true,
                        OilRigId = rigWithWells.Id
                    };
                    context.Wells.Add(newWell);
                    await context.SaveChangesAsync();
                    Console.WriteLine($"   Added new well: {newWell.WellNumber}");
                }
                
                // 3. Transaction
                Console.WriteLine("\n3. TRANSACTION WITH MULTIPLE OPERATIONS:");
                uow.BeginTransaction();
                try
                {
                    var maintenanceLog = new MaintenanceLog
                    {
                        OilRigId = 1,
                        MaintenanceDate = DateTime.Now,
                        Description = "Routine maintenance",
                        Technician = "John Smith",
                        Cost = 5000,
                        Duration = TimeSpan.FromHours(4),
                        IsCompleted = true
                    };
                    context.MaintenanceLogs.Add(maintenanceLog);
                    await context.SaveChangesAsync();
                    
                    var productionRecord = new ProductionRecord
                    {
                        OilRigId = 1,
                        WellId = 1,
                        Date = DateTime.Today,
                        OilProduced = 550,
                        GasProduced = 320,
                        WaterProduced = 45,
                        OperatingHours = 24
                    };
                    context.ProductionRecords.Add(productionRecord);
                    await context.SaveChangesAsync();
                    
                    uow.CommitTransaction();
                    Console.WriteLine("   Transaction committed - added maintenance log and production record");
                }
                catch
                {
                    uow.RollbackTransaction();
                    Console.WriteLine("   Transaction rolled back");
                }
                
                // 4. Aggregates and Reporting
                Console.WriteLine("\n4. AGGREGATES AND REPORTING:");
                var stats = new
                {
                    TotalRigs = await context.OilRigs.CountAsync(),
                    ActiveRigs = await context.OilRigs.CountAsync(r => r.IsActive),
                    TotalWells = await context.Wells.CountAsync(),
                    TotalProduction = await context.ProductionRecords.SumAsync(p => p.OilProduced),
                    AvgDepth = await context.OilRigs.AverageAsync(r => r.Depth)
                };
                
                Console.WriteLine($"   Total Rigs: {stats.TotalRigs}");
                Console.WriteLine($"   Active Rigs: {stats.ActiveRigs}");
                Console.WriteLine($"   Total Wells: {stats.TotalWells}");
                Console.WriteLine($"   Total Oil Production: {stats.TotalProduction:F0} barrels");
                Console.WriteLine($"   Average Rig Depth: {stats.AvgDepth:F0}m");
                
                // 5. Search functionality
                Console.WriteLine("\n5. SEARCH FUNCTIONALITY:");
                var searchTerm = "North";
                var searchResults = await context.OilRigs
                    .Where(r => r.Name.Contains(searchTerm) || r.Location.Contains(searchTerm))
                    .ToListAsync();
                Console.WriteLine($"   Found {searchResults.Count} rigs matching '{searchTerm}'");
                
                // 6. Pagination
                Console.WriteLine("\n6. PAGINATION:");
                int pageSize = 2;
                int pageNumber = 1;
                var pagedRigs = await context.OilRigs
                    .OrderBy(r => r.Name)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
                Console.WriteLine($"   Page {pageNumber}: {pagedRigs.Count} rigs");
                foreach (var r in pagedRigs)
                {
                    Console.WriteLine($"     - {r.Name}");
                }
                
                // 7. Performance metrics
                Console.WriteLine("\n7. PERFORMANCE METRICS:");
                var topProducers = await context.ProductionRecords
                    .GroupBy(p => p.OilRigId)
                    .Select(g => new { RigId = g.Key, Total = g.Sum(p => p.OilProduced) })
                    .OrderByDescending(x => x.Total)
                    .Take(3)
                    .ToListAsync();
                    
                Console.WriteLine("   Top 3 producing rigs:");
                foreach (var item in topProducers)
                {
                    var rigName = await context.OilRigs
                        .Where(r => r.Id == item.RigId)
                        .Select(r => r.Name)
                        .FirstOrDefaultAsync();
                    Console.WriteLine($"     {rigName}: {item.Total:F0} barrels");
                }
            }
            
            Console.WriteLine("\n==========================================");
            Console.WriteLine("? FINAL PROJECT DEMO COMPLETE!");
            Console.WriteLine("? ALL WEEKS 1-8 IMPLEMENTED!");
            Console.WriteLine("==========================================");
            Console.WriteLine("\nProject Features:");
            Console.WriteLine("  • Complete CRUD operations");
            Console.WriteLine("  • Repository & Unit of Work patterns");
            Console.WriteLine("  • EF Core with relationships");
            Console.WriteLine("  • Transactions and concurrency");
            Console.WriteLine("  • Search and pagination");
            Console.WriteLine("  • Aggregates and reporting");
            Console.WriteLine("  • Design patterns (Factory, Singleton, Strategy, Observer)");
            Console.WriteLine("  • Performance optimizations");
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}


