#nullable disable
using LinqSpecs;

namespace Domain;

public interface IExtendedRepository<TEntity> : IRepository<TEntity> where TEntity : Entity
{
    int Count(Specification<TEntity> specification = null);

    IEnumerable<TEntity> FindAll(
      ExtendedSpecification<TEntity> specification,
      IFetchStrategy<TEntity> fetch = null);
}
