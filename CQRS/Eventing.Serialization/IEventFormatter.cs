namespace CQRS.Eventing.Serialization;

public interface IEventFormatter<T>
{
    object Deserialize(T obj, string eventName);
    T Serialize(object theEvent, out string eventName);
}
