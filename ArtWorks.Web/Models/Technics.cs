using System.ComponentModel.DataAnnotations;

namespace ArtWorks.Web.Models
{
    public class Technics
    {
        [Key]
        public int Id { get; set; }
        public int DisplayOrder { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
    }
}
