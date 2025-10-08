using CQRS.Eventing.Sourcing.Snapshotting;

#nullable disable
namespace CQRS.Eventing.Storages;

public class MemoryEventStorage : IEventStore, ISnapshotStore
{
    private readonly Dictionary<Guid, Queue<CommittedEvent>> _events = [];
    private readonly Dictionary<Guid, Snapshot> _snapshots = [];

    public CommittedEventStream ReadFrom(Guid id, long minVersion, long maxVersion)
    {
        if (!_events.TryGetValue(id, out var source))
            return new CommittedEventStream(id);
        IEnumerable<CommittedEvent> events = source.Where<CommittedEvent>((Func<CommittedEvent, bool>)(x => x.EventSequence >= minVersion && x.EventSequence <= maxVersion));
        return new CommittedEventStream(id, events);
    }

    public void Store(UncommittedEventStream eventStream)
    {
        if (!eventStream.IsNotEmpty)
            return;
        if (!_events.TryGetValue(eventStream.SourceId, out var committedEventQueue))
        {
            committedEventQueue = new Queue<CommittedEvent>();
            _events.Add(eventStream.SourceId, committedEventQueue);
        }
        foreach (UncommittedEvent uncommittedEvent in eventStream)
            committedEventQueue.Enqueue(new CommittedEvent(eventStream.CommitId, uncommittedEvent.Id, eventStream.SourceId, uncommittedEvent.EventSequence, uncommittedEvent.TimeStamp, uncommittedEvent.Payload, uncommittedEvent.EventVersion));
    }

    public Snapshot GetSnapshot(Guid eventSourceId, long maxVersion)
    {
        if (!_snapshots.TryGetValue(eventSourceId, out var snapshot))
            return (Snapshot)null;
        return snapshot.Version > maxVersion ? (Snapshot)null : snapshot;
    }

    public void SaveSnapshot(Snapshot snapshot) => _snapshots[snapshot.EventSourceId] = snapshot;
}
