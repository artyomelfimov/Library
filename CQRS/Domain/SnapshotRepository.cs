using CQRS.Domain.Creators;
using CQRS.Eventing;
using CQRS.Eventing.Sourcing.Snapshotting;

#nullable disable
namespace CQRS.Domain;

public class SnapshotRepository : ISnapshotRepository
{
    private readonly IAggregateRootCreationStrategy _aggregateRootCreator;

    public SnapshotRepository()
    {
        _aggregateRootCreator = (IAggregateRootCreationStrategy)new DefaultAggregateRootCreationStrategy();
    }

    public Type GetSnapshotInterfaceType(Type aggregateType)
    {
        var source = aggregateType.GetInterfaces().Where((Func<Type, bool>)(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ISnapshotable<>)));
        return !source.Any() || source.Count() > 1 ? null : source.Single();
    }

    public bool TryTakeSnapshot(AggregateRoot aggregateRoot, out Snapshot snapshot)
    {
        snapshot = (Snapshot)null;
        var snapshotInterfaceType = GetSnapshotInterfaceType(aggregateRoot.GetType());
        if (!(snapshotInterfaceType != null))
            return false;
        var payload = snapshotInterfaceType.GetMethod("CreateSnapshot").Invoke(aggregateRoot, new object[0]);
        snapshot = new Snapshot(aggregateRoot.EventSourceId, aggregateRoot.Version, payload);
        return true;
    }

    public bool TryLoadFromSnapshot(
      Type aggregateRootType,
      Snapshot snapshot,
      CommittedEventStream committedEventStream,
      out AggregateRoot aggregateRoot)
    {
        aggregateRoot = null;
        if (snapshot == null)
            return false;
        aggregateRoot = _aggregateRootCreator.CreateAggregateRoot(aggregateRootType);
        var snapshotInterfaceType = GetSnapshotInterfaceType(aggregateRoot.GetType());
        if (snapshotInterfaceType == null)
            return false;
        aggregateRoot.InitializeFromSnapshot(snapshot);
        snapshotInterfaceType.GetMethod("RestoreFromSnapshot").Invoke(aggregateRoot, new object[1]
        {
      snapshot.Payload
        });
        aggregateRoot.InitializeFromHistory(committedEventStream);
        return true;
    }

    public Snapshot TryTakeSnapshot(AggregateRootCreationStrategy aggregateRoot)
    {
        TryTakeSnapshot(aggregateRoot, out var snapshot);
        return snapshot;
    }
}
