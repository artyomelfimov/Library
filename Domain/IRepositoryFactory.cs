namespace Domain;

public interface IRepositoryFactory
{
    IRepository<TEntity> Create<TEntity>() where TEntity : Entity;
}