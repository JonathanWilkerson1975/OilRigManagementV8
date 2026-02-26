using System;
using System.Threading.Tasks;
using OilRigManagementV8.Models;

namespace OilRigManagementV8.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<OilRig> OilRigs { get; }
        IRepository<Well> Wells { get; }
        IRepository<MaintenanceLog> MaintenanceLogs { get; }
        IRepository<ProductionRecord> ProductionRecords { get; }
        
        int Complete();
        Task<int> CompleteAsync();
        void BeginTransaction();
        void CommitTransaction();
        void RollbackTransaction();
    }
}
