using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArtWorks.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Afmeting in mm, LxB(xH)")]
        [Required]
        public string Dimensions { get; set; } = string.Empty;

        [ValidateNever]
        public Technic? Technic { get; set; }
        [Display(Name = "Techniek")]
        public int TechnicId { get; set; }

        [ValidateNever]
        public Artist? Artist { get; set; }
        [Display(Name = "Kunstenaar")]
        public int ArtistId { get; set; }

        [ValidateNever]
        [Required]
        public string? ImageUrl { get; set; } = string.Empty;
    }
}
