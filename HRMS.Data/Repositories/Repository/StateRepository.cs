using Dapper;
using HRMS.Data.Connection;
using HRMS.Data.Repositories.Interfaces;
using HRMS.Data.StoredProcedures;
using HRMS.Entities;
using System.Data;

namespace HRMS.Data.Repositories.Repository
{
    public class StateRepository : IStateRepository
    {
        private readonly IDbConnectionFactory _factory;

        public StateRepository(IDbConnectionFactory factory) => _factory = factory;

        public async Task<IEnumerable<State>> GetStates()
        {
            IEnumerable<State> states = new List<State>();

            try
            {
                using var conn = _factory.CreateConnection();
                states = await conn.QueryAsync<State>(CommanSP.GetState, commandType: CommandType.StoredProcedure);
            }
            catch (Exception e)
            {}
            return states;
        }
    }
}
