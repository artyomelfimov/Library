using System.Linq.Expressions;

namespace Domain;

public interface IFetchStrategy<TEntity> where TEntity : Entity
{
    IEnumerable<Expression<Func<TEntity, object>>> Paths { get; }
    IFetchStrategy<TEntity> Include(Expression<Func<TEntity, object>> path);
}