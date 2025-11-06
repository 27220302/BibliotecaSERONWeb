using BibliotecaSERONWeb.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using BibliotecaSERONWeb.Infrastructure.Persistence;

namespace BibliotecaSERONWeb.Infrastructure.Repositories
{
 public class GenericRepository<T> : IGenericRepository<T> where T : class
 {
 protected readonly BibliotecaDbContext _context;
 protected readonly DbSet<T> _dbSet;

 public GenericRepository(BibliotecaDbContext context)
 {
 _context = context;
 _dbSet = context.Set<T>();
 }

 public virtual async Task<T?> GetByIdAsync(int id)
 {
 return await _dbSet.FindAsync(id);
 }

 public virtual async Task<IEnumerable<T>> GetAllAsync()
 {
 return await _dbSet.AsNoTracking().ToListAsync();
 }

 public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
 {
 return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
 }

 public virtual async Task AddAsync(T entity)
 {
 await _dbSet.AddAsync(entity);
 }

 public virtual async Task AddRangeAsync(IEnumerable<T> entities)
 {
 await _dbSet.AddRangeAsync(entities);
 }

 public virtual void Update(T entity)
 {
 _dbSet.Update(entity);
 }

 public virtual void Remove(T entity)
 {
 _dbSet.Remove(entity);
 }

 public virtual async Task RemoveByIdAsync(int id)
 {
 var entity = await GetByIdAsync(id);
 if (entity is not null)
 {
 Remove(entity);
 }
 }

 public virtual async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
 {
 if (predicate is null)
 return await _dbSet.CountAsync();
 return await _dbSet.CountAsync(predicate);
 }
 }
}