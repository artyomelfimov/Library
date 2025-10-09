using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

#nullable disable
namespace CQRS.Eventing.Serialization;

public class JsonEventFormatter : IEventFormatter<JObject>
{
    private readonly JsonSerializer _serializer;
    private readonly IEventTypeResolver _typeResolver;

    public JsonEventFormatter(IEventTypeResolver typeResolver)
    {
        _typeResolver = typeResolver;
        _serializer = new JsonSerializer();
    }

    public object Deserialize(JObject obj, string eventName)
    {
        Type type = _typeResolver.ResolveType(eventName);
        return _serializer.Deserialize(((JToken)obj).CreateReader(), type);
    }

    public JObject Serialize(object theEvent, out string eventName)
    {
        eventName = _typeResolver.EventNameFor(theEvent.GetType());
        return JObject.FromObject(theEvent, _serializer);
    }
}
