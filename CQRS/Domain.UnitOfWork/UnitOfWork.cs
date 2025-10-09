using CQRS.Eventing;
using CQRS.Eventing.Bus;
using CQRS.Eventing.Sourcing.Snapshotting;
using CQRS.Eventing.Storages;


#nullable disable
namespace CQRS.Domain.UnitOfWork;

public class UnitOfWork : UnitOfWorkBase
{
    private readonly Queue<AggregateRoot> _dirtyInstances;
    private readonly IEventBus<ISourcedPublishableEvent> _eventBus;
    private readonly IEventStore _eventStore;
    private readonly UncommittedEventStream _eventStream;
    private readonly ISnapshotRepository _repository;
    private readonly ISnapshotStore _snapshotStore;
    private readonly ISnapshottingPolicy _snapshottingPolicy;

    public UnitOfWork(
      Guid commandId,
      ISnapshotRepository snapshotRepository,
      IEventBus<ISourcedPublishableEvent> eventBus,
      ISnapshotStore snapshotStore,
      IEventStore eventStore,
      ISnapshottingPolicy snapshottingPolicy)
      : base(commandId)
    {
        _repository = snapshotRepository;
        _snapshottingPolicy = snapshottingPolicy;
        _eventBus = eventBus;
        _snapshotStore = snapshotStore;
        _eventStore = eventStore;
        _eventStream = new UncommittedEventStream(commandId);
        _dirtyInstances = new Queue<AggregateRoot>();
    }

    public override void Commit()
    {
        _eventStore.Store(_eventStream);
        _eventBus.Publish((IEnumerable<ISourcedPublishableEvent>)_eventStream);
        CreateSnapshots();
    }

    public override string ToString() => $"{CommandId}@{Environment.CurrentManagedThreadId}";

    protected override void AggregateRootEventAppliedHandler(
      AggregateRoot aggregateRoot,
      UncommittedEvent evnt)
    {
        RegisterDirtyInstance(aggregateRoot);
        _eventStream.Append(evnt);
    }

    private void CreateSnapshots()
    {
        foreach (AggregateRoot dirtyInstance in _dirtyInstances)
            TryCreateCreateSnapshot(dirtyInstance);
    }

    private void RegisterDirtyInstance(AggregateRoot dirtyInstance)
    {
        if (_dirtyInstances.Contains(dirtyInstance))
            return;
        _dirtyInstances.Enqueue(dirtyInstance);
    }

    private void TryCreateCreateSnapshot(AggregateRoot savedInstance)
    {
        if (!_snapshottingPolicy.ShouldCreateSnapshot(savedInstance))
            return;
        Snapshot snapshot = _repository.TryTakeSnapshot(savedInstance);
        if (snapshot != null)
            _snapshotStore.SaveSnapshot(snapshot);
    }
}
