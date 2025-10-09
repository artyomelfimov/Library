#nullable disable
namespace CQRS.Eventing.Serialization;

public class SimpleEventTypeResolver : IEventTypeResolver
{
    public string EventNameFor(Type type) => type.AssemblyQualifiedName;

    public Type ResolveType(string eventName) => Type.GetType(eventName, true, false);
}
