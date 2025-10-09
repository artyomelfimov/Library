using CQRS.Eventing;
using CQRS.Properties;

#nullable disable
namespace CQRS.Exceptions;

[Serializable]
public class EventHandlingException : AggregateException
{
    public EventHandlingException(
      string message,
      IEvent @event,
      IReadOnlyCollection<EventHandlerException> innerExceptions)
      : base(message, (IEnumerable<Exception>)innerExceptions)
    {
        ArgumentNullException.ThrowIfNull(innerExceptions);
        ArgumentNullException.ThrowIfNull(@event);
        Event = @event;
    }

    public EventHandlingException(
      IEvent @event,
      IReadOnlyCollection<EventHandlerException> innerExceptions)
      : this(string.Format(Resources.StrFmtErrorOnEventHandling, (object)@event), @event, innerExceptions)
    {
    }

    public IEvent Event { get; }
}
