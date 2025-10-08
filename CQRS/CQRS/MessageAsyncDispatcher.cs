using CQRS.Commands;
using CQRS.Eventing;
using CQRS.Query;

#nullable disable
namespace CQRS.CQRS;

public class MessageAsyncDispatcher :
  ICommandAsyncDispatcher,
  IQueryAsyncDispatcher,
  IEventAsyncDispatcher
{
    private readonly ICommandHandlerAsyncFactory _commandHandlerFactory;
    private readonly IEventHandlerAsyncFactory _eventHandlerFactory;
    private readonly IQueryHandlerAsyncFactory _queryHandlerFactory;

    public MessageAsyncDispatcher(
      IQueryHandlerAsyncFactory queryHandlerFactory,
      ICommandHandlerAsyncFactory commandHandlerFactory,
      IEventHandlerAsyncFactory eventHandlerFactory)
    {
        ArgumentNullException.ThrowIfNull(eventHandlerFactory);
        ArgumentNullException.ThrowIfNull(commandHandlerFactory);
        ArgumentNullException.ThrowIfNull(eventHandlerFactory);
        _queryHandlerFactory = queryHandlerFactory;
        _commandHandlerFactory = commandHandlerFactory;
        _eventHandlerFactory = eventHandlerFactory;
    }

    public Task DispatchAsync<TCommand>(TCommand command) where TCommand : ICommand
    {
        return _commandHandlerFactory.Create<TCommand>().ExecuteAsync(command);
    }

    public Task DispatchEventAsync<T>(T @event) where T : class, IEvent
    {
        return Task.WhenAll((IEnumerable<Task>)_eventHandlerFactory.Create<T>().Select<IEventHandlerAsync<T>, Task>((Func<IEventHandlerAsync<T>, Task>)(eventHandlerAsync => eventHandlerAsync.HandleAsync(@event))).ToList<Task>());
    }

    public Task<TResult> DispatchAsync<TQuery, TResult>(TQuery query)
      where TQuery : IQuery<TResult>
      where TResult : IQueryResult
    {
        return _queryHandlerFactory.Create<TQuery, TResult>().ExecuteAsync(query);
    }
}
