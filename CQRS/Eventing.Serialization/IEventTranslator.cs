using Newtonsoft.Json.Linq;

#nullable disable
namespace CQRS.Eventing.Serialization;

public interface IEventTranslator<T>
{
    StoredEvent<JObject> TranslateToCommon(StoredEvent<T> obj);
    StoredEvent<T> TranslateToRaw(StoredEvent<JObject> obj);
}
