using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using websitem.Models.Siniflar;

namespace websitem.Controllers
{
    public class KategoriController : Controller
    {
        Context c = new Context();

        public ActionResult Index()
        {
            var degerler = c.Kategoris.ToList();
            return View(degerler);
        }

        [HttpGet]
        public ActionResult KategoriEkle()
        {
            return View();
        }

        [HttpPost]
        public ActionResult KategoriEkle(Kategori k)
        {
            c.Kategoris.Add(k);
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult KategoriGetir(int id)
        {
            var kategori = c.Kategoris.Find(id);
            return View(kategori);
        }

        [HttpPost]
        public ActionResult KategoriGuncelle(Kategori k)
        {
            var ktg = c.Kategoris.Find(k.KategoriID);
            ktg.KategoriAd = k.KategoriAd;
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult KategoriSil(int id)
        {
            // 1. Silinecek kategoriyi bul
            var kat = c.Kategoris.Find(id);

            if (kat == null)
            {
                return RedirectToAction("Index");
            }

            // Silinecek isimi alıyoruz (Örn: "PHP")
            string silinecekAd = kat.KategoriAd.Trim();

            // 2. Kategori alanı boş olmayan TÜM projeleri getirip hafızaya alıyoruz
            var projeler = c.Portfolyoes.Where(x => x.Kategori != null).ToList();

            foreach (var p in projeler)
            {
                // Projenin kategorilerini virgülle ayırıp listeye atıyoruz
                var kategoriListesi = p.Kategori.Split(',')
                                                .Select(x => x.Trim()) // Boşlukları temizle
                                                .ToList();

                // 3. LİSTEDE BU KATEGORİ VAR MI? (Büyük/Küçük harf takılmadan bak)
                // "PHP", "php", "Php" hepsini bulur.
                var silinecekVarMi = kategoriListesi.RemoveAll(x => x.Equals(silinecekAd, StringComparison.OrdinalIgnoreCase));

                // Eğer listeden bir şey sildiysek (silinecekVarMi > 0) veritabanını güncelle
                if (silinecekVarMi > 0)
                {
                    // Listeyi tekrar birleştir (Örn: "WEB, MOBIL")
                    // Eğer liste tamamen boşaldıysa null yapabiliriz veya boş bırakabiliriz.
                    if (kategoriListesi.Count > 0)
                    {
                        p.Kategori = string.Join(", ", kategoriListesi);
                    }
                    else
                    {
                        p.Kategori = ""; // Hiç kategori kalmadıysa boş yap
                    }
                }
            }

            // Projelerdeki temizliği kaydet
            c.SaveChanges();

            // 4. Asıl kategoriyi tablodan sil
            c.Kategoris.Remove(kat);
            c.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}