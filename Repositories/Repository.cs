using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OilRigManagementV8.Interfaces;

namespace OilRigManagementV8.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly DbContext _context;
        protected readonly DbSet<T> _dbSet;
        
        public Repository(DbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        
        public virtual IEnumerable<T> GetAll() => _dbSet.ToList();
        public virtual async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();
        public virtual T GetById(int id) => _dbSet.Find(id);
        public virtual async Task<T> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
        public virtual IEnumerable<T> Find(Expression<Func<T, bool>> predicate) => _dbSet.Where(predicate).ToList();
        public virtual void Add(T entity) => _dbSet.Add(entity);
        public virtual async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
        public virtual void AddRange(IEnumerable<T> entities) => _dbSet.AddRange(entities);
        public virtual async Task AddRangeAsync(IEnumerable<T> entities) => await _dbSet.AddRangeAsync(entities);
        public virtual void Update(T entity) => _dbSet.Update(entity);
        public virtual void Remove(T entity) => _dbSet.Remove(entity);
        public virtual void RemoveRange(IEnumerable<T> entities) => _dbSet.RemoveRange(entities);
        public virtual int Count() => _dbSet.Count();
        public virtual bool Exists(int id) => _dbSet.Find(id) != null;
    }
}
