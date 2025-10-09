using CQRS.Common;

namespace CQRS.Messaging;

public interface IMessageFiller : IFiller
{
    Principal Identity { get; set; }
    Guid MessageChainId { get; set; }
    void Fill(IMessage message);
}
