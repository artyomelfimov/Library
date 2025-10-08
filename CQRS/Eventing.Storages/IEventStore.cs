namespace CQRS.Eventing.Storages;

public interface IEventStore
{
    CommittedEventStream ReadFrom(Guid eventSourceId, long minVersion, long maxVersion);

    void Store(UncommittedEventStream eventStream);
}
