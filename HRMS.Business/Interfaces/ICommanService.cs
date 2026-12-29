using HRMS.Business.DTOs;
using HRMS.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRMS.Business.Interfaces
{
    public interface ICommanService
    {
        Task<IEnumerable<State>> GetState();

        Task<IEnumerable<City>> GetCity(int StateId);
    }
}
