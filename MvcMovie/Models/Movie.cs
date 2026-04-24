using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcMovie.Models
{
    public class Movie
    {
        [Key] // Pove bazi, da je to primarni ključ
        public int Id { get; set; }

        [StringLength(60, MinimumLength = 3)]
        [Required(ErrorMessage = "Naslov je obvezen")]
        [Display(Name = "Naslov filma")]
        public string? Title { get; set; }

        [Display(Name = "Datum izida")]
        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }

        [StringLength(30)]
        [Display(Name = "Žanr")]
        public string? Genre { get; set; }

        [Range(1, 100)]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Cena")]
        public decimal Price { get; set; }

        [StringLength(5)]
        [Display(Name = "Ocena")]
        public string? Rating { get; set; }
    }
}