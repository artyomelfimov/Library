using CQRS.Common;

#nullable disable
namespace CQRS.Eventing.Sourcing;

[Serializable]
public abstract class SourcedEvent : Event, ISourcedEvent, IEvent, IMessage
{
    protected SourcedEvent()
    {
        EventSourceId = Guid.Empty;
        EventSequence = -1L;
    }

    protected SourcedEvent(Guid id, Guid eventSourceId, long eventSequence, DateTime timeStamp)
      : base(id, timeStamp)
    {
        EventSourceId = eventSourceId;
        EventSequence = eventSequence;
    }

    protected SourcedEvent(
      Guid id,
      Guid eventSourceId,
      long eventSequence,
      DateTime timeStamp,
      Version version)
      : base(id, timeStamp, version)
    {
        EventSourceId = eventSourceId;
        EventSequence = eventSequence;
    }

    public virtual void InitializeFrom(StoredEvent stored)
    {
        Id = stored.EventIdentifier;
        EventSourceId = stored.EventSourceId;
        EventSequence = stored.EventSequence;
        TimeStamp = stored.EventTimeStamp;
    }

    public void ClaimEvent(Guid eventSourceId, long sequence)
    {
        EventSourceId = !(EventSourceId != Guid.Empty) ? eventSourceId : throw new InvalidOperationException($"The event is already owned by event source with id {EventSourceId}.");
        EventSequence = sequence;
    }

    public long EventSequence { get; internal set; }
    public Guid EventSourceId { get; internal set; }
}
