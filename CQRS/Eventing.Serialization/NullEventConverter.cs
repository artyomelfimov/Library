using Newtonsoft.Json.Linq;

namespace CQRS.Eventing.Serialization;

public class NullEventConverter : IEventConverter
{
    public void Upgrade(StoredEvent<JObject> theEvent)
    {
    }
}
