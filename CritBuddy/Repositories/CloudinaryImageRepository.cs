using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace CritBuddy.Repositories
{
    public class CloudinaryImageRepository : IImageRepository
    {
        private readonly IConfiguration configuration;
        private readonly ILogger<CloudinaryImageRepository> logger;

        public CloudinaryImageRepository(IConfiguration configuration, ILogger<CloudinaryImageRepository> logger)
        {
            this.configuration = configuration;
            this.logger = logger;
        }

        public string GetUrl(string publicId, string transformation)
        {
            var cloudName = configuration.GetSection("Cloudinary")["CloudName"];
            return $"https://res.cloudinary.com/{cloudName}/image/upload/{transformation}/v1/{publicId}";
        }

        public string? Upload(IFormFile file)
        {
            try
            {
                var account = new Account(
                    configuration.GetSection("Cloudinary")["CloudName"],
                    configuration.GetSection("Cloudinary")["ApiKey"],
                    configuration.GetSection("Cloudinary")["ApiSecret"]);
                var client = new Cloudinary(account);

                using var stream = file.OpenReadStream();
                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(file.FileName, stream),
                    Folder = "critbuddy"
                };
                var uploadResult = client.Upload(uploadParams);

                if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                    return uploadResult.PublicId;

                logger.LogError("Cloudinary upload failed: {Error}", uploadResult.Error?.Message);
                return null;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Cloudinary could not be reached");
                return null;
            }
        }
    }
}