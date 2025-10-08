namespace CQRS.Eventing.Sourcing;

[Serializable]
public class EventAppliedEventArgs : EventArgs
{
    public EventAppliedEventArgs(UncommittedEvent evnt) => Event = evnt;

    public UncommittedEvent Event { get; }
}
