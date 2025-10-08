using CQRS.Domain;

namespace CQRS.Eventing.Sourcing.Snapshotting;

public class SimpleSnapshottingPolicy : ISnapshottingPolicy
{
    private const int DefaultSnapshotIntervalInEvents = 3;
    private readonly int _snapshotIntervalInEvents = 3;

    public SimpleSnapshottingPolicy()
    {
    }

    public SimpleSnapshottingPolicy(int snapshotIntervalInEvents)
    {
        _snapshotIntervalInEvents = snapshotIntervalInEvents;
    }

    public bool ShouldCreateSnapshot(AggregateRoot aggregateRoot)
    {
        for (long index = aggregateRoot.InitialVersion + 1L; index <= aggregateRoot.Version; ++index)
        {
            if (index % (long)_snapshotIntervalInEvents == 0L)
                return true;
        }
        return false;
    }
}
