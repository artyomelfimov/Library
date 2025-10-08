namespace CQRS.Commands;

public interface ICommandHandlerFactory
{
    ICommandHandler<TCommand> Create<TCommand>() where TCommand : class, ICommand;
}
