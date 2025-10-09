using CQRS.Commands;
using CQRS.Eventing;
using CQRS.Exceptions;
using CQRS.Query;

#nullable disable
namespace CQRS.CQRS;

public class MessageDispatcher : ICommandDispatcher, IQueryDispatcher, IEventDispatcher
{
    private readonly ICommandHandlerFactory _commandHandlerFactory;
    private readonly IEventHandlerFactory _eventHandlerFactory;
    private readonly IQueryHandlerFactory _queryHandlerFactory;

    public MessageDispatcher(
      IQueryHandlerFactory queryHandlerFactory,
      ICommandHandlerFactory commandHandlerFactory,
      IEventHandlerFactory eventHandlerFactory)
    {
        ArgumentNullException.ThrowIfNull(eventHandlerFactory);
        ArgumentNullException.ThrowIfNull(commandHandlerFactory);
        ArgumentNullException.ThrowIfNull(queryHandlerFactory);
        _queryHandlerFactory = queryHandlerFactory;
        _commandHandlerFactory = commandHandlerFactory;
        _eventHandlerFactory = eventHandlerFactory;
    }

    public virtual void Dispatch<T>(T command) where T : class, ICommand
    {
        ArgumentNullException.ThrowIfNull(command);
        InnerDispatch(command);
    }

    public virtual TResult Dispatch<TQuery, TResult>(TQuery query)
      where TQuery : class, IQuery<TResult>
      where TResult : IQueryResult
    {
        ArgumentNullException.ThrowIfNull(query);
        return this.InnerDispatch<TQuery, TResult>(query);
    }

    public virtual void DispatchEvent<T>(T @event) where T : class, IEvent
    {
        ArgumentNullException.ThrowIfNull(@event);
        this.InnerDispatchEvent<T>(@event);
    }

    protected virtual TResult InnerDispatch<TQuery, TResult>(TQuery query)
      where TQuery : class, IQuery<TResult>
      where TResult : IQueryResult
    {
        ArgumentNullException.ThrowIfNull(query);
        try
        {
            return _queryHandlerFactory.Create<TQuery, TResult>().Execute(query);
        }
        catch (UnregisteredQueryHandlerException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new QueryHandlerException((IQuery)query, ex);
        }
    }

    protected virtual void InnerDispatch<T>(T command) where T : class, ICommand
    {
        ArgumentNullException.ThrowIfNull(command);
        try
        {
            _commandHandlerFactory.Create<T>().Execute(command);
        }
        catch (UnregisteredCommandHandlerException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new CommandHandlerException((ICommand)command, ex);
        }
    }

    protected virtual void InnerDispatchEvent<T>(T @event) where T : class, IEvent
    {
        ArgumentNullException.ThrowIfNull(@event);
        IReadOnlyCollection<IEventHandler<T>> eventHandlers = _eventHandlerFactory.Create<T>();
        var handlerExceptionList = new List<EventHandlerException>();
        foreach (IEventHandler<T> eventHandler in (IEnumerable<IEventHandler<T>>)eventHandlers)
        {
            try
            {
                eventHandler.Handle(@event);
            }
            catch (Exception ex)
            {
                handlerExceptionList.Add(new EventHandlerException((IEvent)@event, eventHandler.GetType(), ex));
            }
        }
        if (handlerExceptionList.Count != 0)
            throw new EventHandlingException((IEvent)@event, (IReadOnlyCollection<EventHandlerException>)handlerExceptionList);
    }
}
