using HRMS.Data.Connection;
using System.Data;

namespace HRMS.Data.UnitOfWork
{
    internal class UnitOfWork : IUnitOfWork
    {
        private readonly IDbConnection _connection;
        private IDbTransaction? _transaction;

        public UnitOfWork(IDbConnectionFactory factory)
        {
            _connection = factory.CreateConnection();
            _connection.Open();
        }

        public IDbConnection Connection => _connection;
        public IDbTransaction? Transaction => _transaction;


        public void Begin()
        {

            try
            {
                _transaction?.Commit();
            }
            catch
            {
                _transaction?.Rollback();
                throw;
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }

        public void Rollback()
        {
            _transaction?.Rollback();
            _transaction?.Dispose();
            _transaction = null;
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _connection.Dispose();
        }

        public void Commit()
        {
            try
            {
                _transaction?.Commit();
            }
            catch
            {
                _transaction?.Rollback();
                throw;
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }
    }
}
