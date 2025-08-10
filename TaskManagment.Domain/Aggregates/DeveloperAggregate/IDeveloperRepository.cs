using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagment.Domain.Aggregates.DeveloperAggregate
{
    public interface IDeveloperRepository
    {
        Task<Developer> CreateDeveloperAsync(Developer createDeveloper);
        Task DeleteDeveloperAsync(Developer deleteDepartment);
        Task EditDeveloperAsync(Developer newDeveloperValues);
        Task<List<Developer>> GetAllDevelopersAsync();
        Task<Developer> GetDeveloperByIdAsync(int developerId);
        Task<string?> AuthenticateAsync(string username, string password);
        Task<List<Developer>> GetDeveloperByIdAsync(List<int> developerId);
    }
}
