namespace CQRS.Domain.Creators;

public interface IAggregateRootCreationStrategy
{
    AggregateRoot CreateAggregateRoot(Type aggregateRootType);

    T CreateAggregateRoot<T>() where T : AggregateRoot;
}