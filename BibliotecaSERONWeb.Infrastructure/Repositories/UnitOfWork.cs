using BibliotecaSERONWeb.Domain.Interfaces;
using BibliotecaSERONWeb.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Storage;

namespace BibliotecaSERONWeb.Infrastructure.Repositories
{
 public class UnitOfWork : IUnitOfWork, IDisposable
 {
 private readonly BibliotecaDbContext _context;
 private readonly Dictionary<Type, object> _repositories = new();
 private IDbContextTransaction? _transaction;

 public UnitOfWork(BibliotecaDbContext context)
 {
 _context = context;
 }

 public IGenericRepository<T> Repository<T>() where T : class
 {
 var type = typeof(T);
 if (_repositories.ContainsKey(type))
 return (IGenericRepository<T>)_repositories[type]!;
 var repository = new GenericRepository<T>(_context);
 _repositories[type] = repository;
 return repository;
 }

 public async Task<int> CommitAsync()
 {
 try
 {
 // Si hay transacción activa, solo savechanges, si no, crear transacción simple
 if (_transaction is null)
 {
 _transaction = await _context.Database.BeginTransactionAsync();
 var result = await _context.SaveChangesAsync();
 await _transaction.CommitAsync();
 await _transaction.DisposeAsync();
 _transaction = null;
 return result;
 }
 else
 {
 var result = await _context.SaveChangesAsync();
 return result;
 }
 }
 catch
 {
 if (_transaction is not null)
 {
 await _transaction.RollbackAsync();
 await _transaction.DisposeAsync();
 _transaction = null;
 }
 throw;
 }
 }

 public void Dispose()
 {
 _transaction?.Dispose();
 _context.Dispose();
 }
 }
}