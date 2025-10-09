using CQRS.Properties;

#nullable disable
namespace CQRS.Exceptions;

public class UnregisteredCommandHandlerException : Exception
{
    public UnregisteredCommandHandlerException(Type requestedCommandType, Exception innerException = null)
      : base(string.Format(Resources.StrFmtErrorNoCommandHandlerRegistered, (object)requestedCommandType.Name), innerException)
    {
        CommandType = requestedCommandType;
    }

    public Type CommandType { get; }
}
