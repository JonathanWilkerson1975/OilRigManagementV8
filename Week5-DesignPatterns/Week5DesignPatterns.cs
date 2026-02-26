using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OilRigManagementV8.Data;
using OilRigManagementV8.Models;
using OilRigManagementV8.Interfaces;
using OilRigManagementV8.Repositories;

namespace Week5_DesignPatterns
{
    class Week5DesignPatterns
    {
        public static void Run()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("WEEK 5: DESIGN PATTERNS");
            Console.WriteLine("==========================================");
            
            string connectionString = @"Server=(localdb)\mssqllocaldb;Database=OilRigV8;Trusted_Connection=True;TrustServerCertificate=True;";
            
            // Setup DI container
            var services = new ServiceCollection();
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IRepository<OilRig>, Repository<OilRig>>();
            
            var serviceProvider = services.BuildServiceProvider();
            
            // 1. Repository Pattern
            Console.WriteLine("\n1. REPOSITORY PATTERN:");
            Console.WriteLine("   • Separates data access logic from business logic");
            Console.WriteLine("   • Provides a collection-like interface for domain objects");
            
            using (var uow = serviceProvider.GetService<IUnitOfWork>())
            {
                var rigs = uow.OilRigs.GetAll();
                Console.WriteLine($"   • OilRigs in database: {rigs.Count()}");
            }
            
            // 2. Unit of Work Pattern
            Console.WriteLine("\n2. UNIT OF WORK PATTERN:");
            Console.WriteLine("   • Maintains a list of objects affected by a business transaction");
            Console.WriteLine("   • Coordinates the writing out of changes");
            
            using (var uow = serviceProvider.GetService<IUnitOfWork>())
            {
                uow.BeginTransaction();
                try
                {
                    // Multiple operations in one transaction
                    var newRig = new OilRig 
                    { 
                        Name = "Transaction Test Rig", 
                        Location = "Test Location",
                        Depth = 1500,
                        InstalledDate = DateTime.Now,
                        IsActive = true,
                        DailyOperatingCost = 20000,
                        Status = "Operational"
                    };
                    
                    uow.OilRigs.Add(newRig);
                    uow.Complete();
                    
                    uow.CommitTransaction();
                    Console.WriteLine("   • Transaction committed successfully");
                }
                catch
                {
                    uow.RollbackTransaction();
                    Console.WriteLine("   • Transaction rolled back");
                }
            }
            
            // 3. Dependency Injection
            Console.WriteLine("\n3. DEPENDENCY INJECTION:");
            Console.WriteLine("   • Inversion of control - dependencies are injected from outside");
            Console.WriteLine("   • Promotes loose coupling and testability");
            Console.WriteLine("   • Used above with IUnitOfWork and IRepository");
            
            // 4. Factory Pattern
            Console.WriteLine("\n4. FACTORY PATTERN:");
            Console.WriteLine("   • Creates objects without specifying exact class");
            
            var rigFactory = new OilRigFactory();
            var offshoreRig = rigFactory.CreateRig("offshore", "Deepwater Horizon", 2500);
            var onshoreRig = rigFactory.CreateRig("onshore", "Land Rig 1", 800);
            
            Console.WriteLine($"   • Created: {offshoreRig.GetType().Name} - {offshoreRig.Name}");
            Console.WriteLine($"   • Created: {onshoreRig.GetType().Name} - {onshoreRig.Name}");
            
            // 5. Singleton Pattern
            Console.WriteLine("\n5. SINGLETON PATTERN:");
            Console.WriteLine("   • Ensures a class has only one instance");
            
            var logger1 = Logger.Instance;
            var logger2 = Logger.Instance;
            Console.WriteLine($"   • Same instance? {ReferenceEquals(logger1, logger2)}");
            logger1.Log("Singleton pattern demo");
            
            // 6. Strategy Pattern
            Console.WriteLine("\n6. STRATEGY PATTERN:");
            Console.WriteLine("   • Enables selecting an algorithm at runtime");
            
            var calculator = new ProductionCalculator();
            calculator.SetStrategy(new OilProductionStrategy());
            Console.WriteLine($"   • Oil production: {calculator.Calculate(new List<double> { 500, 600, 550 })}");
            
            calculator.SetStrategy(new GasProductionStrategy());
            Console.WriteLine($"   • Gas production: {calculator.Calculate(new List<double> { 400, 450, 425 })}");
            
            // 7. Observer Pattern (events)
            Console.WriteLine("\n7. OBSERVER PATTERN:");
            var rigMonitor = new RigMonitor();
            rigMonitor.StatusChanged += (s, e) => Console.WriteLine($"   • Observer 1: Status changed to {e}");
            rigMonitor.StatusChanged += (s, e) => Console.WriteLine($"   • Observer 2: Also notified of {e}");
            
            rigMonitor.ChangeStatus("Maintenance");
            
            Console.WriteLine("\n? Week 5 Demo Complete!");
        }
    }
    
    // Factory Pattern
    public abstract class Rig
    {
        public string Name { get; set; }
        public double Depth { get; set; }
    }
    
    public class OffshoreRig : Rig { }
    public class OnshoreRig : Rig { }
    
    public class OilRigFactory
    {
        public Rig CreateRig(string type, string name, double depth)
        {
            switch (type.ToLower())
            {
                case "offshore":
                    return new OffshoreRig { Name = name, Depth = depth };
                case "onshore":
                    return new OnshoreRig { Name = name, Depth = depth };
                default:
                    throw new ArgumentException($"Unknown rig type: {type}");
            }
        }
    }
    
    // Singleton Pattern
    public sealed class Logger
    {
        private static readonly Logger _instance = new Logger();
        private Logger() { }
        
        public static Logger Instance => _instance;
        
        public void Log(string message)
        {
            Console.WriteLine($"   • [LOG] {DateTime.Now}: {message}");
        }
    }
    
    // Strategy Pattern
    public interface IProductionStrategy
    {
        double Calculate(IEnumerable<double> values);
    }
    
    public class OilProductionStrategy : IProductionStrategy
    {
        public double Calculate(IEnumerable<double> values) => values.Sum();
    }
    
    public class GasProductionStrategy : IProductionStrategy
    {
        public double Calculate(IEnumerable<double> values) => values.Average() * values.Count();
    }
    
    public class ProductionCalculator
    {
        private IProductionStrategy _strategy;
        
        public void SetStrategy(IProductionStrategy strategy) => _strategy = strategy;
        
        public double Calculate(IEnumerable<double> values) => _strategy.Calculate(values);
    }
    
    // Observer Pattern
    public class RigMonitor
    {
        public event EventHandler<string> StatusChanged;
        
        public void ChangeStatus(string newStatus)
        {
            Console.WriteLine($"   • Rig status changing to: {newStatus}");
            StatusChanged?.Invoke(this, newStatus);
        }
    }
}


