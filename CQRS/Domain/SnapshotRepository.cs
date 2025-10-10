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
        IEnumerable<Type> source = ((IEnumerable<Type>)aggregateType.GetInterfaces()).Where<Type>((Func<Type, bool>)(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ISnapshotable<>)));
        return !source.Any<Type>() || source.Count<Type>() > 1 ? (Type)null : source.Single<Type>();
    }

    public bool TryTakeSnapshot(AggregateRoot aggregateRoot, out Snapshot snapshot)
    {
        snapshot = (Snapshot)null;
        Type snapshotInterfaceType = GetSnapshotInterfaceType(aggregateRoot.GetType());
        if (!(snapshotInterfaceType != (Type)null))
            return false;
        object payload = snapshotInterfaceType.GetMethod("CreateSnapshot").Invoke((object)aggregateRoot, []);
        snapshot = new Snapshot(aggregateRoot.EventSourceId, aggregateRoot.Version, payload);
        return true;
    }

    public bool TryLoadFromSnapshot(
      Type aggregateRootType,
      Snapshot snapshot,
      CommittedEventStream committedEventStream,
      out AggregateRoot aggregateRoot)
    {
        aggregateRoot = (AggregateRoot)null;
        if (snapshot == null)
            return false;
        aggregateRoot = _aggregateRootCreator.CreateAggregateRoot(aggregateRootType);
        Type snapshotInterfaceType = GetSnapshotInterfaceType(aggregateRoot.GetType());
        if (snapshotInterfaceType == (Type)null)
            return false;
        aggregateRoot.InitializeFromSnapshot(snapshot);
        snapshotInterfaceType.GetMethod("RestoreFromSnapshot").Invoke((object)aggregateRoot,
        [
      snapshot.Payload
        ]);
        aggregateRoot.InitializeFromHistory(committedEventStream);
        return true;
    }

    public Snapshot TryTakeSnapshot(AggregateRoot aggregateRoot)
    {
        TryTakeSnapshot(aggregateRoot, out var snapshot);
        return snapshot;
    }
}
