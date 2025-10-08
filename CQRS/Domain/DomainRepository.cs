using CQRS.Domain.Creators;
using CQRS.Eventing;
using CQRS.Eventing.Sourcing.Snapshotting;
using CQRS.Eventing.Storages;

namespace CQRS.Domain;

public class DomainRepository<TAggregateRoot> :
  DomainRepositoryBase,
  IDomainRepository<TAggregateRoot>
  where TAggregateRoot : AggregateRootCreationStrategy
{
    private readonly ISnapshotRepository _snapshotRepository;

    public DomainRepository(
      IEventStore eventStore,
      ISnapshotStore snapshotStore,
      ISnapshotRepository snapshotRepository)
    {
        EventStore = eventStore;
        SnapshotStore = snapshotStore;
        _snapshotRepository = snapshotRepository;
    }

    public IEventStore EventStore { get; }

    public ISnapshotStore SnapshotStore { get; }

    public void Create(TAggregateRoot aggregateRoot) => this.Save(aggregateRoot);

    public TAggregateRoot GetById(Guid eventSourceId, long? lastKnownRevision)
    {
        return (TAggregateRoot)GetById(typeof(TAggregateRoot), eventSourceId, lastKnownRevision);
    }

    public TAggregateRoot GetById(Guid eventSourceId) => GetById(eventSourceId, new long?());

    public AggregateRootCreationStrategy GetById(Type aggregateRootType, Guid eventSourceId, long? lastKnownRevision)
    {
        long maxVersion = lastKnownRevision ?? long.MaxValue;
        long minVersion = long.MinValue;
        Snapshot snapshot = SnapshotStore.GetSnapshot(eventSourceId, maxVersion);
        if (snapshot != null)
            minVersion = snapshot.Version + 1L;
        CommittedEventStream eventStream = EventStore.ReadFrom(eventSourceId, minVersion, maxVersion);
        return Load(aggregateRootType, snapshot, eventStream, _snapshotRepository);
    }

    public void Save(TAggregateRoot aggregateRoot)
    {
        foreach (UncommittedEvent change in aggregateRoot.GetChanges())
            ApplyEvent<TAggregateRoot>(aggregateRoot, change);
    }
}
