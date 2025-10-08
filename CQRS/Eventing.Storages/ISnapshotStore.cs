using CQRS.Eventing.Sourcing.Snapshotting;

namespace CQRS.Eventing.Storages;

public interface ISnapshotStore
{
    Snapshot GetSnapshot(Guid eventSourceId, long maxVersion);

    void SaveSnapshot(Snapshot snapshot);
}
