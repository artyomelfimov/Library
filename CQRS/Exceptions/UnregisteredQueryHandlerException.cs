using CQRS.Properties;

#nullable disable
namespace CQRS.Exceptions;

public class UnregisteredQueryHandlerException : Exception
{
    public UnregisteredQueryHandlerException(Type requestedQueryType, Exception innerException = null)
      : base(string.Format(Resources.StrFmtErrorNoQueryHandlerRegistered, (object)requestedQueryType.Name), innerException)
    {
        QueryType = requestedQueryType;
    }

    public Type QueryType { get; }
}
