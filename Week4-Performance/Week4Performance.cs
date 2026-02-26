using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using OilRigManagementV8.Data;

namespace Week4_Performance
{
    class Week4Performance
    {
        static string connectionString = @"Server=(localdb)\mssqllocaldb;Database=OilRigV8;Trusted_Connection=True;TrustServerCertificate=True;";
        
        public static void Run()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("WEEK 4: PERFORMANCE OPTIMIZATION");
            Console.WriteLine("==========================================");
            
            // 1. Compare DataReader vs DataSet
            Console.WriteLine("\n1. DataReader vs DataSet Performance:");
            CompareReaderVsDataSet();
            
            // 2. Compare ADO.NET vs EF Core
            Console.WriteLine("\n2. ADO.NET vs EF Core Performance:");
            CompareAdoNetVsEFCore();
            
            // 3. Index impact demonstration
            Console.WriteLine("\n3. Index Impact:");
            DemonstrateIndexImpact();
            
            // 4. Query optimization
            Console.WriteLine("\n4. Query Optimization:");
            CompareQueryOptimization();
            
            // 5. Caching demonstration
            Console.WriteLine("\n5. Caching:");
            DemonstrateCaching();
            
            // 6. Bulk insert performance
            Console.WriteLine("\n6. Bulk Insert Performance:");
            BulkInsertPerformance();
            
            // 7. Compiled queries (EF Core)
            Console.WriteLine("\n7. Compiled Queries (EF Core):");
            CompiledQueryExample();
            
            // 8. AsNoTracking for read-only queries
            Console.WriteLine("\n8. AsNoTracking for read-only queries:");
            AsNoTrackingExample();
            
            Console.WriteLine("\n? Week 4 Demo Complete!");
        }
        
