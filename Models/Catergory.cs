using System.ComponentModel.DataAnnotations;

namespace Uzleti_alkalmazas_projekt.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A kategória neve kötelező!")]
        [StringLength(50)]
        [Display(Name = "Kategória neve")]
        public string Name { get; set; } = string.Empty;

        public ICollection<Ebook> Ebooks { get; set; } = new List<Ebook>();
    }
}