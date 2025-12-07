using System.Collections.Generic;
using System.Threading.Tasks;
using DrawingStudio.Data.Models;

namespace DrawingStudio.Services
{
    public interface IBoardService
    {
        Task<List<DrawingBoard>> GetByProfileAsync(int profileId);
        Task<DrawingBoard?> GetByIdAsync(int id);
        Task<DrawingBoard> CreateAsync(DrawingBoard board);
        Task UpdateAsync(DrawingBoard board);
        Task DeleteAsync(int id);

        Task SaveShapesAsync(int boardId, IEnumerable<ShapeEntity> shapes);
    }
}
