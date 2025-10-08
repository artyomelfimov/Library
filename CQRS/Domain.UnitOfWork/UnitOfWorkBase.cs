using CQRS.Domain;
using CQRS.Domain.UnitOfWork;
using CQRS.Eventing;
using System;

#nullable disable
namespace CQRS.Domain.UnitOfWork;

public abstract class UnitOfWorkBase : IUnitOfWork, IDisposable
{
    private readonly Action<AggregateRoot, UncommittedEvent> _eventAppliedCallback;

    protected UnitOfWorkBase(Guid commandId)
    {
        this.CommandId = commandId;
        this._eventAppliedCallback = new Action<AggregateRoot, UncommittedEvent>(this.AggregateRootEventAppliedHandler);
        this.IsDisposed = false;
        this.InitializeAppliedEventHandler();
    }

    ~UnitOfWorkBase() => this.Dispose(false);

    public bool IsDisposed { get; private set; }

    protected Guid CommandId { get; }

    public abstract void Commit();

    protected abstract void AggregateRootEventAppliedHandler(
      AggregateRoot aggregateRoot,
      UncommittedEvent evnt);

    protected virtual void Dispose(bool disposing)
    {
        if (this.IsDisposed)
            return;
        if (disposing)
        {
            this.DestroyAppliedEventHandler();
            UnitOfWorkContext.Unbind();
        }
        this.IsDisposed = true;
    }

    public void Dispose()
    {
        this.Dispose(true);
        GC.SuppressFinalize((object)this);
    }

    public void Rollback() => throw new NotImplementedException();

    private void DestroyAppliedEventHandler()
    {
        DomainRepositoryBase.UnregisterThreadStaticEventAppliedCallback(this._eventAppliedCallback);
    }

    private void InitializeAppliedEventHandler()
    {
        DomainRepositoryBase.RegisterThreadStaticEventAppliedCallback(this._eventAppliedCallback);
    }
}
