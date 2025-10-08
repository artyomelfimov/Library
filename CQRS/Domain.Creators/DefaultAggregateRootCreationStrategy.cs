using CQRS.Domain.Exceptions;
using System.Reflection;

#nullable disable
namespace CQRS.Domain.Creators;

public class DefaultAggregateRootCreationStrategy : AggregateRootCreationStrategy
{
    protected override AggregateRoot CreateAggregateRootFromType(Type aggregateRootType)
    {
        BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        ConstructorInfo constructor = aggregateRootType.GetConstructor(bindingAttr, (Binder)null, Type.EmptyTypes, (ParameterModifier[])null);
        return !(constructor == (ConstructorInfo)null) ? (AggregateRoot)constructor.Invoke((object[])null) : throw new AggregateRootCreationException($"No constructor found on aggregate root type {aggregateRootType.AssemblyQualifiedName} that accepts no parameters.");
    }
}