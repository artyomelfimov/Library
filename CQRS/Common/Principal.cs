#nullable disable
namespace CQRS.Common;

[Serializable]
public class Principal
{
    public Principal(
      string name,
      string fullName,
      string address,
      string hostName,
      Guid? sessionId = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(address);
        Name = name;
        FullName = fullName;
        Address = address;
        HostName = hostName;
        SessionId = sessionId;
    }

    public string Address { get; }
    public string FullName { get; }
    public string HostName { get; }
    public string IdentityToken { get; internal set; }
    public string Name { get; }
    public Guid? SessionId { get; }

    public override string ToString()
    {
        return $"[Name = {Name} ({FullName}), HostName = {HostName} ({Address})]";
    }
}
