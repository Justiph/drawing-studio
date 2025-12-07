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
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public BoardService(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<DrawingBoard>> GetByProfileAsync(int profileId)
        {
            using var db = _dbFactory.CreateDbContext();
            return await db.Boards
                .Where(b => b.ProfileId == profileId)
                .Include(b => b.Shapes)
                .ToListAsync();
        }

        public async Task<DrawingBoard?> GetByIdAsync(int id)
        {
            using var db = _dbFactory.CreateDbContext();
            return await db.Boards
                .Include(b => b.Shapes)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<DrawingBoard> CreateAsync(DrawingBoard board)
        {
            using var db = _dbFactory.CreateDbContext();
            db.Boards.Add(board);
            await db.SaveChangesAsync();
            return board;
        }

        public async Task UpdateAsync(DrawingBoard board)
        {
            using var db = _dbFactory.CreateDbContext();
            db.Boards.Update(board);
            await db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var db = _dbFactory.CreateDbContext();
            var board = await db.Boards.FindAsync(id);
            if (board != null)
            {
                db.Boards.Remove(board);
                await db.SaveChangesAsync();
            }
        }
    }
}
