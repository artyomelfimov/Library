namespace CQRS.Commands;

public interface ICommandBus
{
    void Send(ICommand command);
}
