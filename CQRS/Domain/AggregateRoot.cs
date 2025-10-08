using CQRS.Eventing;
using CQRS.Eventing.Sourcing;

namespace CQRS.Domain;

public abstract class AggregateRoot : EventSource
{
    private readonly object _locker = new();
    private readonly List<UncommittedEvent> _uncommittedEvents = [];

    protected AggregateRoot()
    {
    }

    protected AggregateRoot(Guid id)
      : base(id)
    {
    }

    public List<UncommittedEvent> GetChanges()
    {
        lock (_locker)
        {
            List<UncommittedEvent> list = [.. _uncommittedEvents];
            _uncommittedEvents.Clear();
            return list;
        }
    }

    public void RollbackChanges(List<UncommittedEvent> changes)
    {
        lock (_locker)
            _uncommittedEvents.InsertRange(0, (IEnumerable<UncommittedEvent>)changes);
    }

    protected override void OnEventApplied(UncommittedEvent appliedEvent)
    {
        base.OnEventApplied(appliedEvent);
        lock (_locker)
            _uncommittedEvents.Add(appliedEvent);
    }
}