        static void CompareReaderVsDataSet()
        {
            var sw = new Stopwatch();
            
            // DataReader (connected)
            sw.Start();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM OilRigs", conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    int count = 0;
                    while (reader.Read()) count++;
                }
            }
            sw.Stop();
            Console.WriteLine($"  DataReader: {sw.ElapsedMilliseconds}ms");
            
            // DataSet (disconnected)
            sw.Restart();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM OilRigs", conn);
                DataSet ds = new DataSet();
                adapter.Fill(ds);
                Console.WriteLine($"  DataSet rows: {ds.Tables[0].Rows.Count}");
            }
            sw.Stop();
            Console.WriteLine($"  DataSet: {sw.ElapsedMilliseconds}ms");
        }
        
        static void CompareAdoNetVsEFCore()
        {
            var sw = new Stopwatch();
            
            // ADO.NET
            sw.Start();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM OilRigs", conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) { }
                }
            }
            sw.Stop();
            Console.WriteLine($"  ADO.NET: {sw.ElapsedMilliseconds}ms");
            
            // EF Core
            sw.Restart();
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(connectionString)
                .Options;
                
            using (var context = new AppDbContext(options))
            {
                var rigs = context.OilRigs.ToList();
            }
            sw.Stop();
            Console.WriteLine($"  EF Core: {sw.ElapsedMilliseconds}ms");
        }
        
        static void DemonstrateIndexImpact()
        {
            var sw = new Stopwatch();
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                
                // Create index
                try
                {
                    SqlCommand createIndex = new SqlCommand(
                        "IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_OilRigs_Location') " +
                        "CREATE INDEX IX_OilRigs_Location ON OilRigs(Location)", conn);
                    createIndex.ExecuteNonQuery();
                    Console.WriteLine("  Index created on Location column");
                }
                catch { }
                
                // Query without index hint (may use scan)
                sw.Start();
                SqlCommand cmd1 = new SqlCommand("SELECT * FROM OilRigs WHERE Location = 'North Sea'", conn);
                using (SqlDataReader reader = cmd1.ExecuteReader())
                {
                    while (reader.Read()) { }
                }
                sw.Stop();
                Console.WriteLine($"  Query time (with index): {sw.ElapsedMilliseconds}ms");
            }
        }
        
        static void CompareQueryOptimization()
        {
            var sw = new Stopwatch();
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                
                // Bad query (SELECT *)
                sw.Start();
                SqlCommand badCmd = new SqlCommand("SELECT * FROM OilRigs o LEFT JOIN Wells w ON o.Id = w.OilRigId", conn);
                using (SqlDataReader reader = badCmd.ExecuteReader())
                {
                    int rows = 0;
                    while (reader.Read()) rows++;
                }
                sw.Stop();
                Console.WriteLine($"  SELECT * (all columns): {sw.ElapsedMilliseconds}ms");
                
                // Good query (specific columns)
                sw.Restart();
                SqlCommand goodCmd = new SqlCommand(
                    "SELECT o.Id, o.Name, o.Location, COUNT(w.Id) as WellCount " +
                    "FROM OilRigs o LEFT JOIN Wells w ON o.Id = w.OilRigId " +
                    "GROUP BY o.Id, o.Name, o.Location", conn);
                using (SqlDataReader reader = goodCmd.ExecuteReader())
                {
                    int rows = 0;
                    while (reader.Read()) rows++;
                }
                sw.Stop();
                Console.WriteLine($"  Optimized (only needed columns): {sw.ElapsedMilliseconds}ms");
            }
        }
        
        static void DemonstrateCaching()
        {
            var cache = new System.Collections.Concurrent.ConcurrentDictionary<string, object>();
            var sw = new Stopwatch();
            
            // First access - from database
            sw.Start();
            if (!cache.TryGetValue("AllRigs", out object rigs))
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM OilRigs", conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cache.TryAdd("AllRigs", dt);
                    rigs = dt;
                }
                sw.Stop();
                Console.WriteLine($"  First access (from DB): {sw.ElapsedMilliseconds}ms");
            }
            
            // Second access - from cache
            sw.Restart();
            if (cache.TryGetValue("AllRigs", out object cachedRigs))
            {
                sw.Stop();
                Console.WriteLine($"  Second access (from cache): {sw.ElapsedMilliseconds}ms");
            }
        }
        
        static void BulkInsertPerformance()
        {
            var sw = new Stopwatch();
            
            // Generate test data
            var rigs = Enumerable.Range(1, 100).Select(i => new
            {
                Name = $"Test Rig {i}",
                Location = "Test Location",
                Depth = 1000 + i,
                InstalledDate = DateTime.Now,
                IsActive = true,
                Cost = 15000m,
                Status = "Operational"
            }).ToList();
            
            // Individual inserts
            sw.Start();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                foreach (var rig in rigs)
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO OilRigs (Name, Location, Depth, InstalledDate, IsActive, DailyOperatingCost, Status) " +
                        "VALUES (@Name, @Location, @Depth, @InstalledDate, @IsActive, @DailyOperatingCost, @Status)", conn);
                        
                    cmd.Parameters.AddWithValue("@Name", rig.Name);
                    cmd.Parameters.AddWithValue("@Location", rig.Location);
                    cmd.Parameters.AddWithValue("@Depth", rig.Depth);
                    cmd.Parameters.AddWithValue("@InstalledDate", rig.InstalledDate);
                    cmd.Parameters.AddWithValue("@IsActive", rig.IsActive);
                    cmd.Parameters.AddWithValue("@DailyOperatingCost", rig.Cost);
                    cmd.Parameters.AddWithValue("@Status", rig.Status);
                    
                    cmd.ExecuteNonQuery();
                }
            }
            sw.Stop();
            Console.WriteLine($"  Individual inserts (100): {sw.ElapsedMilliseconds}ms");
            
            // Bulk insert (would use SqlBulkCopy - commented out to avoid duplicate data)
            Console.WriteLine("  Bulk insert would be much faster with SqlBulkCopy");
        }
        
        static void CompiledQueryExample()
        {
            Console.WriteLine("  Compiled queries in EF Core can cache query plans:");
            Console.WriteLine("  var query = EF.CompileQuery((AppDbContext ctx) => ctx.OilRigs.Include(r => r.Wells));");
        }
        
        static void AsNoTrackingExample()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(connectionString)
                .Options;
                
            var sw = new Stopwatch();
            
            using (var context = new AppDbContext(options))
            {
                // With tracking (default)
                sw.Start();
                var rigsWithTracking = context.OilRigs.ToList();
                sw.Stop();
                Console.WriteLine($"  With tracking: {sw.ElapsedMilliseconds}ms");
                
                // Without tracking (faster for read-only)
                sw.Restart();
                var rigsWithoutTracking = context.OilRigs.AsNoTracking().ToList();
                sw.Stop();
                Console.WriteLine($"  Without tracking: {sw.ElapsedMilliseconds}ms");
            }
        }
    }
}


