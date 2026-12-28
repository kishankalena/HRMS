using HRMS.Entities;

namespace HRMS.Data.Repositories.Interfaces
{
    public interface IStateRepository
    {
        Task<IEnumerable<State>> GetStates();
    }
}
