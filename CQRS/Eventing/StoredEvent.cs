namespace CQRS.Eventing;

public abstract class StoredEvent
{
    protected StoredEvent(
      Guid eventIdentifier,
      DateTime eventTimeStamp,
      string eventName,
      Version eventVersion,
      Guid eventSourceId,
      long eventSequence)
    {
        EventIdentifier = eventIdentifier;
        EventTimeStamp = eventTimeStamp;
        EventName = eventName;
        EventVersion = eventVersion;
        EventSourceId = eventSourceId;
        EventSequence = eventSequence;
    }

    public Guid EventIdentifier { get; }

    public string EventName { get; }

    public long EventSequence { get; }

    public Guid EventSourceId { get; }

    public DateTime EventTimeStamp { get; }

    public Version EventVersion { get; set; }
}
