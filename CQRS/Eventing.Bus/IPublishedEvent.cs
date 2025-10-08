using CQRS.Common;

namespace CQRS.Eventing.Bus;

public interface IPublishedEvent : IEvent, IMessage
{
    object Payload { get; }
}
