namespace CQRS.Query;

public interface IQueryAsyncDispatcher
{
    Task<TResult> DispatchAsync<TQuery, TResult>(TQuery query)
      where TQuery : IQuery<TResult>
      where TResult : IQueryResult;
}
