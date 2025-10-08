using CQRS.Eventing.Sourcing.Snapshotting;

#nullable disable
namespace CQRS.Eventing.Sourcing;

public abstract class EventSource : IEventSource
{
    [NonSerialized]
    private long _currentVersion;
    [NonSerialized]
    private readonly Dictionary<Type, Action<object>> _eventHandlers = [];
    [NonSerialized]
    private Guid _eventSourceId;
    [NonSerialized]
    private long _initialVersion;

    public event EventHandler<EventAppliedEventArgs> EventApplied;

    protected EventSource() => EventSourceId = Guid.NewGuid();

    protected EventSource(Guid eventSourceId)
      : this()
    {
        EventSourceId = eventSourceId;
    }

    protected internal void ApplyEvent(object evnt)
    {
        System.Version version = evnt.GetType().Assembly.GetName().Version;
        long nextSequence = GetNextSequence();
        UncommittedEvent wrappedEvent = new UncommittedEvent(Guid.NewGuid(), this.EventSourceId, nextSequence, this._initialVersion, DateTime.UtcNow, evnt, version);
        HandleEvent(wrappedEvent.Payload);
        OnEventApplied(wrappedEvent);
    }

    protected internal void RegisterHandler<TEvent>(Action<TEvent> handler)
    {
        _eventHandlers.Add(typeof(TEvent), (Action<object>)(eventA => handler((TEvent)eventA)));
    }

    public virtual void InitializeFromHistory(CommittedEventStream history)
    {
        if (_initialVersion != Version)
            throw new InvalidOperationException("Cannot apply history when instance has uncommitted changes.");
        if (history.IsEmpty)
            return;
        _eventSourceId = history.SourceId;
        foreach (CommittedEvent evnt in history)
            ApplyEventFromHistory(evnt);
        _initialVersion = history.CurrentSourceVersion;
    }

    public virtual void InitializeFromSnapshot(Snapshot snapshot)
    {
        _eventSourceId = snapshot.EventSourceId;
        _initialVersion = _currentVersion = snapshot.Version;
    }

    protected virtual void HandleEvent(object eventA)
    {
        _eventHandlers[eventA.GetType()](eventA);
    }

    protected virtual void OnEventApplied(UncommittedEvent wrappedEvent)
    {
        EventHandler<EventAppliedEventArgs> eventApplied = EventApplied;
        if (eventApplied == null)
            return;
        eventApplied((object)this, new EventAppliedEventArgs(wrappedEvent));
    }

    public void AcceptChanges() => _initialVersion = Version;

    public Guid EventSourceId
    {
        get => _eventSourceId;
        protected set => _eventSourceId = value;
    }

    public long InitialVersion => _initialVersion;

    public long Version => _currentVersion;

    public override string ToString()
    {
        return $"{GetType().FullName}[{EventSourceId.ToString("D")}]";
    }

    private void ApplyEventFromHistory(CommittedEvent evnt)
    {
        ValidateHistoricalEvent(evnt);
        HandleEvent(evnt.Payload);
        ++_currentVersion;
    }

    private long GetNextSequence()
    {
        if (_initialVersion > 0L && _currentVersion == 0L)
            _currentVersion = _initialVersion;
        ++_currentVersion;
        return _currentVersion;
    }

    private void ValidateHistoricalEvent(CommittedEvent evnt)
    {
        if (evnt.EventSourceId != EventSourceId)
            throw new InvalidOperationException("Cannot apply historical event from other event source.");
        if (evnt.EventSequence != Version + 1L)
            throw new InvalidOperationException($"Cannot apply event with sequence {evnt.EventSequence}. Since the initial version of the aggregate root is {this.Version}. Only an event with sequence number {this.Version + 1L} can be applied.");
    }
}
