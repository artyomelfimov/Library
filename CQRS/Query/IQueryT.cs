using CQRS.Common;

namespace CQRS.Query;

public interface IQuery<out TResult> : IQuery, IMessage where TResult : IQueryResult
{
}
