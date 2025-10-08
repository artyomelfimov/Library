namespace CQRS.Eventing;

public interface IEventDispatcher
{
    void DispatchEvent<T>(T @event) where T : class, IEvent;
}
