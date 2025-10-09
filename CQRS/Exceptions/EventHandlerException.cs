using CQRS.Eventing;
using CQRS.Properties;

#nullable disable
namespace CQRS.Exceptions;

[Serializable]
public class EventHandlerException : Exception
{
    public EventHandlerException(
      string message,
      IEvent @event,
      Type eventHandlerType,
      Exception innerException = null)
      : base(message, innerException)
    {
        ArgumentNullException.ThrowIfNull(eventHandlerType);
        ArgumentNullException.ThrowIfNull(@event);
        Event = @event;
        EventHandlerType = eventHandlerType;
    }

    public EventHandlerException(IEvent @event, Type eventHandlerType, Exception innerException)
      : this(string.Format(Resources.StrFmtErrorOnEventHandle, (object)@event, (object)eventHandlerType), @event, eventHandlerType, innerException)
    {
    }

    public IEvent Event { get; }
    public Type EventHandlerType { get; }
}
