namespace CQRS.Eventing;

public interface IEventHandlerFactory
{
    IReadOnlyCollection<IEventHandler<TEvent>> Create<TEvent>() where TEvent : IEvent;

    IReadOnlyCollection<IEventHandler> Create(IEvent @event);
}
