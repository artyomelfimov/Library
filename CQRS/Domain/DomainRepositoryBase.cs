using CQRS.Domain.Creators;
using CQRS.Eventing;
using CQRS.Eventing.Sourcing.Snapshotting;

#nullable disable
namespace CQRS.Domain;

public class DomainRepositoryBase
{
    private static readonly ThreadLocal<List<Action<AggregateRoot, UncommittedEvent>>> EventAppliedCallbacks = new((Func<List<Action<AggregateRoot, UncommittedEvent>>>)(() => new List<Action<AggregateRoot, UncommittedEvent>>()));
    private readonly IAggregateRootCreationStrategy _aggregateRootCreator;

    public DomainRepositoryBase()
    {
        _aggregateRootCreator = (IAggregateRootCreationStrategy)new DefaultAggregateRootCreationStrategy();
    }

    public void ApplyEvent<TAggregateRoot>(
      TAggregateRoot aggregateRoot,
      UncommittedEvent appliedEvent)
      where TAggregateRoot : AggregateRoot
    {
        foreach (Action<AggregateRoot, UncommittedEvent> action in DomainRepositoryBase.EventAppliedCallbacks.Value)
            action((AggregateRoot)aggregateRoot, appliedEvent);
    }

    public AggregateRoot Load(
      Type aggreateRootType,
      Snapshot snapshot,
      CommittedEventStream eventStream,
      ISnapshotRepository snapshotRepository)
    {
        AggregateRoot aggregateRoot;
        if (!snapshotRepository.TryLoadFromSnapshot(aggreateRootType, snapshot, eventStream, out aggregateRoot))
            aggregateRoot = GetByIdFromScratch(aggreateRootType, eventStream);
        return aggregateRoot;
    }

    public static void RegisterThreadStaticEventAppliedCallback(
      Action<AggregateRoot, UncommittedEvent> callback)
    {
        DomainRepositoryBase.EventAppliedCallbacks.Value.Add(callback);
    }

    public static void UnregisterThreadStaticEventAppliedCallback(
      Action<AggregateRoot, UncommittedEvent> callback)
    {
        DomainRepositoryBase.EventAppliedCallbacks.Value.Remove(callback);
    }

    protected AggregateRoot GetByIdFromScratch(
      Type aggregateRootType,
      CommittedEventStream committedEventStream)
    {
        AggregateRoot byIdFromScratch = (AggregateRoot)null;
        if (!committedEventStream.IsEmpty)
        {
            byIdFromScratch = _aggregateRootCreator.CreateAggregateRoot(aggregateRootType);
            byIdFromScratch.InitializeFromHistory(committedEventStream);
        }
        return byIdFromScratch;
    }
}
