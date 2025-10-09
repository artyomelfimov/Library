using CQRS.Eventing;
using Domain;

#nullable disable
namespace CQRS.Domain.UnitOfWork;

public abstract class UnitOfWorkBase : IUnitOfWork, IDisposable
{
    private readonly Action<AggregateRoot, UncommittedEvent> _eventAppliedCallback;

    protected UnitOfWorkBase(Guid commandId)
    {
        CommandId = commandId;
        _eventAppliedCallback = new Action<AggregateRoot, UncommittedEvent>(AggregateRootEventAppliedHandler);
        IsDisposed = false;
        InitializeAppliedEventHandler();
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
        IsDisposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public void Rollback() => throw new NotImplementedException();

    private void DestroyAppliedEventHandler()
    {
        DomainRepositoryBase.UnregisterThreadStaticEventAppliedCallback(_eventAppliedCallback);
    }

    private void InitializeAppliedEventHandler()
    {
        DomainRepositoryBase.RegisterThreadStaticEventAppliedCallback(this._eventAppliedCallback);
    }
}
