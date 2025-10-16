using GymManagementDA.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDA.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        public ISessionRepository SessionReository { get; }
        IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity,new();
        int saveChanges();
            
    }
}
