using CQRS.Common;

#nullable disable
namespace CQRS.Eventing.Bus;

[Serializable]
public class PublishedEvent : IPublishedEvent<IEvent>, IPublishedEvent, IEvent, IMessage
{
    public PublishedEvent(IEvent @event)
    {
        ArgumentNullException.ThrowIfNull(@event);
        Id = @event.Id;
        TimeStamp = @event.TimeStamp;
        EventVersion = @event.EventVersion;
        OperationId = @event.OperationId;
        MessageChainId = @event.MessageChainId;
        Payload = @event;
        AccessToken = @event.AccessToken;
    }

    public Version EventVersion { get; }
    public Guid OperationId { get; set; }
    public string AccessToken { get; set; }
    public Guid Id { get; }
    public Principal Identity { get; set; }
    public Guid MessageChainId { get; set; }
    public DateTime TimeStamp { get; }
    object IPublishedEvent.Payload => (object)Payload;
    public IEvent Payload { get; }
}
