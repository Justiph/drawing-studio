using System.Collections.Generic;
using System.Threading.Tasks;
using DrawingStudio.Data;
using DrawingStudio.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DrawingStudio.Services
{
    public class ProfileService : IProfileService
    {
        private readonly AppDbContext _dbContext;

        public ProfileService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Profile>> GetAllAsync()
        {
            return await _dbContext.Profiles
                .Include(p => p.Boards)
                .ToListAsync();
        }

        public async Task<Profile?> GetByIdAsync(int id)
        {
            return await _dbContext.Profiles
                .Include(p => p.Boards)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Profile> CreateAsync(Profile profile)
        {
            _dbContext.Profiles.Add(profile);
            await _dbContext.SaveChangesAsync();
            return profile;
        }

        public async Task UpdateAsync(Profile profile)
        {
            _dbContext.Profiles.Update(profile);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var profile = await _dbContext.Profiles.FindAsync(id);
            if (profile != null)
            {
                _dbContext.Profiles.Remove(profile);
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
