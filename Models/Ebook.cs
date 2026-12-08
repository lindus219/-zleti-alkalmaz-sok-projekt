using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Uzleti_alkalmazas_projekt.Models
{
    public class Ebook
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A könyv címe kötelező!")]
        [StringLength(150)]
        [Display(Name = "Cím")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "A szerző megadása kötelező!")]
        [StringLength(100)]
        [Display(Name = "Szerző")]
        public string Author { get; set; } = string.Empty;

        [Display(Name = "Leírás")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Az ár megadása kötelező!")]
        [Range(0, 100000, ErrorMessage = "Az ár 0 és 100 000 Ft között lehet.")]
        [Column(TypeName = "decimal(10, 2)")]
        [Display(Name = "Ár (Ft)")]
        public decimal Price { get; set; }

        [Display(Name = "Oldalszám")]
        public int PageCount { get; set; }

        [Display(Name = "Borítókép URL")]
        public string? CoverImageUrl { get; set; }

        [Display(Name = "PDF fájlnév")]
        public string? PdfFileName { get; set; }

        [Required]
        [Display(Name = "Kategória")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}