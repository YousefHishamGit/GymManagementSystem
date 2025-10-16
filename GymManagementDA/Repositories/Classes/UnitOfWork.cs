using GymManagementDA.Data.Context;
using GymManagementDA.Entities;
using GymManagementDA.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Dictionary<Type, object> _repositories = new Dictionary<Type, object>();
        private readonly GymMagementDbContext _dbContext;
        public UnitOfWork(GymMagementDbContext dbContext,ISessionRepository sessionRepo  )
        {
            _dbContext = dbContext;
            SessionReository = sessionRepo;
        }

        public ISessionRepository SessionReository { get; }

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {

            var type = typeof(TEntity);
            if (_repositories.TryGetValue(type,out var repo))
            { 
               return (IGenericRepository<TEntity>)repo;
            }
            var repositoryInstance = new GenericRepository<TEntity>(_dbContext);
            _repositories[type] = repositoryInstance;
            return repositoryInstance;



        }

        public int saveChanges()
        {
            return _dbContext.SaveChanges();

        }
    }
}
