using CQRS.Domain;

namespace CQRS.Eventing.Sourcing.Snapshotting;

public interface ISnapshottingPolicy
{
    bool ShouldCreateSnapshot(AggregateRoot aggregateRoot);
}
