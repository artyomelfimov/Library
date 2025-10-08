namespace CQRS.Eventing;

public class StoredEvent<T> : StoredEvent
{
    public StoredEvent(
      Guid eventIdentifier,
      DateTime eventTimeStamp,
      string eventName,
      Version eventVersion,
      Guid eventSourceId,
      long eventSequence,
      T data)
      : base(eventIdentifier, eventTimeStamp, eventName, eventVersion, eventSourceId, eventSequence)
    {
        Data = data;
    }

    public T Data { get; }

    public StoredEvent<TOther> Clone<TOther>(TOther data)
    {
        return new StoredEvent<TOther>(EventIdentifier, EventTimeStamp, EventName, EventVersion, EventSourceId, EventSequence, data);
    }
}
