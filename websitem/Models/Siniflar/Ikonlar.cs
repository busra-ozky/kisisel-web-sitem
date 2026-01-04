using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace websitem.Models.Siniflar
{
    public class Ikonlar
    {
        [Key]
        public int ID { get; set; }

        [StringLength(50)]
        [Display(Name = "İkon Sınıfı (fa-fa)")]
        public string Ikon { get; set; }

        [StringLength(250)]
        [Display(Name = "Yönlenecek Link")]
        public string Link { get; set; }
    }
}