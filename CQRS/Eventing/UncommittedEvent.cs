using CQRS.Eventing.Bus;

namespace CQRS.Eventing;

public class UncommittedEvent : SourcedPublishableEvent
{
    public UncommittedEvent(
      Guid id,
      Guid eventSourceId,
      long eventSequence,
      long initialVersionOfEventSource,
      DateTime timeStamp,
      object payload,
      Version eventVersion)
      : base(id, eventSourceId, eventSequence, timeStamp, payload, eventVersion, Guid.Empty)
    {
        InitialVersionOfEventSource = initialVersionOfEventSource;
    }

    public long InitialVersionOfEventSource { get; }

    public void OnAppendedToStream(Guid streamCommitId) => CommitId = streamCommitId;

    public override string ToString() => $"{Payload.GetType().FullName}[{Id:D}]";
}
