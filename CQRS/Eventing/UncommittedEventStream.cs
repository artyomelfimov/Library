using System.Collections;

#nullable disable
namespace CQRS.Eventing;

public class UncommittedEventStream : IEnumerable<UncommittedEvent>, IEnumerable
{
    private readonly List<UncommittedEvent> _events = new();
    private readonly Dictionary<Guid, EventSourceInformation> _eventSourceInformation = new Dictionary<Guid, EventSourceInformation>();
    private Guid? _singleSource;

    public UncommittedEventStream(Guid commitId) => CommitId = commitId;

    public Guid CommitId { get; }

    public bool HasSingleSource { get; private set; } = true;

    public long CurrentVersion
    {
        get
        {
            if (!HasSingleSource)
                throw new InvalidOperationException("Event stream must have a single source in order to retrieve its source current version.");
            return _eventSourceInformation[SourceId].InitialVersion;
        }
    }

    public long InitialVersion
    {
        get
        {
            if (!HasSingleSource)
                throw new InvalidOperationException("Event stream must have a single source in order to retrieve its source initial version.");
            return _eventSourceInformation[SourceId].InitialVersion;
        }
    }

    public bool IsNotEmpty => _events.Count > 0;

    public Guid SourceId
    {
        get
        {
            if (!HasSingleSource)
                throw new InvalidOperationException("Event stream must have a single source in order to retrieve its source.");
            return _singleSource.Value;
        }
    }

    public IEnumerable<EventSourceInformation> Sources
    {
        get => (IEnumerable<EventSourceInformation>)_eventSourceInformation.Values;
    }

    public void Append(UncommittedEvent evnt)
    {
        if (_events.Count > 0 && HasSingleSource)
        {
            if (_events[0].EventSourceId != evnt.EventSourceId)
                HasSingleSource = false;
        }
        else if (_events.Count == 0)
            _singleSource = new Guid?(evnt.EventSourceId);
        _events.Add(evnt);
        evnt.OnAppendedToStream(CommitId);
        UpdateEventSourceInformation(evnt);
    }

    IEnumerator IEnumerable.GetEnumerator() => (IEnumerator)GetEnumerator();

    public IEnumerator<UncommittedEvent> GetEnumerator()
    {
        return (IEnumerator<UncommittedEvent>)_events.GetEnumerator();
    }

    private void UpdateEventSourceInformation(UncommittedEvent evnt)
    {
        EventSourceInformation sourceInformation = new EventSourceInformation(evnt.EventSourceId, evnt.InitialVersionOfEventSource, evnt.EventSequence);
        _eventSourceInformation[evnt.EventSourceId] = sourceInformation;
    }
}
