namespace CQRS.Commands;

public interface ICommandHandler
{
    void Execute(ICommand command);
}
