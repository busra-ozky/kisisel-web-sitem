using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace websitem.Models.Siniflar
{
    public class Anasayfa
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(300)]
        [Display(Name = "Profil Başlığı")]
        public string ProfilYazisi { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "İsim")]
        public string Isim { get; set; }

        [StringLength(100)]
        [Display(Name = "Ünvan")]
        public string Unvan { get; set; }

        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; } // Uzun yazı olabilir, limit koymadık

        [StringLength(100)]
        [Display(Name = "İletişim Başlığı")]
        public string Iletisim { get; set; }

        [StringLength(11)]
        public string Telefon { get; set; }

        [StringLength(200)]
        public string Adres { get; set; }

        [StringLength(50)]
        [EmailAddress]
        public string Email { get; set; }

        public string Gorsel { get; set; }
    }
}