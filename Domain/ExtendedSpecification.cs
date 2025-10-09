using LinqSpecs;

namespace Domain;

public abstract class ExtendedSpecification<TEntity> : Specification<TEntity>
{
    public virtual int Skip() => 0;

    public virtual int Take() => int.MaxValue;

    public virtual IEnumerable<ISortingSpecification<TEntity>> Sortings()
    {
        return [];
    }
}
