namespace Domain;

public interface IUnitOfWork : IDisposable
{
    void Rollback();
    void Commit();
}