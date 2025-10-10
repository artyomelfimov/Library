using System.Transactions;
using System.Reflection;
using CQRS.Properties;

#nullable disable
namespace CQRS.Eventing.Bus;

public class InProcessEventBus : IEventBus<IEvent>
{
    private readonly IEventHandlerFactory _eventHandlerFactory;
    private readonly bool _useTransactionScope;

    public InProcessEventBus(IEventHandlerFactory eventHandlerFactory, bool useTransactionScope = true)
    {
        ArgumentNullException.ThrowIfNull(eventHandlerFactory);
        _eventHandlerFactory = eventHandlerFactory;
        _useTransactionScope = useTransactionScope;
    }

    public void Publish(IEvent @event)
    {
        IReadOnlyCollection<IEventHandler> handlers = this._eventHandlerFactory.Create(@event);
        if (_useTransactionScope)
            InProcessEventBus.PublishToHandlersInTransaction(@event, (IEnumerable<IEventHandler>)handlers);
        else
            InProcessEventBus.PublishToHandlers(@event, (IEnumerable<IEventHandler>)handlers);
    }

    public void Publish(IEnumerable<IEvent> events)
    {
        foreach (IEvent @event in events)
            Publish(@event);
    }

    private static void PublishToHandlers(IEvent @event, IEnumerable<IEventHandler> handlers)
    {
        foreach (IEventHandler handler in handlers)
        {
            string name = "Handle";
            MethodInfo method = handler.GetType().GetMethod(name,
            [
        @event.GetType()
            ]);
            if (method == (MethodInfo)null)
                throw new InvalidOperationException(string.Format(Resources.StrFmtErrorEventHandlerHasNotHandleMethod, (object)handler.GetType(), (object)name, (object)@event));
            method.Invoke((object)handler,
            [
        (object) @event
            ]);
        }
    }

    private static void PublishToHandlersInTransaction(
      IEvent eventMessage,
      IEnumerable<IEventHandler> handlers)
    {
        using TransactionScope transactionScope = new TransactionScope();
        InProcessEventBus.PublishToHandlers(eventMessage, handlers);
        transactionScope.Complete();
    }
}
