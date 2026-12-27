using System.Data;
using System.Data.SqlClient;

namespace HRMS.Data.Connection
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
