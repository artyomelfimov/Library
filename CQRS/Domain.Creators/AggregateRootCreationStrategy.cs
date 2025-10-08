namespace CQRS.Domain.Creators;

public abstract class AggregateRootCreationStrategy : IAggregateRootCreationStrategy
{
    protected abstract AggregateRoot CreateAggregateRootFromType(Type aggregateRootType);

    public AggregateRoot CreateAggregateRoot(Type aggregateRootType)
    {
        return aggregateRootType.IsSubclassOf(typeof(AggregateRoot)) ? CreateAggregateRootFromType(aggregateRootType) : throw new ArgumentOutOfRangeException(nameof(aggregateRootType), $"Specified type {aggregateRootType.FullName} is not a subclass of AggregateRoot class.");
    }

    public T CreateAggregateRoot<T>() where T : AggregateRoot
    {
        return (T)CreateAggregateRoot(typeof(T));
    }
}