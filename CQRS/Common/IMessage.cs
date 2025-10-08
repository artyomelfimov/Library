namespace CQRS.Common;

public interface IMessage
{
    string AccessToken { get; set; }

    Guid Id { get; }

    Principal Identity { get; set; }

    Guid MessageChainId { get; set; }

    DateTime TimeStamp { get; }
}
