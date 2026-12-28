using HRMS.Business.Interfaces;
using HRMS.Data.Repositories.Interfaces;
using HRMS.Entities;

namespace HRMS.Business.Repository
{
    public class CommanService : ICommanService
    {
        private readonly IStateRepository _stateRepository;

        public CommanService(IStateRepository stateRepository)
        {
            _stateRepository = stateRepository;
        }

        public async Task<IEnumerable<State>> GetState()
        {
            return await _stateRepository.GetStates();
        }
    }
}
