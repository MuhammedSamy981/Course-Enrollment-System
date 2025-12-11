
using DataLayer.Database;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Repositories;
public class GenericRepository<TEntity> : IGenericRepository<TEntity>
where TEntity : class
{
    private readonly ApplicationDbContext applicationDbContext;

    public GenericRepository(ApplicationDbContext applicationDbContext)
    {
        this.applicationDbContext = applicationDbContext;
    }
        public List<TEntity> GetAll()
    {
        return applicationDbContext.Set<TEntity>().AsNoTracking().ToList();
    }
    public List<TEntity> GetAll(int pageNumber,int pageSize)
    {
        return applicationDbContext.Set<TEntity>().AsNoTracking().Skip((pageNumber - 1) * pageSize)
        .Take(pageSize).ToList();
    }

        public int GetCount()
  {
    return applicationDbContext.Set<TEntity>().Count();
  }

    public TEntity? GetById(int? id)
    {
        return applicationDbContext.Set<TEntity>().Find(id);
    }

    public void Add(TEntity entity)
    {
        applicationDbContext.Set<TEntity>().Add(entity);
    }

    public void Update(TEntity entity)
    {
        applicationDbContext.Set<TEntity>().Update(entity);
    }

    public void Remove(TEntity entity)
    {
        applicationDbContext.Set<TEntity>().Remove(entity);
    }



}