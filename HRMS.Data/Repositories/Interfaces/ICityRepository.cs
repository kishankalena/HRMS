using HRMS.Entities;

namespace HRMS.Data.Repositories.Interfaces
{
    public interface ICityRepository
    {
        Task<IEnumerable<City>> GetCities(int StateId);
    }
}
