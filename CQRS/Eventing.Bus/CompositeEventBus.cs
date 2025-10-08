namespace CQRS.Eventing.Bus;

public class CompositeEventBus<TEvent> : IEventBus<TEvent> where TEvent : IEvent
{
    private readonly List<IEventBus<TEvent>> _wrappedBuses = [];

    public void AddBus(IEventBus<TEvent> bus) => _wrappedBuses.Add(bus);

    public void RemoveBus(IEventBus<TEvent> bus) => _wrappedBuses.Remove(bus);

    public void Publish(TEvent @event)
    {
        foreach (IEventBus<TEvent> wrappedBus in _wrappedBuses)
            wrappedBus.Publish(@event);
    }

    public void Publish(IEnumerable<TEvent> events)
    {
        foreach (IEventBus<TEvent> wrappedBus in _wrappedBuses)
            wrappedBus.Publish(events);
    }
}
