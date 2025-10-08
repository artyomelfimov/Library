using System.Collections;

namespace CQRS.Eventing;

public class CommittedEventStream : IEnumerable<CommittedEvent>, IEnumerable
{
    private readonly List<CommittedEvent> _events = [];

    public CommittedEventStream(Guid sourceId) => SourceId = sourceId;

    public CommittedEventStream(Guid sourceId, params CommittedEvent[] events)
      : this(sourceId, (IEnumerable<CommittedEvent>)events)
    {
    }

    public CommittedEventStream(Guid sourceId, IEnumerable<CommittedEvent> events)
    {
        SourceId = sourceId;
        if (events != null)
            _events = [.. events];
        ValidateEventInformation((IReadOnlyCollection<CommittedEvent>)_events);
        if (_events.Count <= 0)
            return;
        FromVersion = _events.First<CommittedEvent>().EventSequence;
        ToVersion = _events.Last<CommittedEvent>().EventSequence;
        ToVersion = _events.OrderByDescending<CommittedEvent, long>((Func<CommittedEvent, long>)(evnt => evnt.EventSequence)).First<CommittedEvent>().EventSequence;
    }

    public long FromVersion { get; }

    public Guid SourceId { get; }

    public long ToVersion { get; }

    public long CurrentSourceVersion => ToVersion;

    public bool IsEmpty => _events.Count == 0;

    IEnumerator IEnumerable.GetEnumerator() => (IEnumerator)GetEnumerator();

    public IEnumerator<CommittedEvent> GetEnumerator()
    {
        return (IEnumerator<CommittedEvent>)_events.GetEnumerator();
    }

    private void ValidateEventInformation(IReadOnlyCollection<CommittedEvent> events)
    {
        if (events == null || events.Count == 0)
            return;
        CommittedEvent evnt1 = events.First<CommittedEvent>();
        long eventSequence = evnt1.EventSequence;
        Guid sourceId1 = SourceId;
        long expectedSequence1 = eventSequence;
        ValidateSingleEvent(evnt1, 0L, sourceId1, expectedSequence1);
        for (int index = 1; index < _events.Count; ++index)
        {
            CommittedEvent evnt2 = _events[index];
            Guid sourceId2 = SourceId;
            long expectedSequence2 = eventSequence + (long)index;
            ValidateSingleEvent(evnt2, (long)index, sourceId2, expectedSequence2);
        }
    }

    private void ValidateSingleEvent(
      CommittedEvent evnt,
      long position,
      Guid expectedSourceId,
      long expectedSequence)
    {
        if (evnt == null)
            throw new ArgumentNullException("events", $"The events stream contains a null reference at position {position}.");
        if (evnt.EventSourceId != expectedSourceId)
            throw new ArgumentException("events", "The events stream contains an event that is related to another event " + $"source at position {position}. Expected event source id {this.SourceId}, but actual was {evnt.EventSourceId}");
        if (evnt.EventSequence != expectedSequence)
            throw new ArgumentException("events", "The events stream contains an committed event with an illigal sequence at " + $"position {position}. The expected sequence is {expectedSequence}, but actual was {evnt.EventSequence}.");
    }
}
