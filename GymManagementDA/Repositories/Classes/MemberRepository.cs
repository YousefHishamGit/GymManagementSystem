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
    internal class MemberRepository : IMemberRepository
    {
        private readonly GymMagementDbContext _DbContext;
        public MemberRepository(GymMagementDbContext dbContext)
        {
            _DbContext = dbContext;
        }

        public int Add(Member member)
        {
            _DbContext.Add(member);
            return _DbContext.SaveChanges();

        }

        public int Delete(Member member)
        {
            _DbContext.Remove(member);
            return _DbContext.SaveChanges();
        }

        public IEnumerable<Member> GetAll()
        {
            return _DbContext.Members.ToList();
        }

        public Member? GetById(int id)
        {
            return _DbContext.Members.Find(id);

        }

        public int Update(Member member)
        {
            _DbContext.Members.Update(member);
            return _DbContext.SaveChanges();
        }
    }
}
