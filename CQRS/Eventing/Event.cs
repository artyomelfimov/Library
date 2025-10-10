using CQRS.Common;

#nullable disable
namespace CQRS.Eventing;

[Serializable]
public abstract class Event : IEvent, IMessage
{
    private static readonly Version DefaultVersion = new(1, 0);

    protected Event()
      : this(Guid.NewGuid(), DateTime.Now)
    {
    }

    protected Event(Guid id, DateTime timeStamp)
      : this(id, timeStamp, Event.DefaultVersion)
    {
    }

    protected Event(Guid id, DateTime timeStamp, Version eventEventVersion)
    {
        Id = id;
        TimeStamp = timeStamp;
        EventVersion = eventEventVersion;
    }

    public Version EventVersion { get; }

    public Guid OperationId { get; set; }

    public string AccessToken { get; set; }

    public Guid Id { get; protected set; }

    public Principal Identity { get; set; }

    public Guid MessageChainId { get; set; }

    public DateTime TimeStamp { get; protected set; }

    public override string ToString()
    {
        return string.Format("[{0} ({1} {2:dd.MM.yyyy HH:mm:ss.fff}, {3} = {4}, {5} = {6})]", (object)this.GetType().FullName, (object)this.Id, (object)this.TimeStamp, (object)"MessageChainId", (object)this.MessageChainId, (object)"OperationId", (object)this.OperationId);
    }
}
