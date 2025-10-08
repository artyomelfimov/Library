namespace CQRS.Eventing;

public interface IEventHandler<in TEvent> : IEventHandler where TEvent : IEvent
{
    void Handle(TEvent @event);
}
