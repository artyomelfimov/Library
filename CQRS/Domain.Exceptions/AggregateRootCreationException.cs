using System.Runtime.Serialization;

namespace CQRS.Domain.Exceptions;

[Serializable]
public class AggregateRootCreationException : Exception
{
    public AggregateRootCreationException(string message)
      : base(message)
    {
    }

    public AggregateRootCreationException(string message, Exception inner)
      : base(message, inner)
    {
    }

    protected AggregateRootCreationException(SerializationInfo info, StreamingContext context)
      : base(info, context)
    {
    }
}
