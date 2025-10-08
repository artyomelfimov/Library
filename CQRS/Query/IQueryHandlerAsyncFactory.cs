namespace CQRS.Query;

public interface IQueryHandlerAsyncFactory
{
    IQueryHandlerAsync<TQuery, TResult> Create<TQuery, TResult>()
      where TQuery : IQuery<TResult>
      where TResult : IQueryResult;
}
