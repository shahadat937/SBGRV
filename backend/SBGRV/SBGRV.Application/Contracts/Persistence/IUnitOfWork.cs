using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Contracts.Persistence
{
    public interface IUnitOfWork : IDisposable
    {
        ISBGRVRepository<TEntity> Repository<TEntity>() where TEntity : class;
        Task Save();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
