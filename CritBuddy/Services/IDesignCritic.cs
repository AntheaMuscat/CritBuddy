namespace CritBuddy.Services
{
    public interface IDesignCritic
    {
        // Returns the feedback, or null when the AI is unavailable
        Task<DesignFeedback?> CritiqueAsync(IFormFile image);
    }
}
