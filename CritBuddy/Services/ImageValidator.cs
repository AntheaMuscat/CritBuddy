namespace CritBuddy.Services
{
    public static class ImageValidator
    {
        private const long MaxBytes = 5 * 1024 * 1024; // 5 MB

        private static readonly byte[] JpegStart = { 0xFF, 0xD8, 0xFF };
        private static readonly byte[] PngStart = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

        // Returns an error message, or null when the image is valid
        public static string? Validate(IFormFile? image)
        {
            if (image == null || image.Length == 0)
                return "Please choose an image to upload.";

            if (image.Length > MaxBytes)
                return "The image is too large. The maximum size is 5 MB.";

            // Check the first bytes, because a file can be renamed to .jpg
            var start = new byte[8];
            using var stream = image.OpenReadStream();
            stream.ReadAtLeast(start, start.Length, throwOnEndOfStream: false);

            if (!start.AsSpan().StartsWith(JpegStart) && !start.AsSpan().StartsWith(PngStart))
                return "Unsupported file type. Please upload a JPG or PNG image.";

            return null;
        }
    }
}