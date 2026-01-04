using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.ComponentModel.DataAnnotations;

namespace websitem.Models.Siniflar
{
    public class Admin
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı boş geçilemez.")]
        [StringLength(30, ErrorMessage = "En fazla 30 karakter girebilirsiniz.")]
        [Display(Name = "Kullanıcı Adı")]
        public string KullaniciAdi { get; set; }

        [Required(ErrorMessage = "Şifre boş geçilemez.")]
        [StringLength(30, ErrorMessage = "Şifre en fazla 30 karakter olabilir.")]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; }

        [Display(Name = "Profil Resmi")]
        public string Gorsel { get; set; }

        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; }

        [StringLength(50)]
        [EmailAddress(ErrorMessage = "Geçersiz mail formatı.")]
        [Display(Name = "E-Mail")]
        public string Email { get; set; }
    }
}