using CQRS.Common;
using CQRS.Eventing.Sourcing;

namespace CQRS.Eventing.Bus;

public abstract class SourcedPublishableEvent :
  SourcedEvent,
  ISourcedPublishableEvent,
  ISourcedEvent,
  IEvent,
  IMessage
{
    protected SourcedPublishableEvent(ISourcedPublishableEvent @event)
      : base(@event.Id, @event.EventSourceId, @event.EventSequence, @event.TimeStamp, @event.EventVersion)
    {
        Payload = @event.Payload;
        CommitId = @event.CommitId;
    }

    protected SourcedPublishableEvent(
      Guid id,
      Guid eventSourceId,
      long eventSequence,
      DateTime timeStamp,
      object payload,
      Version eventVersion,
      Guid commitId)
      : base(id, eventSourceId, eventSequence, timeStamp, eventVersion)
    {
        Payload = payload;
        CommitId = commitId;
    }

    public Guid CommitId { get; protected set; }

    public object Payload { get; }
}
