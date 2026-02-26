using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Week2_ADO_Basics
{
    class Week2AdoBasics
    {
        static string connectionString = @"Server=(localdb)\mssqllocaldb;Database=OilRigV8;Trusted_Connection=True;TrustServerCertificate=True;";
        
        public static void Run()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("WEEK 2: ADO.NET BASICS (CONNECTED LAYER)");
            Console.WriteLine("==========================================");
            
            // 1. Basic SELECT with SqlDataReader
            Console.WriteLine("\n1. Reading data with SqlDataReader:");
            GetAllOilRigs();
            
            // 2. SELECT with parameters
            Console.WriteLine("\n2. Get by ID with parameters:");
            GetOilRigById(1);
            
            // 3. INSERT operation
            Console.WriteLine("\n3. Insert new oil rig:");
            InsertOilRig("Test Rig", "North Sea", 1800, DateTime.Now, true, 20000, "Operational");
            
            // 4. UPDATE operation
            Console.WriteLine("\n4. Update oil rig:");
            UpdateOilRig(1, "Updated Name", "Updated Location");
            
            // 5. DELETE operation
            Console.WriteLine("\n5. Delete oil rig:");
            DeleteOilRig(3);
            
            // 6. ExecuteScalar (get single value)
            Console.WriteLine("\n6. Get count with ExecuteScalar:");
            GetRigCount();
            
            // 7. Transaction example
            Console.WriteLine("\n7. Transaction example:");
            TransactionDemo();
            
            Console.WriteLine("\n? Week 2 Demo Complete!");
        }
        
        static void GetAllOilRigs()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM OilRigs", conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"  ID: {reader["Id"]}, Name: {reader["Name"]}, Location: {reader["Location"]}");
                        }
                    }
                }
            }
        }
        
        static void GetOilRigById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM OilRigs WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Console.WriteLine($"  Found: {reader["Name"]} at {reader["Location"]}");
                        }
                    }
                }
            }
        }
        
        static void InsertOilRig(string name, string location, double depth, DateTime installedDate, bool isActive, decimal cost, string status)
        {
            string sql = @"
                INSERT INTO OilRigs (Name, Location, Depth, InstalledDate, IsActive, DailyOperatingCost, Status)
                VALUES (@Name, @Location, @Depth, @InstalledDate, @IsActive, @DailyOperatingCost, @Status)";
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Location", location);
                    cmd.Parameters.AddWithValue("@Depth", depth);
                    cmd.Parameters.AddWithValue("@InstalledDate", installedDate);
                    cmd.Parameters.AddWithValue("@IsActive", isActive);
                    cmd.Parameters.AddWithValue("@DailyOperatingCost", cost);
                    cmd.Parameters.AddWithValue("@Status", status);
                    
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    Console.WriteLine($"  {rows} row(s) inserted");
                }
            }
        }
        
        static void UpdateOilRig(int id, string name, string location)
        {
            string sql = "UPDATE OilRigs SET Name = @Name, Location = @Location WHERE Id = @Id";
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Location", location);
                    
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    Console.WriteLine($"  {rows} row(s) updated");
                }
            }
        }
        
        static void DeleteOilRig(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("DELETE FROM OilRigs WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    Console.WriteLine($"  {rows} row(s) deleted");
                }
            }
        }
        
        static void GetRigCount()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM OilRigs", conn))
                {
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    Console.WriteLine($"  Total rigs: {count}");
                }
            }
        }
        
        static void TransactionDemo()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                
                try
                {
                    // Insert rig
                    using (SqlCommand cmd1 = new SqlCommand(
                        "INSERT INTO OilRigs (Name, Location, Depth, InstalledDate, IsActive, DailyOperatingCost, Status) " +
                        "VALUES ('Transaction Rig', 'Test Location', 1000, GETDATE(), 1, 15000, 'Operational')", 
                        conn, transaction))
                    {
                        cmd1.ExecuteNonQuery();
                    }
                    
                    // Insert well
                    using (SqlCommand cmd2 = new SqlCommand(
                        "INSERT INTO Wells (WellNumber, Depth, Type, DailyProduction, DrillingStarted, IsProducing, OilRigId) " +
                        "VALUES ('W100', 1200, 'Oil', 500, GETDATE(), 1, SCOPE_IDENTITY())", 
                        conn, transaction))
                    {
                        cmd2.ExecuteNonQuery();
                    }
                    
                    transaction.Commit();
                    Console.WriteLine("  Transaction committed successfully");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    Console.WriteLine($"  Transaction rolled back: {ex.Message}");
                }
            }
        }
    }
}


