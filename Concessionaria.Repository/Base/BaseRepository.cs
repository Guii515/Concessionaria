using Concessionaria.Domain.Base;
using Concessionaria.Repository.Context;
using Microsoft.EntityFrameworkCore;

namespace Concessionaria.Repository.Base
{
    public class BaseRepository<TypeEntity> : IBaseRepository<TypeEntity> where TypeEntity : BaseEntity
    {
        protected readonly ConcessionariaContext _context;

        public BaseRepository(ConcessionariaContext context)
        {
            _context = context;
            _context.Set<TypeEntity>();
        }

        public void Create(TypeEntity entity)
        {
            _context.Add(entity);
            _context.SaveChanges();
        }

        public TypeEntity ReadById(int id)
        {
            var dbSet = _context.Set<TypeEntity>().AsQueryable();
            return dbSet.ToList().Find(x => x.Id == id)!;
        }

        public IList<TypeEntity> ReadAll()
        {
            var dbSet = _context.Set<TypeEntity>().AsQueryable();
            return dbSet.ToList();
        }

        public void Update(TypeEntity entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            _context.Remove(ReadById(id));
            _context.SaveChanges();
        }
    }
}
