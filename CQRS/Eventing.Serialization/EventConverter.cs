using Newtonsoft.Json.Linq;

#nullable disable
namespace CQRS.Eventing.Serialization;

public class EventConverter : IEventConverter
{
    private readonly Dictionary<string, IEventConverter> _converters;
    private readonly IEventTypeResolver _typeResolver;

    public EventConverter(IEventTypeResolver typeResolver)
    {
        _converters = [];
        _typeResolver = typeResolver;
    }

    public void AddConverter(Type eventType, IEventConverter converter)
    {
        AddConverter(_typeResolver.EventNameFor(eventType), converter);
    }

    public void AddConverter(string eventName, IEventConverter converter)
    {
        ThrowIfNameExists(eventName);
        _converters.Add(eventName, converter);
    }

    public void Upgrade(StoredEvent<JObject> theEvent)
    {
        IEventConverter eventConverter;
        if (!_converters.TryGetValue(theEvent.EventName, out eventConverter))
            return;
        eventConverter.Upgrade(theEvent);
    }

    private void ThrowIfNameExists(string eventName)
    {
        if (_converters.ContainsKey(eventName))
            throw new ArgumentException($"There is already a converter for event '{eventName}'.", nameof(eventName));
    }
}
