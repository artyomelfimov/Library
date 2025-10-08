using CQRS.Domain.Creators;

namespace CQRS.Domain;

public interface IDomainRepository<TAggregateRoot> where TAggregateRoot : AggregateRootCreationStrategy
{
    AggregateRootCreationStrategy GetById(Type aggregateRootType, Guid eventSourceId, long? lastKnownRevision);

    TAggregateRoot GetById(Guid eventSourceId, long? lastKnownRevision);

    TAggregateRoot GetById(Guid eventSourceId);

    void Save(TAggregateRoot aggregateRoot);
}
