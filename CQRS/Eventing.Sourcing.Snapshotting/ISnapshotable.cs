namespace CQRS.Eventing.Sourcing.Snapshotting;

public interface ISnapshotable<TSnapshot>
{
    TSnapshot CreateSnapshot();

    void RestoreFromSnapshot(TSnapshot snapshot);
}
