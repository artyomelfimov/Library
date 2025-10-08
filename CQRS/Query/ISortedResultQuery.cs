namespace CQRS.Query;

public interface ISortedResultQuery
{
    bool SortingDesc { get; }
    string SortingKey { get; }
}
