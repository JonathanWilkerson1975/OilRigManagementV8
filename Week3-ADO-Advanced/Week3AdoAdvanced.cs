using System;
using System.Data;
using System.Data.SqlClient;

namespace Week3_ADO_Advanced
{
    class Week3AdoAdvanced
    {
        static string connectionString = @"Server=(localdb)\mssqllocaldb;Database=OilRigV8;Trusted_Connection=True;TrustServerCertificate=True;";
        
        public static void Run()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("WEEK 3: ADO.NET ADVANCED (DISCONNECTED LAYER)");
            Console.WriteLine("==========================================");
            
            // 1. DataSet and DataAdapter
            Console.WriteLine("\n1. Using DataSet (Disconnected Architecture):");
            DataSetExample();
            
            // 2. DataTable operations
            Console.WriteLine("\n2. DataTable operations:");
            DataTableExample();
            
            // 3. Multiple result sets
            Console.WriteLine("\n3. Multiple result sets:");
            MultipleResultSets();
            
            // 4. Batch updates with DataAdapter
            Console.WriteLine("\n4. Batch updates:");
            BatchUpdateExample();
            
            // 5. Typed DataSets (conceptual)
            Console.WriteLine("\n5. Typed DataSets provide compile-time safety");
            
            // 6. XML integration
            Console.WriteLine("\n6. Save/Load DataSet to XML:");
            DataSetXmlExample();
            
            // 7. Stored procedures with output parameters
            Console.WriteLine("\n7. Stored procedure with output parameters:");
            StoredProcedureWithOutput();
            
            // 8. Table-Valued Parameters
            Console.WriteLine("\n8. Table-Valued Parameters:");
            TableValuedParameterExample();
            
            Console.WriteLine("\n? Week 3 Demo Complete!");
        }
        
        static void DataSetExample()
        {
            DataSet ds = new DataSet();
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM OilRigs; SELECT * FROM Wells";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                
                adapter.Fill(ds);
                ds.Tables[0].TableName = "OilRigs";
                ds.Tables[1].TableName = "Wells";
                
                Console.WriteLine($"  DataSet has {ds.Tables.Count} tables");
                Console.WriteLine($"  OilRigs table: {ds.Tables["OilRigs"].Rows.Count} rows");
                Console.WriteLine($"  Wells table: {ds.Tables["Wells"].Rows.Count} rows");
                
                // Navigate relationships (if any)
                foreach (DataRow rigRow in ds.Tables["OilRigs"].Rows)
                {
                    Console.WriteLine($"    Rig: {rigRow["Name"]}");
                }
            }
        }
        
        static void DataTableExample()
        {
            DataTable dt = new DataTable("OilRigs");
            
            // Define columns
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Location", typeof(string));
            dt.Columns.Add("Depth", typeof(double));
            
            // Add rows
            dt.Rows.Add(1, "Rig 1", "North Sea", 1500);
            dt.Rows.Add(2, "Rig 2", "Gulf of Mexico", 2000);
            
            Console.WriteLine($"  DataTable created with {dt.Rows.Count} rows");
            
            // Select rows
            DataRow[] foundRows = dt.Select("Depth > 1500");
            Console.WriteLine($"  Deep rigs: {foundRows.Length}");
            
            // Compute aggregates
            object avgDepth = dt.Compute("AVG(Depth)", "");
            Console.WriteLine($"  Average depth: {avgDepth}");
        }
        
        static void MultipleResultSets()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM OilRigs; SELECT * FROM Wells", conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("  First result set (OilRigs):");
                        while (reader.Read())
                        {
                            Console.WriteLine($"    {reader["Name"]}");
                        }
                        
                        if (reader.NextResult())
                        {
                            Console.WriteLine("  Second result set (Wells):");
                            while (reader.Read())
                            {
                                Console.WriteLine($"    Well {reader["WellNumber"]}");
                            }
                        }
                    }
                }
            }
        }
        
        static void BatchUpdateExample()
        {
            DataTable dt = new DataTable();
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT Id, Name, Location FROM OilRigs", conn);
                SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
                
                adapter.Fill(dt);
                
                // Modify data
                dt.Rows[0]["Name"] = "Updated via DataAdapter";
                
                // Add new row
                DataRow newRow = dt.NewRow();
                newRow["Name"] = "New Rig";
                newRow["Location"] = "New Location";
                dt.Rows.Add(newRow);
                
                // Batch update
                int rowsUpdated = adapter.Update(dt);
                Console.WriteLine($"  {rowsUpdated} rows updated in batch");
            }
        }
        
        static void DataSetXmlExample()
        {
            DataSet ds = new DataSet();
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM OilRigs", conn);
                adapter.Fill(ds, "OilRigs");
            }
            
            // Save to XML
            string xmlFile = "OilRigsData.xml";
            ds.WriteXml(xmlFile);
            Console.WriteLine($"  DataSet saved to {xmlFile}");
            
            // Read back from XML
            DataSet newDs = new DataSet();
            newDs.ReadXml(xmlFile);
            Console.WriteLine($"  DataSet loaded from XML with {newDs.Tables["OilRigs"].Rows.Count} rows");
        }
        
        static void StoredProcedureWithOutput()
        {
            // First, create the stored procedure if it doesn't exist
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string createProc = @"
                    IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetRigStatistics')
                    EXEC('
                    CREATE PROCEDURE sp_GetRigStatistics
                        @TotalRigs INT OUTPUT,
                        @ActiveRigs INT OUTPUT,
                        @AvgDepth FLOAT OUTPUT
                    AS
                    BEGIN
                        SELECT @TotalRigs = COUNT(*) FROM OilRigs;
                        SELECT @ActiveRigs = COUNT(*) FROM OilRigs WHERE IsActive = 1;
                        SELECT @AvgDepth = AVG(Depth) FROM OilRigs;
                    END')";
                
                SqlCommand cmd = new SqlCommand(createProc, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            
            // Call the stored procedure
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetRigStatistics", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                
                cmd.Parameters.Add("@TotalRigs", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@ActiveRigs", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@AvgDepth", SqlDbType.Float).Direction = ParameterDirection.Output;
                
                conn.Open();
                cmd.ExecuteNonQuery();
                
                Console.WriteLine($"  Total Rigs: {cmd.Parameters["@TotalRigs"].Value}");
                Console.WriteLine($"  Active Rigs: {cmd.Parameters["@ActiveRigs"].Value}");
                Console.WriteLine($"  Average Depth: {cmd.Parameters["@AvgDepth"].Value:F2}m");
            }
        }
        
        static void TableValuedParameterExample()
        {
            // Create the TVP type if it doesn't exist
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string createType = @"
                    IF NOT EXISTS (SELECT * FROM sys.types WHERE name = 'RigTableType')
                    CREATE TYPE RigTableType AS TABLE (
                        Name NVARCHAR(100),
                        Location NVARCHAR(100),
                        Depth FLOAT
                    )";
                
                SqlCommand cmd = new SqlCommand(createType, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            
            // This is a conceptual example - actual implementation requires a stored procedure
            Console.WriteLine("  Table-Valued Parameters allow passing multiple rows to a stored procedure");
        }
    }
}


