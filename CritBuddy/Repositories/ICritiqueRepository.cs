using CritBuddy.Models.Domain;

namespace CritBuddy.Repositories
{
    public interface ICritiqueRepository
    {
        Critique Add(Critique critique);
    }
}
