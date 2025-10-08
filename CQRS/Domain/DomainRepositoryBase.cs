using CQRS.Domain.Creators;
using CQRS.Eventing;
using CQRS.Eventing.Sourcing.Snapshotting;

#nullable disable
namespace CQRS.Domain;

public class DomainRepositoryBase
{
    private static readonly ThreadLocal<List<Action<AggregateRootCreationStrategy, UncommittedEvent>>> EventAppliedCallbacks = new ThreadLocal<List<Action<AggregateRootCreationStrategy, UncommittedEvent>>>((Func<List<Action<AggregateRootCreationStrategy, UncommittedEvent>>>)(() => new List<Action<AggregateRootCreationStrategy, UncommittedEvent>>()));
    private readonly IAggregateRootCreationStrategy _aggregateRootCreator;

    public DomainRepositoryBase()
    {
        _aggregateRootCreator = (IAggregateRootCreationStrategy)new DefaultAggregateRootCreationStrategy();
    }

    public void ApplyEvent<TAggregateRoot>(
      TAggregateRoot aggregateRoot,
      UncommittedEvent appliedEvent)
      where TAggregateRoot : AggregateRootCreationStrategy
    {
        foreach (Action<AggregateRootCreationStrategy, UncommittedEvent> action in DomainRepositoryBase.EventAppliedCallbacks.Value)
            action((AggregateRootCreationStrategy)aggregateRoot, appliedEvent);
    }

    public AggregateRootCreationStrategy Load(
      Type aggreateRootType,
      Snapshot snapshot,
      CommittedEventStream eventStream,
      ISnapshotRepository snapshotRepository)
    {
        AggregateRootCreationStrategy aggregateRoot;
        if (!snapshotRepository.TryLoadFromSnapshot(aggreateRootType, snapshot, eventStream, out aggregateRoot))
            aggregateRoot = GetByIdFromScratch(aggreateRootType, eventStream);
        return aggregateRoot;
    }

    public static void RegisterThreadStaticEventAppliedCallback(
      Action<AggregateRootCreationStrategy, UncommittedEvent> callback)
    {
        DomainRepositoryBase.EventAppliedCallbacks.Value.Add(callback);
    }

    public static void UnregisterThreadStaticEventAppliedCallback(
      Action<AggregateRootCreationStrategy, UncommittedEvent> callback)
    {
        DomainRepositoryBase.EventAppliedCallbacks.Value.Remove(callback);
    }

    protected AggregateRootCreationStrategy GetByIdFromScratch(
      Type aggregateRootType,
      CommittedEventStream committedEventStream)
    {
        AggregateRootCreationStrategy byIdFromScratch = (AggregateRootCreationStrategy)null;
        if (committedEventStream.Any())
        {
            byIdFromScratch = _aggregateRootCreator.CreateAggregateRoot(aggregateRootType);
            byIdFromScratch.InitializeFromHistory(committedEventStream);
        }
        return byIdFromScratch;
    }
}
