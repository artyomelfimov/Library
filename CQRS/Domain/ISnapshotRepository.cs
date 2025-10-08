using CQRS.Domain.Creators;
using CQRS.Eventing;

namespace CQRS.Domain;

public interface ISnapshotRepository
{
    bool TryLoadFromSnapshot(
      Type aggregateRootType,
      Snapshot snapshot,
      CommittedEventStream committedEventStream,
      out AggregateRootCreationStrategy aggregateRoot);

    Snapshot TryTakeSnapshot(AggregateRootCreationStrategy aggregateRoot);
}
