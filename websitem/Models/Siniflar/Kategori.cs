using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace websitem.Models.Siniflar
{
    public class Kategori
    {
        [Key]
        public int KategoriID { get; set; }

        [Required(ErrorMessage = "Kategori adı boş olamaz.")]
        [StringLength(100)]
        [Display(Name = "Kategori Adı")]
        public string KategoriAd { get; set; }
    }
}