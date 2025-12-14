using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AC.MediTrust.Models.Entities
{
    [Table("ImageGallerys")]
    public class GalleryImage
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        [ValidateNever]
        public string? ImageUrl { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        [Required]
        public Guid ImageCategoryId { get; set; }
        [ForeignKey(nameof(ImageCategoryId))]
        public ImageCategory? ImageCategory { get; set; }
    }
}
