namespace CQRS.Eventing;

public interface IEventHandlerAsync<in TEvent> where TEvent : IEvent
{
    Task HandleAsync(TEvent @event);
}
