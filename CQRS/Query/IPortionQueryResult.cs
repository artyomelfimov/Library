using CQRS.Common;

namespace CQRS.Query;

public interface IPortionQueryResult<out TResult> : IQueryResult, IMessage where TResult : class
{
    IReadOnlyCollection<TResult> Items { get; }
    int TotalCount { get; }
}
