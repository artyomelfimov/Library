namespace CQRS.Query;

[Serializable]
public class NullableItemQueryResult<TItem> : QueryResult where TItem : class
{
    public NullableItemQueryResult(TItem item) => Item = item;

    public TItem Item { get; }
}
