using System.Collections.Generic;
using System.Threading.Tasks;
using DrawingStudio.Data;
using DrawingStudio.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DrawingStudio.Services
{
    public class TemplateService : ITemplateService
    {
        private readonly AppDbContext _dbContext;

        public TemplateService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<ShapeTemplate>> GetAllAsync()
        {
            return await _dbContext.Templates
                .Include(t => t.Shapes)
                .ToListAsync();
        }

        public async Task<ShapeTemplate?> GetByIdAsync(int id)
        {
            return await _dbContext.Templates
                .Include(t => t.Shapes)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<ShapeTemplate> CreateAsync(ShapeTemplate template)
        {
            _dbContext.Templates.Add(template);
            await _dbContext.SaveChangesAsync();
            return template;
        }

        public async Task UpdateAsync(ShapeTemplate template)
        {
            _dbContext.Templates.Update(template);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var template = await _dbContext.Templates.FindAsync(id);
            if (template != null)
            {
                _dbContext.Templates.Remove(template);
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
