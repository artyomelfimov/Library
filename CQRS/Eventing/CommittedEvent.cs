using CQRS.Eventing.Bus;

namespace CQRS.Eventing;

public class CommittedEvent(
  Guid commitId,
  Guid id,
  Guid eventSourceId,
  long eventSequence,
  DateTime timeStamp,
  object payload,
  Version eventVersion) : SourcedPublishableEvent(id, eventSourceId, eventSequence, timeStamp, payload, eventVersion, commitId)
{
    public override string ToString() => $"{Payload.GetType().FullName}[{Id:D}]";
}
