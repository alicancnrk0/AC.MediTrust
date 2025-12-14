using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AC.MediTrust.Models.Entities
{
    [Table("ImageCategorys")]
    public class ImageCategory
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public virtual ICollection<GalleryImage> GalleryImages { get; set; } = new List<GalleryImage>();
    }
}
