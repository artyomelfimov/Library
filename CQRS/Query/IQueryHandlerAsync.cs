namespace CQRS.Query;

public interface IQueryHandlerAsync<in TQuery, TResult>
  where TQuery : IQuery<TResult>
  where TResult : IQueryResult
{
    Task<TResult> ExecuteAsync(TQuery query);
}
