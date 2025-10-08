namespace CQRS.Commands;

public abstract class CommandHandler<TCommand> : ICommandHandler, ICommandHandler<TCommand> where TCommand : ICommand
{
    public abstract void Execute(TCommand command);

    public void Execute(ICommand command) => this.Execute((TCommand)command);
}
