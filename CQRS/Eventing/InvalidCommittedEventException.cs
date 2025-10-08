using System.Runtime.Serialization;

namespace CQRS.Eventing;

[Serializable]
public class InvalidCommittedEventException : Exception
{
    public InvalidCommittedEventException()
    {
    }

    public InvalidCommittedEventException(string message)
      : base(message)
    {
    }

    public InvalidCommittedEventException(string message, Exception inner)
      : base(message, inner)
    {
    }

    protected InvalidCommittedEventException(SerializationInfo info, StreamingContext context)
      : base(info, context)
    {
    }
}
