namespace DataLayer.Repositories;
public interface IGenericRepository<TEntity>
where TEntity:class
{
  List<TEntity> GetAll();
    List<TEntity> GetAll(int pageNumber,int pageSize);
    int GetCount();
  TEntity? GetById(int? id);
    void Add(TEntity entity);
    void Update(TEntity entity);
    void Remove(TEntity entity);

}