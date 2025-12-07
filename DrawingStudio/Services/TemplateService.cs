using System.Collections.Generic;
using System.Threading.Tasks;
using DrawingStudio.Data;
using DrawingStudio.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DrawingStudio.Services
{
    public class TemplateService : ITemplateService
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public TemplateService(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<ShapeTemplate>> GetAllAsync()
        {
            using var db = _dbFactory.CreateDbContext();
            return await db.Templates
                .Include(t => t.Shapes)
                .ToListAsync();
        }

        public async Task<ShapeTemplate?> GetByIdAsync(int id)
        {
            using var db = _dbFactory.CreateDbContext();
            return await db.Templates
                .Include(t => t.Shapes)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<ShapeTemplate> CreateAsync(ShapeTemplate template)
        {
            using var db = _dbFactory.CreateDbContext();
            db.Templates.Add(template);
            await db.SaveChangesAsync();
            return template;
        }

        public async Task UpdateAsync(ShapeTemplate template)
        {
            using var db = _dbFactory.CreateDbContext();
            db.Templates.Update(template);
            await db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var db = _dbFactory.CreateDbContext();
            var template = await db.Templates.FindAsync(id);
            if (template != null)
            {
                db.Templates.Remove(template);
                await db.SaveChangesAsync();
            }
        }
    }
}
