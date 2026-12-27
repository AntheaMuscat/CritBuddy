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
    }
}
