using HRMS.Business.Interfaces;
using HRMS.Data.Repositories.Interfaces;
using HRMS.Entities;

namespace HRMS.Business.Repository
{
    public class CommanService : ICommanService
    {
        private readonly IStateRepository _stateRepository;
        private readonly ICityRepository _cityRepository;

        public CommanService(IStateRepository stateRepository, ICityRepository cityRepository)
        {
            _stateRepository = stateRepository;
            _cityRepository = cityRepository;
        }

        public async Task<IEnumerable<State>> GetState()
        {
            return await _stateRepository.GetStates();
        }

        public async Task<IEnumerable<City>> GetCity(int StateId)
        {
            return await _cityRepository.GetCities(StateId);
        }

    }
}
