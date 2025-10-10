using Domain;

#nullable disable
namespace CQRS.Domain.UnitOfWork;

public interface IUnitOfWorkFactory
{
    IUnitOfWork CreateUnitOfWork(Guid commandId);
}
