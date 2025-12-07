using System.Collections.Generic;
using System.Threading.Tasks;
using DrawingStudio.Data;
using DrawingStudio.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DrawingStudio.Services
{
    public class ProfileService : IProfileService
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public ProfileService(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<Profile>> GetAllAsync()
        {
            using var db = _dbFactory.CreateDbContext();
            return await db.Profiles
                .Include(p => p.Boards)
                .ToListAsync();
        }

        public async Task<Profile?> GetByIdAsync(int id)
        {
            using var db = _dbFactory.CreateDbContext();
            return await db.Profiles
                .Include(p => p.Boards)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Profile> CreateAsync(Profile profile)
        {
            using var db = _dbFactory.CreateDbContext();
            db.Profiles.Add(profile);
            await db.SaveChangesAsync();
            return profile;
        }

        public async Task UpdateAsync(Profile profile)
        {
            using var db = _dbFactory.CreateDbContext();
            db.Profiles.Update(profile);
            await db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var db = _dbFactory.CreateDbContext();
            var profile = await db.Profiles.FindAsync(id);
            if (profile != null)
            {
                db.Profiles.Remove(profile);
                await db.SaveChangesAsync();
            }
        }
    }
}
