namespace Domain;

public interface IUnitOfWorkFactory
{
    IUnitOfWork Create(UnitOfWorkType unitOfWorkType = UnitOfWorkType.Session);
}
