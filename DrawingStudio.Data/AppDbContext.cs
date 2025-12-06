using DrawingStudio.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DrawingStudio.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Profile> Profiles { get; set; } = null!;
        public DbSet<DrawingBoard> Boards { get; set; } = null!;
        public DbSet<ShapeEntity> Shapes { get; set; } = null!;
        public DbSet<ShapeTemplate> Templates { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Enum -> string
            modelBuilder.Entity<Profile>()
                .Property(p => p.ThemeMode)
                .HasConversion<string>();

            modelBuilder.Entity<ShapeEntity>()
                .Property(s => s.Type)
                .HasConversion<string>();

            // Seeding 
            modelBuilder.Entity<Profile>().HasData(
                new Profile
                {
                    Id = 1,
                    Name = "Default Profile",
                    ThemeMode = ThemeMode.System,
                    DefaultBoardWidth = 800,
                    DefaultBoardHeight = 600,
                    DefaultBackground = "#FFFFFFFF",
                    DefaultStrokeColor = "#FF000000",
                    DefaultStrokeThickness = 2,
                    DefaultStrokeStyle = "Solid"
                }
            );

            modelBuilder.Entity<DrawingBoard>().HasData(
                new DrawingBoard
                {
                    Id = 1,
                    Name = "Sample Board",
                    Width = 800,
                    Height = 600,
                    Background = "#FFFFFFFF",
                    ProfileId = 1
                }
            );

            modelBuilder.Entity<ShapeTemplate>().HasData(
                new ShapeTemplate
                {
                    Id = 1,
                    Name = "Sample Rectangle Template"
                }
            );

            modelBuilder.Entity<ShapeEntity>().HasData(
                new ShapeEntity
                {
                    Id = 1,
                    Type = ShapeType.Rectangle,
                    X1 = 100,
                    Y1 = 100,
                    X2 = 300,
                    Y2 = 200,
                    StrokeColor = "#FF000000",
                    StrokeThickness = 2,
                    StrokeStyle = "Solid",
                    FillColor = "#FFE0E0E0",
                    TemplateId = 1,
                    BoardId = null 
                }
            );
        }
    }
}
