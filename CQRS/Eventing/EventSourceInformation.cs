namespace CQRS.Eventing;

public class EventSourceInformation
{
    public EventSourceInformation(Guid id, long initialVersion, long currentVersion)
    {
        Id = id;
        CurrentVersion = currentVersion;
        InitialVersion = initialVersion;
    }

    public long CurrentVersion { get; }

    public Guid Id { get; }

    public long InitialVersion { get; }
}
