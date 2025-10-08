using CQRS.Domain;
using CQRS.Domain.UnitOfWork;
using CQRS.Eventing.Bus;
using CQRS.Eventing.Sourcing.Snapshotting;
using CQRS.Eventing.Storages;
using Domain;
using System;

#nullable disable
namespace CQRS.Domain.UnitOfWork;

public class UnitOfWorkFactory : IUnitOfWorkFactory
{
    private readonly IEventBus<ISourcedPublishableEvent> _eventBus;
    private readonly IEventStore _eventStore;
    private readonly ISnapshotStore _snapshotStore;
    private readonly ISnapshottingPolicy _snapshottingPolicy;

    public UnitOfWorkFactory(
      IEventStore eventStore,
      IEventBus<ISourcedPublishableEvent> eventBus,
      ISnapshotStore snapshotStore,
      ISnapshottingPolicy snapshottingPolicy)
    {
        this._snapshottingPolicy = snapshottingPolicy;
        this._snapshotStore = snapshotStore;
        this._eventBus = eventBus;
        this._eventStore = eventStore;
    }

    public IDomainRepository<TAggregateRoot> CreateRepository<TAggregateRoot>() where TAggregateRoot : AggregateRoot
    {
        return (IDomainRepository<TAggregateRoot>)new DomainRepository<TAggregateRoot>(this._eventStore, this._snapshotStore, (ISnapshotRepository)new SnapshotRepository());
    }

    public IUnitOfWork CreateUnitOfWork(Guid commandId)
    {
        if (UnitOfWorkContext.Current != null)
            throw new InvalidOperationException("There is already a unit of work created for this context.");
        SnapshotRepository snapshotRepository = new SnapshotRepository();
        CQRS.Domain.UnitOfWork.UnitOfWork unitOfWork = new Northis.CQRS.Domain.UnitOfWork.UnitOfWork(commandId, (ISnapshotRepository)snapshotRepository, this._eventBus, this._snapshotStore, this._eventStore, this._snapshottingPolicy);
        UnitOfWorkContext.Bind((IUnitOfWork)unitOfWork);
        return (IUnitOfWork)unitOfWork;
    }
}
