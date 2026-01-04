using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace websitem.Models.Siniflar
{
    public class Yetenekler
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Yetenek adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Yetenek Adı")]
        public string Yetenek { get; set; }

        [Required]
        [Range(0, 100, ErrorMessage = "Derece 0 ile 100 arasında olmalıdır.")]
        [Display(Name = "Yetenek Derecesi (%)")]
        public int Derece { get; set; }
    }
}