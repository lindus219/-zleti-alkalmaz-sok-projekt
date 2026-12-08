using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Uzleti_alkalmazas_projekt.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public IdentityUser? User { get; set; }

        [Required]
        public int EbookId { get; set; }
        public Ebook? Ebook { get; set; }
    }
}