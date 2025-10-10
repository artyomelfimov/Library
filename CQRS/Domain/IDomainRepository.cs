#nullable disable
namespace CQRS.Domain;

public interface IDomainRepository<TAggregateRoot> where TAggregateRoot : AggregateRoot
{
    AggregateRoot GetById(Type aggregateRootType, Guid eventSourceId, long? lastKnownRevision);
    TAggregateRoot GetById(Guid eventSourceId, long? lastKnownRevision);
    TAggregateRoot GetById(Guid eventSourceId);
    void Save(TAggregateRoot aggregateRoot);
}
