using CQRS.Common;
using CQRS.Eventing.Sourcing;

namespace CQRS.Eventing.Bus;

public interface ISourcedPublishableEvent : ISourcedEvent, IEvent, IMessage
{
    Guid CommitId { get; }

    object Payload { get; }
}
