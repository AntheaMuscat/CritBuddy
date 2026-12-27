namespace CritBuddy.Repositories
{
    public interface IImageRepository
    {
        string? Upload(IFormFile file);
    }
}