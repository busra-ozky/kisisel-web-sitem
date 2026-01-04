using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace websitem.Models.Siniflar
{
    public class Blog
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Blog başlığı zorunludur.")]
        [StringLength(150, ErrorMessage = "Başlık çok uzun.")]
        [Display(Name = "Blog Başlığı")]
        public string Baslik { get; set; }

        [Display(Name = "İçerik")]
        // CKEditor kullanacağımız için HTML kodları uzun olabilir, limit koymuyoruz
        public string Icerik { get; set; }

        [Display(Name = "Tarih")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}", ApplyFormatInEditMode = true)]
        public DateTime Tarih { get; set; }

        [Display(Name = "Kapak Görseli")]
        public string Gorsel { get; set; }

        [StringLength(50)]
        public string Kategori { get; set; }

        public virtual ICollection<Yorumlar> Yorumlars { get; set; }
    }
}