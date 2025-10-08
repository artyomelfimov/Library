#nullable disable
namespace CQRS.Eventing.Sourcing.Snapshotting;

[Serializable]
public class Snapshot
{
    public Snapshot(Guid eventSourceId, long version, object payload)
      : this()
    {
        EventSourceId = eventSourceId;
        Version = version;
        Payload = payload;
    }

    protected Snapshot()
    {
    }

    public Guid EventSourceId { get; private set; }

    public object Payload { get; private set; }

    public long Version { get; private set; }
}
