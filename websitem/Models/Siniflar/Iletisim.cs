using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace websitem.Models.Siniflar
{
    public class Iletisim
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Ad Soyad alanı gereklidir.")]
        [StringLength(100, ErrorMessage = "En fazla 100 karakter girebilirsiniz.")]
        public string AdSoyad { get; set; }

        [Required(ErrorMessage = "Mail alanı gereklidir.")]
        [StringLength(50)]
        [EmailAddress(ErrorMessage = "Geçerli bir mail adresi giriniz.")] // Mail formatı kontrolü
        public string Mail { get; set; }

        [Required(ErrorMessage = "Konu alanı gereklidir.")]
        [StringLength(200)]
        public string Konu { get; set; }

        [Required(ErrorMessage = "Mesaj alanı gereklidir.")]
        [StringLength(1000, ErrorMessage = "Mesajınız çok uzun.")]
        public string Mesaj { get; set; }

        public DateTime Tarih { get; set; }
        public bool Okundu { get; set; }
    }
}