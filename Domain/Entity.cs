#nullable disable
namespace Domain;

public abstract class Entity
{
    public virtual Guid Id { get; protected set; }
    public Entity() => Id = Guid.NewGuid();
    public Entity(Guid id) => Id = id;
    public static bool operator ==(Entity left, Entity right)
    {
        return object.Equals((object)left, (object)right);
    }
    public static bool operator !=(Entity left, Entity right)
    {
        return !object.Equals((object)left, (object)right);
    }
    public override bool Equals(object obj)
    {
        if (obj == null)
            return false;
        if ((object)this == obj)
            return true;
        return !(obj.GetType() != GetType()) && Equals((Entity)obj);
    }
    public override int GetHashCode() => Id.GetHashCode();
    protected bool Equals(Entity other) => Id == other.Id;
}
