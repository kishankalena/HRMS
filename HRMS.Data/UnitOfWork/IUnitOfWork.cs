using System.Data;

namespace HRMS.Data.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IDbConnection Connection { get; }
        IDbTransaction? Transaction { get; }

        void Begin();
        void Commit();
        void Rollback();
    }
}
