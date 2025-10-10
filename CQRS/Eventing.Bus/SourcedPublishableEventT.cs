using CQRS.Common;
using CQRS.Eventing.Sourcing;

namespace CQRS.Eventing.Bus;

public class SourcedPublishableEvent<TEvent>(ISourcedPublishableEvent @event) :
  SourcedPublishableEvent(@event),
  ISourcedPublishedEvent<TEvent>,
  ISourcedPublishableEvent,
  ISourcedEvent,
  IEvent,
  IMessage
{
    public new TEvent Payload => (TEvent)base.Payload;
}
