using CQRS.Common;

namespace CQRS.Query;

public interface IQuery<TQuery, out TResult> : IQuery<TResult>, IQuery, IMessage where TResult : IQueryResult
{
}
