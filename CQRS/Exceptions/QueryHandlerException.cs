using CQRS.Properties;
using CQRS.Query;

#nullable disable
namespace CQRS.Exceptions;

[Serializable]
public class QueryHandlerException : Exception
{
    public QueryHandlerException(string message, IQuery query, Exception innerException)
      : base(message, innerException)
    {
        Query = query;
    }

    public QueryHandlerException(string message, IQuery query)
      : this(message, query, (Exception)null)
    {
    }

    public QueryHandlerException(IQuery query)
      : this(query, (Exception)null)
    {
    }

    public QueryHandlerException(IQuery query, Exception innerException)
      : this(string.Format(Resources.StrFmtErrorOnQueryHandle, (object)query), query, innerException)
    {
    }

    public IQuery Query { get; }
}
