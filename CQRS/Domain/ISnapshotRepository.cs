using CQRS.Domain.Creators;
using CQRS.Eventing;
using CQRS.Eventing.Sourcing.Snapshotting;

namespace CQRS.Domain;

public interface ISnapshotRepository
{
    bool TryLoadFromSnapshot(
      Type aggregateRootType,
      Snapshot snapshot,
      CommittedEventStream committedEventStream,
      out AggregateRoot aggregateRoot);

    Snapshot TryTakeSnapshot(AggregateRoot aggregateRoot);
}
