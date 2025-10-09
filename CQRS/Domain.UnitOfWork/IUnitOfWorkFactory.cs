#nullable disable
using Domain;

namespace CQRS.Domain.UnitOfWork;

public interface IUnitOfWorkFactory
{
    IUnitOfWork CreateUnitOfWork(Guid commandId);
}
