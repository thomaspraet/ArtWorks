using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArtWorks.Models
{
    public class Artist
    {
        public int Id { get; set; }
        [Display(Name = "Voornaam")]
        public string? FirstName { get; set; } = string.Empty;
        [Required]
        [Display(Name = "Achternaam")]
        public string LastName { get; set; } = string.Empty;
        [Display(Name = "Geboorteplaats")]
        public string? BirthPlace { get; set; } = string.Empty;
        [Display(Name = "Geboortejaar, 0 voor onbekend")]
        public int? BirthYear { get; set; }
    }
}
