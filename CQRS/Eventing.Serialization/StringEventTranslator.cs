using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;

namespace CQRS.Eventing.Serialization;

public class StringEventTranslator : IEventTranslator<string>
{
    public StoredEvent<JObject> TranslateToCommon(StoredEvent<string> obj)
    {
        return obj.Clone<JObject>(JObject.Parse(obj.Data));
    }

    public StoredEvent<string> TranslateToRaw(StoredEvent<JObject> obj)
    {
        return obj.Clone<string>(((JToken)obj.Data).ToString((Formatting)0,
        [(JsonConverter) new IsoDateTimeConverter()]));
    }
}
