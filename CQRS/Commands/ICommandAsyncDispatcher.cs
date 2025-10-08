namespace CQRS.Commands;

public interface ICommandAsyncDispatcher
{
    Task DispatchAsync<TCommand>(TCommand command) where TCommand : ICommand;
}
