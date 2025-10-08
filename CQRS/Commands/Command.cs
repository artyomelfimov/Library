using CQRS.Common;

namespace CQRS.Commands;

[Serializable]
public abstract class Command : ICommand, IMessage
{
    protected Command()
    {
        this.Id = Guid.NewGuid();
        this.TimeStamp = DateTime.Now;
    }

    public long? KnownVersion { get; }

    public string AccessToken { get; set; }

    public Guid Id { get; }

    public Principal Identity { get; set; }

    public Guid MessageChainId { get; set; }

    public DateTime TimeStamp { get; set; }

    public override string ToString()
    {
        return string.Format("[{0} ({1} {2:dd.MM.yyyy HH:mm:ss.fff}, {3} = {4}, {5} = {6})]", (object)this.GetType().FullName, (object)this.Id, (object)this.TimeStamp, (object)"MessageChainId", (object)this.MessageChainId, (object)"Identity", (object)this.Identity);
    }
}
