using Newtonsoft.Json.Linq;

#nullable disable
namespace CQRS.Eventing.Serialization;

public interface IEventConverter
{
    void Upgrade(StoredEvent<JObject> theEvent);
}
