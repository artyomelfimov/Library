using CQRS.Common;

namespace CQRS.Eventing.Sourcing;

public interface ISourcedEvent : IEvent, IMessage
{
    long EventSequence { get; }

    Guid EventSourceId { get; }

    void ClaimEvent(Guid eventSourceId, long sequence);

    void InitializeFrom(StoredEvent stored);
}
