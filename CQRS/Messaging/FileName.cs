using CQRS.Common;
using CQRS.Commands;
using CQRS.Eventing;
using CQRS.Properties;
using Core.Common;

#nullable disable
namespace CQRS.Messaging;

public class MessageFiller : IMessageFiller, IFiller
{
    private Principal _identity;
    public MessageFiller() => MessageChainId = Guid.NewGuid();
    public string AccessToken { get; set; }
    public Guid? OperationId { get; set; }
    public string IdentityToken
    {
        get => Identity.IdentityToken;
        set => Identity.IdentityToken = value;
    }

    public virtual void Fill(IMessage message)
    {
        ArgumentNullException.ThrowIfNull(message, nameof(message));
        message.MessageChainId = MessageChainId;
        message.Identity = Identity;
        if (!string.IsNullOrEmpty(AccessToken))
            message.AccessToken = AccessToken;
        if (!OperationId.HasValue || message is not IEvent @event)
            return;
        Guid guid = OperationId.Value;
        @event.OperationId = guid;
    }

    public virtual Task FillAsync(IMessage message)
    {
        ArgumentNullException.ThrowIfNull(message, nameof (message));
        Fill(message);
        return Task.CompletedTask;
    }

    public virtual void Initialize(IMessage sourceMessage)
    {
        ArgumentNullException.ThrowIfNull(sourceMessage, nameof(sourceMessage));
        Reset();
        Identity = sourceMessage.Identity;
        AccessToken = sourceMessage.AccessToken;
        MessageChainId = sourceMessage.MessageChainId;
        var nullable = sourceMessage switch
        {
            ICommand command => new Guid?(command.Id),
            IEvent @event => new Guid?(@event.OperationId),
            _ => OperationId,
        };
        OperationId = nullable;
    }

    public virtual void Reset()
    {
        MessageChainId = Guid.NewGuid();
        Identity = (Principal)null;
        OperationId = new Guid?();
    }

    public Principal Identity
    {
        get => _identity ??= MessageFiller.GetCurrentPrincipal();
        set => _identity = value;
    }

    public Guid MessageChainId { get; set; }

    private static Principal GetCurrentPrincipal()
    {
        string str = Resources.StrUnknownPrincipalName;
        string address = (string)null;
        string hostName = (string)null;
        try
        {
            str = AppInfo.AppName;
            address = MachineInfo.GetLocalIpAddress()?.ToString();
            hostName = MachineInfo.GetCurrentMachineName();
        }
        catch (Exception)
        {
        }
        return new Principal(str, str, address, hostName);
    }
}
