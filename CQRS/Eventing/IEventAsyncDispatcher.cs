namespace CQRS.Eventing;

public interface IEventAsyncDispatcher
{
    Task DispatchEventAsync<T>(T @event) where T : class, IEvent;
}
