using EF_Core_A02.Data;
using EF_Core_A02.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace EF_Core_A02.Repository;

internal class Repository<T>(ITIContext context) : IRepository<T> where T : class
{
    private readonly DbSet<T> _dbSet = context.Set<T>();

    public void Add(T entity)
    {
        _dbSet.Add(entity);
        context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = _dbSet.Find(id);
        if (entity is not null)
        {
            _dbSet.Remove(entity);
            context.SaveChanges();
        }
    }

    public IEnumerable<T> GetAll()
    {
        return [.. _dbSet];
    }

    public void Update(T entity)
    {
        context.Entry(entity).State = EntityState.Modified;
        context.SaveChanges();
    }
}
