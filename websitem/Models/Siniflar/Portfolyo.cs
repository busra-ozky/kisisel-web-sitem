using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace websitem.Models.Siniflar
{
    public class Portfolyo
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Proje adı zorunludur.")]
        [StringLength(300)]
        [Display(Name = "Proje Adı")]
        public string ProjeAdi { get; set; }

        [Display(Name = "Proje Görseli")]
        public string Gorsel { get; set; }

        [StringLength(500)]
        [Display(Name = "Kısa Açıklama")]
        public string Aciklama { get; set; }

        [Display(Name = "Proje Linki")]
        public string Link { get; set; }

        [Display(Name = "Proje Dosyası")]
        public string ProjeDosyasi { get; set; }

        [StringLength(100)]
        public string Kategori { get; set; }
    }
}