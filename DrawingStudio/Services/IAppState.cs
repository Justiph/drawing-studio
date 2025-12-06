using DrawingStudio.Data.Models;

namespace DrawingStudio.Services
{
    public interface IAppState
    {
        Profile? CurrentProfile { get; set; }
        int? CurrentProfileId { get; }
        int? CurrentBoardId { get; set; }
    }
}
