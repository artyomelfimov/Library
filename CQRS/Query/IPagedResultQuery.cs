namespace CQRS.Query;

public interface IPagedResultQuery
{
    int MaxPageSize { get; }
    int PageNumber { get; }
}