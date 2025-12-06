using System.Collections.Generic;
using System.Threading.Tasks;
using DrawingStudio.Data.Models;

namespace DrawingStudio.Services
{
    public interface IProfileService
    {
        Task<List<Profile>> GetAllAsync();
        Task<Profile?> GetByIdAsync(int id);
        Task<Profile> CreateAsync(Profile profile);
        Task UpdateAsync(Profile profile);
        Task DeleteAsync(int id);
    }
}
