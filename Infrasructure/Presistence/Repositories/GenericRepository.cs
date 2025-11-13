using Presistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Presistence.Repositories
{
    public class GenericRepository<TEntity, TKey>(StoreDbContext _context) : IGenericRepositorycs<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task AddAsync(TEntity entity)
        => await _context.Set<TEntity>().AddAsync(entity);

        public void Delete(TEntity entity)
        => _context.Set<TEntity>().Remove(entity);
        public async Task<IEnumerable<TEntity>> GetAllAsync(bool asNoTracking = false)
        => asNoTracking
            ? await _context.Set<TEntity>().AsNoTracking().ToListAsync()
            : await _context.Set<TEntity>().ToListAsync();

        #region Specifications
        public async Task<int> CountAsync(ISpecifications<TEntity, TKey> specifications)
        => await SpecificationEvalutor.CreateQuery(_context.Set<TEntity>(),specifications).CountAsync();

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specifications)
        => await SpecificationEvalutor.CreateQuery(_context.Set<TEntity>(), specifications).ToListAsync();


        public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specifications)
       =>await  SpecificationEvalutor.CreateQuery(_context.Set<TEntity>(), specifications).FirstOrDefaultAsync();
        #endregion
        public async Task<TEntity?> GetByIdAsync(TKey id)
        => await _context.Set<TEntity>().FindAsync(id);

        public void Update(TEntity entity)
        => _context.Set<TEntity>().Update(entity);
    }
}
