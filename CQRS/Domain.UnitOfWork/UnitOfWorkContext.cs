using CQRS.Domain.UnitOfWork;
using Domain;
using System;

#nullable disable
namespace CQRS.Domain.UnitOfWork;

public static class UnitOfWorkContext
{
    [ThreadStatic]
    private static IUnitOfWork _threadInstance;

    public static IUnitOfWork Current => UnitOfWorkContext._threadInstance;

    public static void Bind(IUnitOfWork unitOfWork) => UnitOfWorkContext._threadInstance = unitOfWork;

    public static void Unbind() => UnitOfWorkContext._threadInstance = (IUnitOfWork)null;
}
