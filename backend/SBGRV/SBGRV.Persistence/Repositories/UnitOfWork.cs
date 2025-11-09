
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Storage;
using SBGRV.Application.Contracts.Persistence;
using System;
using System.Collections;
using System.Threading.Tasks;

namespace SBGRV.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly SBGRVDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Hashtable _repositories;
        private IDbContextTransaction _transaction;

        public UnitOfWork(SBGRVDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _httpContextAccessor = httpContextAccessor;
            _repositories = new Hashtable();
        }

        // Generic repository
        public ISBGRVRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            var typeName = typeof(TEntity).Name;

            if (!_repositories.ContainsKey(typeName))
            {
                var repositoryType = typeof(SBGRVRepository<>);
                var repositoryInstance = Activator.CreateInstance(
                    repositoryType.MakeGenericType(typeof(TEntity)),
                    _context
                );
                _repositories.Add(typeName, repositoryInstance);
            }

            return (ISBGRVRepository<TEntity>)_repositories[typeName];
        }

        // Save changes
        //public Task Save() => _context.SaveChangesAsync();
        public async Task Save()
        {
            //var username = _httpContextAccessor.HttpContext.User.FindFirst(CustomClaimTypes.Uid)?.Value;

            //await _context.SaveChangesAsync(username);

            var cancellationToken = new CancellationToken();  // You can also pass a cancellation token if needed
            await _context.SaveChangesAsync(cancellationToken);
        }

        // Begin transaction
        public async Task BeginTransactionAsync()
        {
            if (_transaction == null)
                _transaction = await _context.Database.BeginTransactionAsync();
        }

        // Commit transaction
        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        // Rollback transaction
        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        // Dispose
        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}


//using Microsoft.AspNetCore.Http;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Storage;
//using SBGRV.Application.Contracts.Persistence;
//using System;
//using System.Collections;
//using System.Threading;
//using System.Threading.Tasks;

//namespace SBGRV.Persistence.Repositories
//{
//    public class UnitOfWork : IUnitOfWork
//    {
//        private readonly SBGRVDbContext _context;
//        private readonly IHttpContextAccessor _httpContextAccessor;
//        private Hashtable _repositories;
//        private IDbContextTransaction _transaction;

//        public UnitOfWork(SBGRVDbContext context, IHttpContextAccessor httpContextAccessor)
//        {
//            _context = context;
//            _httpContextAccessor = httpContextAccessor;
//        }

//        public ISBGRVRepository<TEntity> Repository<TEntity>() where TEntity : class
//        {
//            if (_repositories == null) _repositories = new Hashtable();

//            var type = typeof(TEntity).Name;

//            if (!_repositories.ContainsKey(type))
//            {
//                var repositoryType = typeof(SBGRVRepository<>);
//                var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(TEntity)), _context);
//                _repositories.Add(type, repositoryInstance);
//            }

//            return (ISBGRVRepository<TEntity>)_repositories[type];
//        }

//        public void Dispose()
//        {
//            _transaction?.Dispose();
//            _context.Dispose();
//            GC.SuppressFinalize(this);
//        }

//        public async Task Save()
//        {
//            //var username = _httpContextAccessor.HttpContext.User.FindFirst(CustomClaimTypes.Uid)?.Value;

//            //await _context.SaveChangesAsync(username);

//            var cancellationToken = new CancellationToken();  // You can also pass a cancellation token if needed
//            await _context.SaveChangesAsync(cancellationToken);
//        }

//        // ================== Transaction Methods ==================

//        public async Task BeginTransactionAsync()
//        {
//            if (_context.Database.CurrentTransaction == null)
//                await _context.Database.BeginTransactionAsync();
//        }

//        public async Task CommitTransactionAsync()
//        {
//            if (_context.Database.CurrentTransaction != null)
//                await _context.Database.CommitTransactionAsync();
//        }

//        public async Task RollbackTransactionAsync()
//        {
//            if (_context.Database.CurrentTransaction != null)
//                await _context.Database.RollbackTransactionAsync();
//        }
//    }
//}
