using CQRS.Common;

namespace CQRS.Eventing.Bus;

public interface IPublishedEvent<out TEvent> : IPublishedEvent, IEvent, IMessage
{
    new TEvent Payload { get; }
}
