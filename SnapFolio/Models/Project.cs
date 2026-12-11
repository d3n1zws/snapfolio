using SnapFolio.Models.Enums;

namespace SnapFolio.Models
{
    public class Project : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Category { get; set; } = null!;
        public string MainImageURL { get; set; } = null!;
        public DateOnly Date { get; set; }
        public ProjectType ProjectType { get; set; }
        public int MyProperty { get; set; }
        public List<Image> Images { get; set; } = new List<Image>();
    }
}
