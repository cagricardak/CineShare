using System.ComponentModel.DataAnnotations;

namespace CineShare.Models
{
    public class Film
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Film Adı")]
        public string Ad { get; set; }

        [Display(Name = "Film Türü")]
        public string Tur { get; set; }

        [Display(Name = "Kısa Açıklama")]
        public string Aciklama { get; set; }

        [Display(Name = "Öneren Kişi")]
        public string Kullanici { get; set; }
    }

}
