using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OilRigManagementV8.Data;
using OilRigManagementV8.Models;
using OilRigManagementV8.Patterns;

namespace Week7_EFCore_Advanced
{
    class Week7EfCoreAdvanced
    {
        public static async Task Run()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("WEEK 7: ENTITY FRAMEWORK CORE ADVANCED");
            Console.WriteLine("==========================================");
            
            string connectionString = @"Server=(localdb)\mssqllocaldb;Database=OilRigV8;Trusted_Connection=True;TrustServerCertificate=True;";
            
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(connectionString)
                .EnableSensitiveDataLogging()
                .LogTo(Console.WriteLine, LogLevel.Information)
                .Options;
                
            using (var context = new AppDbContext(options))
            {
                // 1. Global Query Filters
                Console.WriteLine("\n1. GLOBAL QUERY FILTERS:");
                var activeRigs = context.OilRigs.ToList();
                Console.WriteLine($"   Active rigs (filter applied): {activeRigs.Count}");
                
                var allRigs = context.OilRigs.IgnoreQueryFilters().ToList();
                Console.WriteLine($"   All rigs (filter bypassed): {allRigs.Count}");
                
                // 2. Transactions
                Console.WriteLine("\n2. TRANSACTIONS:");
                using (var transaction = await context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        context.ProductionRecords.Add(new ProductionRecord
                        {
                            OilRigId = 1,
                            WellId = 1,
                            Date = DateTime.Today,
                            OilProduced = 500,
                            GasProduced = 300,
                            WaterProduced = 50,
                            OperatingHours = 24
                        });
                        
                        await context.SaveChangesAsync();
                        await transaction.CommitAsync();
                        Console.WriteLine("   Transaction committed");
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        Console.WriteLine("   Transaction rolled back");
                    }
                }
                
                // 3. Concurrency Handling
                Console.WriteLine("\n3. CONCURRENCY HANDLING:");
                try
                {
                    var rig1 = await context.OilRigs.FindAsync(1);
                    var rig2 = await context.OilRigs.FindAsync(1);
                    
                    rig1.Depth = 1600;
                    await context.SaveChangesAsync();
                    
                    rig2.Depth = 1700;
                    await context.SaveChangesAsync(); // This will throw if concurrency token configured
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    Console.WriteLine($"   Concurrency conflict detected: {ex.Message}");
                    foreach (var entry in ex.Entries)
                    {
                        var databaseValues = await entry.GetDatabaseValuesAsync();
                        Console.WriteLine($"   Database has different values");
                    }
                }
                
                // 4. Raw SQL with parameters
                Console.WriteLine("\n4. RAW SQL WITH PARAMETERS:");
                var rigId = 1;
                var recentProduction = await context.ProductionRecords
                    .FromSqlRaw("SELECT * FROM ProductionRecords WHERE OilRigId = {0} AND Date >= DATEADD(day, -7, GETDATE())", rigId)
                    .ToListAsync();
                Console.WriteLine($"   Recent production records: {recentProduction.Count}");
                
                // 5. Explicit Loading
                Console.WriteLine("\n5. EXPLICIT LOADING:");
                var rig = await context.OilRigs.FindAsync(1);
                if (rig != null)
                {
                    await context.Entry(rig)
                        .Collection(r => r.Wells)
                        .LoadAsync();
                    Console.WriteLine($"   Loaded {rig.Wells.Count} wells for rig {rig.Name}");
                }
                
                // 6. Specification Pattern
                Console.WriteLine("\n6. SPECIFICATION PATTERN:");
                var spec = OilRigSpecifications.GetRigsWithWells();
                // In a real implementation, you'd apply this spec to a repository
                Console.WriteLine("   Specification pattern separates query logic");
                
                // 7. Query Tags
                Console.WriteLine("\n7. QUERY TAGS:");
                var taggedQuery = context.OilRigs
                    .TagWith("Get active rigs with wells")
                    .Include(r => r.Wells)
                    .Where(r => r.IsActive)
                    .ToList();
                Console.WriteLine($"   Query with tag returned {taggedQuery.Count} rigs");
                
                // 8. Split Queries (avoid Cartesian explosion)
                Console.WriteLine("\n8. SPLIT QUERIES:");
                var rigsWithDetails = await context.OilRigs
                    .Include(r => r.Wells)
                    .Include(r => r.MaintenanceLogs)
                    .AsSplitQuery()
                    .Take(5)
                    .ToListAsync();
                Console.WriteLine($"   Split query loaded {rigsWithDetails.Count} rigs");
                
                // 9. Compiled Queries
                Console.WriteLine("\n9. COMPILED QUERIES:");
                var compiledQuery = EF.CompileAsyncQuery((AppDbContext ctx, int id) =>
                    ctx.OilRigs.FirstOrDefault(r => r.Id == id));
                
                var rigResult = await compiledQuery(context, 1);
                Console.WriteLine($"   Compiled query result: {rigResult?.Name}");
                
                // 10. Views and Stored Procedures
                Console.WriteLine("\n10. STORED PROCEDURES:");
                try
                {
                    // This would call a stored procedure if mapped
                    Console.WriteLine("   Stored procedures can be mapped to DbSet");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"   Error: {ex.Message}");
                }
            }
            
            Console.WriteLine("\n? Week 7 Demo Complete!");
        }
    }
}



