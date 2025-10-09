#nullable disable
using CQRS.Commands;

namespace CQRS.Exceptions;

[Serializable]
public class CommandHandlerException : Exception
{
    public CommandHandlerException(string message, ICommand command, Exception innerException)
      : base(message, innerException)
    {
        this.Command = command;
    }

    public CommandHandlerException(string message, ICommand command)
      : this(message, command, (Exception)null)
    {
    }

    public CommandHandlerException(ICommand command)
      : this(command, (Exception)null)
    {
    }

    public CommandHandlerException(ICommand command, Exception innerException)
      : this(string.Format(Resources.StrFmtErrorOnCommandHandle, (object)command), command, innerException)
    {
    }

    public ICommand Command { get; }
}
