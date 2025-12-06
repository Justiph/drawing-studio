using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DrawingStudio.Data;
using DrawingStudio.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DrawingStudio.Services
{
    public class BoardService : IBoardService
    {
        private readonly AppDbContext _dbContext;

        public BoardService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<DrawingBoard>> GetByProfileAsync(int profileId)
        {
            return await _dbContext.Boards
                .Where(b => b.ProfileId == profileId)
                .Include(b => b.Shapes)
                .ToListAsync();
        }

        public async Task<DrawingBoard?> GetByIdAsync(int id)
        {
            return await _dbContext.Boards
                .Include(b => b.Shapes)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<DrawingBoard> CreateAsync(DrawingBoard board)
        {
            _dbContext.Boards.Add(board);
            await _dbContext.SaveChangesAsync();
            return board;
        }

        public async Task UpdateAsync(DrawingBoard board)
        {
            _dbContext.Boards.Update(board);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var board = await _dbContext.Boards.FindAsync(id);
            if (board != null)
            {
                _dbContext.Boards.Remove(board);
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
