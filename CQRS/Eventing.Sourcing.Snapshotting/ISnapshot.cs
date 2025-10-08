namespace CQRS.Eventing.Sourcing.Snapshotting;

public interface ISnapshot
{
    Guid EventSourceId { get; }

    long EventSourceVersion { get; }
}
