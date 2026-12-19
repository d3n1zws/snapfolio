namespace SnapFolio.Domain.Models
{
    public class Image : BaseEntity
    {
        public string ImageURL { get; set; } = null!;
        public Project Project { get; set; } = null!;
        public Guid ProjectId { get; set; }
    }
}
