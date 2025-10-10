using CQRS.Domain;
using CQRS.Eventing;
using CQRS.Eventing.Sourcing.Snapshotting;

#nullable disable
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
