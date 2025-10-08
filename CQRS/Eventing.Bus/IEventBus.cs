namespace CQRS.Eventing.Bus;

public interface IEventBus<in TEvent> where TEvent : IEvent
{
    void Publish(TEvent @event);

    void Publish(IEnumerable<TEvent> events);
}
