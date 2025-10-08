namespace CQRS.Eventing;

public interface IEventHandlerAsyncFactory
{
    IReadOnlyCollection<IEventHandlerAsync<TEvent>> Create<TEvent>() where TEvent : IEvent;

    IReadOnlyCollection<IEventHandlerAsync<TEvent>> Create<TEvent>(TEvent @event) where TEvent : IEvent;
}
