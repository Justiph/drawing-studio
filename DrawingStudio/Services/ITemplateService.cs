using System.Collections.Generic;
using System.Threading.Tasks;
using DrawingStudio.Data.Models;

namespace DrawingStudio.Services
{
    public interface ITemplateService
    {
        Task<List<ShapeTemplate>> GetAllAsync();
        Task<ShapeTemplate?> GetByIdAsync(int id);
        Task<ShapeTemplate> CreateAsync(ShapeTemplate template);
        Task UpdateAsync(ShapeTemplate template);
        Task DeleteAsync(int id);
        Task DeleteShapeAsync(int shapeId);
    }
}
