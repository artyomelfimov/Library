namespace CQRS.Eventing.Serialization;

public interface IEventTypeResolver
{
    string EventNameFor(Type type);
    Type ResolveType(string eventName);
}
