namespace CritBuddy.Repositories
{
    public interface IImageRepository
    {
        string? Upload(IFormFile file);
        string GetUrl(string publicId, string transformation);
    }
}