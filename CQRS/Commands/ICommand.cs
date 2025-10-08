using CQRS.Common;

namespace CQRS.Commands;

public interface ICommand : IMessage
{
    long? KnownVersion { get; }
}
