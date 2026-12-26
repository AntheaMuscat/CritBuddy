namespace CritBuddy.Models.Domain
{
    public class Critique
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public string DesignName { get; set; }
        public string ImagePublicId { get; set; }
        public DateTime CreatedDate { get; set; }

        public string ContrastComment { get; set; }
        public string ContrastFix { get; set; }
        public string HierarchyComment { get; set; }
        public string HierarchyFix { get; set; }
        public string LayoutComment { get; set; }
        public string LayoutFix { get; set; }
    }
}