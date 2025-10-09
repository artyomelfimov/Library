using LinqSpecs;

#nullable disable
namespace Domain;

public interface IRepository<TEntity> where TEntity : Entity
{
    void Create(TEntity entity);
    void CreateOrUpdate(TEntity entity);
    void Update(TEntity entity);
    void Delete(TEntity entity);
    TEntity Get(Guid id);
    IEnumerable<TEntity> FindAll(Specification<TEntity> specification = null, IFetchStrategy<TEntity> fetch = null);
}
