namespace CQRS.Query;

public interface IQueryHandlerFactory
{
    IQueryHandler<TQuery, TResult> Create<TQuery, TResult>()
      where TQuery : IQuery<TResult>
      where TResult : IQueryResult;
}
