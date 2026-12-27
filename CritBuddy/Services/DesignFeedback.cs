namespace CritBuddy.Services
{
    // The answer we ask Codex to return as JSON
    public class DesignFeedback
    {
        public bool ImageVisible { get; set; }
        public string ContrastComment { get; set; } = "";
        public string ContrastFix { get; set; } = "";
        public string HierarchyComment { get; set; } = "";
        public string HierarchyFix { get; set; } = "";
        public string LayoutComment { get; set; } = "";
        public string LayoutFix { get; set; } = "";
    }
}
