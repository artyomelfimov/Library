namespace CQRS.Query;

[Serializable]
public class ItemsQueryResult<TItem> : QueryResult where TItem : class
{
    public ItemsQueryResult(IReadOnlyCollection<TItem> items)
    {
        Items = items ?? throw new ArgumentNullException(nameof(items));
    }

    public IReadOnlyCollection<TItem> Items { get; }
}
