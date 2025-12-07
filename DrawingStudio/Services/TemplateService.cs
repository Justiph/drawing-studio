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

            // Load template with shapes
            var template = await db.Templates
                .Include(t => t.Shapes)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (template != null)
            {
                // Delete all shapes belonging to this template first
                if (template.Shapes != null)
                {
                    db.Shapes.RemoveRange(template.Shapes);
                }

                // Then delete the template
                db.Templates.Remove(template);

                await db.SaveChangesAsync();
            }
        }

        public async Task DeleteShapeAsync(int shapeId)
        {
            using var db = _dbFactory.CreateDbContext();
            var shape = await db.Shapes.FindAsync(shapeId);
            if (shape != null)
            {
                db.Shapes.Remove(shape);
                await db.SaveChangesAsync();
            }
        }

    }
}
