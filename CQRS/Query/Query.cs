using CQRS.Common;

#nullable disable
namespace CQRS.Query;

[Serializable]
public abstract class Query<TQuery, TResult> :
  IQuery<TQuery, TResult>,
  IQuery<TResult>,
  IQuery,
  IMessage
  where TResult : IQueryResult
{
    protected Query()
      : this(Guid.NewGuid())
    {
    }

    protected Query(Guid id)
    {
        this.Id = id;
        this.TimeStamp = DateTime.Now;
    }

    public string AccessToken { get; set; }
    public Guid Id { get; }
    public Principal Identity { get; set; }
    public Guid MessageChainId { get; set; }
    public DateTime TimeStamp { get; }

    public override string ToString()
    {
        return string.Format("[{0} ({1} {2:dd.MM.yyyy HH:mm:ss.fff}, {3} = {4}, {5} = {6})]", (object)this.GetType().FullName, (object)this.Id, (object)this.TimeStamp, (object)"MessageChainId", (object)this.MessageChainId, (object)"Identity", (object)this.Identity);
    }
}
