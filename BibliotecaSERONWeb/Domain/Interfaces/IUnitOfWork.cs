using System.Threading.Tasks;

namespace BibliotecaSERONWeb.Domain.Interfaces
{
 public interface IUnitOfWork
 {
 IGenericRepository<T> Repository<T>() where T : class;
 Task<int> CommitAsync();
 }
}