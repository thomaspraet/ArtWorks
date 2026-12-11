using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArtWorks.Models
{
    public class Artist
    {
        public int Id { get; set; }
        public string? FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
        public string? BirthPlace { get; set; } = string.Empty;
        public int? BirthYear { get; set; }
    }
}
