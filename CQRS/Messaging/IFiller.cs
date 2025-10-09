using CQRS.Common;

namespace CQRS.Messaging;

public interface IFiller
{
    Task FillAsync(IMessage message);
    void Initialize(IMessage sourceMessage);
    void Reset();
}
