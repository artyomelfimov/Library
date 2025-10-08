namespace CQRS.Commands;

public interface ICommandHandlerAsyncFactory
{
    ICommandHandlerAsync<TCommand> Create<TCommand>() where TCommand : ICommand;
}
