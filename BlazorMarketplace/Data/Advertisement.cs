using System.ComponentModel.DataAnnotations;

namespace BlazorMarketplace.Data
{
    public class Advertisement
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tytuł jest wymagany")]
        [StringLength(100, ErrorMessage = "Tytuł nie może być dłuższy niż 100 znaków")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Opis jest wymagany")]
        [StringLength(1000, ErrorMessage = "Opis nie może być dłuższy niż 1000 znaków")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Cena jest wymagana")]
        [Range(0.01, 999999.99, ErrorMessage = "Cena musi być większa od 0 i mniejsza niż 1 000 000")]
        public decimal Price { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
