namespace SnapFolio.Models
{
    public class Image : BaseEntity
    {
        public string ImageURL { get; set; } = null!;
        public Project MyProperty { get; set; } = null!;
        public Guid ProjectId { get; set; }
    }
}
