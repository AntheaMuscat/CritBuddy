using CritBuddy.Models.Domain;

namespace CritBuddy.Repositories
{
    public interface ICritiqueRepository
    {
        Critique Add(Critique critique);
        Critique? Get(Guid id, string userId);

        IEnumerable<Critique> GetAll(string userId);
    }
}
