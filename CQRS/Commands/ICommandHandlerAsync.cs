namespace CQRS.Commands;

public interface ICommandHandlerAsync<in TCommand> where TCommand : ICommand
{
    Task ExecuteAsync(TCommand command);
}
