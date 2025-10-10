using CQRS.Common;
using CQRS.Eventing.Sourcing;

namespace CQRS.Eventing.Bus;

public interface ISourcedPublishedEvent<out TEvent> :
  ISourcedPublishableEvent,
  ISourcedEvent,
  IEvent,
  IMessage
{
    new TEvent Payload { get; }
}
