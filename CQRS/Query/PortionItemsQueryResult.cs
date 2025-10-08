using CQRS.Common;

namespace CQRS.Query;

[Serializable]
public class PortionItemsQueryResult<TItem> :
  QueryResult,
  IPortionQueryResult<TItem>,
  IQueryResult,
  IMessage
  where TItem : class
{
    public PortionItemsQueryResult(IReadOnlyCollection<TItem> items, int totalCount)
    {
        Items = items ?? throw new ArgumentNullException(nameof(items));
        TotalCount = totalCount;
    }

    public IReadOnlyCollection<TItem> Items { get; }

    public int TotalCount { get; }
}
