namespace CQRS.Query;

public interface IQueryDispatcher
{
    TResult Dispatch<TQuery, TResult>(TQuery query)
      where TQuery : class, IQuery<TResult>
      where TResult : IQueryResult;
}
