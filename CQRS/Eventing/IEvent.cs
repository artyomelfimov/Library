using CQRS.Common;

namespace CQRS.Eventing;

public interface IEvent : IMessage
{
    Version EventVersion { get; }
    Guid OperationId { get; set; }
}
