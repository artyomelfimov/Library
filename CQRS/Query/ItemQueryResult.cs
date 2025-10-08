namespace CQRS.Query;

[Serializable]
public class ItemQueryResult<TItem> : QueryResult where TItem : class
{
    public ItemQueryResult(TItem item)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));
    }

    public TItem Item { get; }
}
