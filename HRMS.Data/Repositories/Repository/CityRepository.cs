using Dapper;
using HRMS.Data.Connection;
using HRMS.Data.Repositories.Interfaces;
using HRMS.Data.StoredProcedures;
using HRMS.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace HRMS.Data.Repositories.Repository
{
    public class CityRepository : ICityRepository
    {
        private readonly IDbConnectionFactory _factory;

        public CityRepository(IDbConnectionFactory factory) => _factory = factory;

        public async Task<IEnumerable<City>> GetCities(int StateId)
        {
            IEnumerable<City> cities = new List<City>();

            try
            {
                using var conn = _factory.CreateConnection();
                cities = await conn.QueryAsync<City>(CommanSP.GetCity, new { StateId }, commandType: CommandType.StoredProcedure);
            }
            catch (Exception e)
            { }
            return cities;
        }
    }
}
