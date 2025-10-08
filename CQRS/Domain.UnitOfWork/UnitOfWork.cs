using CQRS.Domain;
using CQRS.Eventing;
using CQRS.Eventing.Bus;
using CQRS.Eventing.Sourcing.Snapshotting;
using CQRS.Eventing.Storages;
using System;
using System.Collections.Generic;
using System.Threading;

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
        this._repository = snapshotRepository;
        this._snapshottingPolicy = snapshottingPolicy;
        this._eventBus = eventBus;
        this._snapshotStore = snapshotStore;
        this._eventStore = eventStore;
        this._eventStream = new UncommittedEventStream(commandId);
        this._dirtyInstances = new Queue<AggregateRoot>();
    }

    public override void Commit()
    {
        this._eventStore.Store(this._eventStream);
        this._eventBus.Publish((IEnumerable<ISourcedPublishableEvent>)this._eventStream);
        this.CreateSnapshots();
    }

    public override string ToString() => $"{this.CommandId}@{Thread.CurrentThread.ManagedThreadId}";

    protected override void AggregateRootEventAppliedHandler(
      AggregateRoot aggregateRoot,
      UncommittedEvent evnt)
    {
        this.RegisterDirtyInstance(aggregateRoot);
        this._eventStream.Append(evnt);
    }

    private void CreateSnapshots()
    {
        foreach (AggregateRoot dirtyInstance in this._dirtyInstances)
            this.TryCreateCreateSnapshot(dirtyInstance);
    }

    private void RegisterDirtyInstance(AggregateRoot dirtyInstance)
    {
        if (this._dirtyInstances.Contains(dirtyInstance))
            return;
        this._dirtyInstances.Enqueue(dirtyInstance);
    }

    private void TryCreateCreateSnapshot(AggregateRoot savedInstance)
    {
        if (!this._snapshottingPolicy.ShouldCreateSnapshot(savedInstance))
            return;
        Snapshot snapshot = this._repository.TryTakeSnapshot(savedInstance);
        if (snapshot != null)
            this._snapshotStore.SaveSnapshot(snapshot);
    }
}
