namespace CQRS.Eventing.Sourcing;

public interface IEventSource
{
    event EventHandler<EventAppliedEventArgs> EventApplied;
    Guid EventSourceId { get; }
    long InitialVersion { get; }
    long Version { get; }
    void AcceptChanges();
    void InitializeFromHistory(CommittedEventStream history);
}
