using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OilRigManagementV8.Data;
using OilRigManagementV8.Interfaces;
using OilRigManagementV8.Models;

namespace OilRigManagementV8.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction _transaction;
        
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            OilRigs = new Repository<OilRig>(_context);
            Wells = new Repository<Well>(_context);
            MaintenanceLogs = new Repository<MaintenanceLog>(_context);
            ProductionRecords = new Repository<ProductionRecord>(_context);
        }
        
        public IRepository<OilRig> OilRigs { get; private set; }
        public IRepository<Well> Wells { get; private set; }
        public IRepository<MaintenanceLog> MaintenanceLogs { get; private set; }
        public IRepository<ProductionRecord> ProductionRecords { get; private set; }
        
        public int Complete() => _context.SaveChanges();
        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();
        
        public void BeginTransaction() => _transaction = _context.Database.BeginTransaction();
        public void CommitTransaction() { _transaction?.Commit(); _transaction?.Dispose(); }
        public void RollbackTransaction() { _transaction?.Rollback(); _transaction?.Dispose(); }
        
        public void Dispose() => _context.Dispose();
    }
}
