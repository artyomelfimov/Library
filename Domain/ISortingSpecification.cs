using System.Linq.Expressions;

namespace Domain;

public interface ISortingSpecification<TEntity>
{
    SortingDirection Direction { get; }
    Expression<Func<TEntity, object>> SortingExpression();
}