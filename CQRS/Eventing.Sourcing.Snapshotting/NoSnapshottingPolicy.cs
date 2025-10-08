using CQRS.Domain;

namespace CQRS.Eventing.Sourcing.Snapshotting;

public class NoSnapshottingPolicy : ISnapshottingPolicy
{
    public bool ShouldCreateSnapshot(AggregateRoot aggregateRoot) => false;
}
