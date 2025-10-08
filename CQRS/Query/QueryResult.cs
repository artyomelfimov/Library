using CQRS.Common;

#nullable disable
namespace CQRS.Query;

[Serializable]
public abstract class QueryResult : IQueryResult, IMessage
{
    protected QueryResult()
      : this(Guid.NewGuid())
    {
    }

    protected QueryResult(Guid id)
    {
        Id = id;
        TimeStamp = DateTime.Now;
    }

    public string AccessToken { get; set; }
    public Guid Id { get; }
    public Principal Identity { get; set; }
    public Guid MessageChainId { get; set; }
    public DateTime TimeStamp { get; }
}
