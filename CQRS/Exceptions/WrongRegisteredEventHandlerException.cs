#nullable disable
using CQRS.Properties;

namespace CQRS.Exceptions;

public class WrongRegisteredEventHandlerException : Exception
{
    public WrongRegisteredEventHandlerException(Type eventHandlerType, Exception innerException = null)
      : base(string.Format(Resources.StrFmtErrorWrongRegisteredEventHandler, (object)eventHandlerType.Name), innerException)
    {
        ArgumentNullException.ThrowIfNull(eventHandlerType);
        EventHandlerType = eventHandlerType;
    }

    public Type EventHandlerType { get; }
}
