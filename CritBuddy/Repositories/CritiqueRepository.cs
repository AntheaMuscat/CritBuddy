using CritBuddy.Data;
using CritBuddy.Models.Domain;

namespace CritBuddy.Repositories
{
    public class CritiqueRepository : ICritiqueRepository
    {
        private readonly CritBuddyDbContext critBuddyDbContext;

        public CritiqueRepository(CritBuddyDbContext critBuddyDbContext)
        {
            this.critBuddyDbContext = critBuddyDbContext;
        }

        public Critique Add(Critique critique)
        {
            critBuddyDbContext.Critiques.Add(critique);
            critBuddyDbContext.SaveChanges();
            return critique;
        }

        public IEnumerable<Critique> GetAll(string userId)
        {
            return critBuddyDbContext.Critiques.Where(c => c.UserId == userId).ToList();
        }

        public Critique? Get(Guid id, string userId)
        {
            return critBuddyDbContext.Critiques.FirstOrDefault(c => c.Id == id && c.UserId == userId);
        }
    }
}
