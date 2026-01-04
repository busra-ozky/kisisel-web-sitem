using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using websitem.Models.Siniflar;
using PagedList;
using PagedList.Mvc;
using websitem.Helper;
namespace websitem.Controllers
{
    public class DefaultController : Controller
    {
        Context c = new Context();

        public ActionResult Index(int s = 1, int p = 1, int b = 1, int y = 1)
        {
            // Bu değerleri View'a taşıyoruz ki Partial'ları çağırırken kullanalım
            ViewBag.SkillsPage = s;
            ViewBag.PortfolioPage = p;
            ViewBag.BlogPage = b;

            ViewBag.BlogSayisi = c.Blogs.Count();
            ViewBag.ProjeSayisi = c.Portfolyoes.Count();
            ViewBag.YetenekSayisi = c.Yeteneklers.Count();
            ViewBag.YorumSayisi = c.Yorumlars.Count();

            var degerler = c.Anasayfas.ToList();
            return View(degerler);
        }

        // Yetenekler (Parametre: s)
        public PartialViewResult PartialSkills(int s = 1)
        {
            var yetenekler = c.Yeteneklers.OrderBy(x => x.ID).ToPagedList(s, 6);
            return PartialView(yetenekler);
        }

        // Portfolyo (Parametre: p)
        public PartialViewResult PartialPortfolio(int p = 1)
        {
            ViewBag.Kategoriler = c.Kategoris.ToList();
            var projeler = c.Portfolyoes.OrderByDescending(x => x.ID).ToPagedList(p, 6);
            return PartialView(projeler);
        }

        // Blog (Parametre: b)
        public PartialViewResult PartialBlog(int b = 1)
        {
            var bloglar = c.Blogs.OrderByDescending(x => x.ID).ToPagedList(b, 3);
            return PartialView(bloglar);
        }

        // Yorumlar (Parametre: y)
        public PartialViewResult PartialCommentList(int? id)
        {
            if (id != null)
            {
                var yorumlar = c.Yorumlars.Where(x => x.BlogID == id && x.Onay == true).OrderByDescending(x => x.ID).ToList();
                return PartialView(yorumlar);
            }
            else
            {
                var yorumlar = c.Yorumlars.Where(x => x.Onay == true).OrderByDescending(x => x.ID).ToList();
                return PartialView(yorumlar);
            }
        }

        // Diğer standart metodlar

        [Route("Portfolyo/{projeAdi}-{id:int}")]
        public ActionResult ProjeDetay(int id) { var proje = c.Portfolyoes.Find(id); return View(proje); }

        [Route("Blog/{baslik}-{id:int}")]
        public ActionResult BlogDetay(int id) { var blog = c.Blogs.Find(id); return View(blog); }
        public PartialViewResult PartialContact() { var degerler = c.Anasayfas.ToList(); return PartialView(degerler); }

        [HttpPost]       
        public JsonResult Iletisim(websitem.Models.Siniflar.Iletisim t)
        {
            try
            {
                if (string.IsNullOrEmpty(t.AdSoyad) || string.IsNullOrEmpty(t.Mail) || string.IsNullOrEmpty(t.Konu) || string.IsNullOrEmpty(t.Mesaj))
                {
                    return Json(new { success = false, message = "Lütfen tüm alanları eksiksiz doldurunuz." }, JsonRequestBehavior.AllowGet);
                }

                // 2. Mail Formatı Kontrolü (Sunucu taraflı ek güvenlik)
                if (!t.Mail.Contains("@"))
                {
                    return Json(new { success = false, message = "Geçersiz mail adresi. Lütfen kontrol ediniz." }, JsonRequestBehavior.AllowGet);
                }

                // 3. Veritabanına Kayıt
                t.Tarih = DateTime.Now;
                c.Iletisims.Add(t);
                c.SaveChanges();

                // 4. Başarılı Mesajı
                return Json(new { success = true, message = "Mesajınız başarıyla gönderildi. En kısa sürede dönüş yapılacaktır." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult YorumYap(string adsoyad, string mail, string yorum, int blogid)
        {
            try
            {
                // 1. Boş alan kontrolü (Sunucu taraflı)
                if (string.IsNullOrEmpty(adsoyad) || string.IsNullOrEmpty(mail) || string.IsNullOrEmpty(yorum))
                {
                    return Json(new { success = false, message = "Lütfen tüm alanları doldurunuz." }, JsonRequestBehavior.AllowGet);
                }

                if (!mail.Contains("@"))
                {
                    return Json(new { success = false, message = "Geçersiz mail adresi. Lütfen kontrol ediniz." }, JsonRequestBehavior.AllowGet);
                }

                // 2. Veritabanına Kayıt İşlemi
                websitem.Models.Siniflar.Yorumlar y = new websitem.Models.Siniflar.Yorumlar();
                y.KullaniciAdi = adsoyad;
                y.Mail = mail;
                y.Yorum = yorum;
                y.BlogID = blogid;
                y.Tarih = DateTime.Now;
                y.Onay = false; // Yorum admin onayına düşsün diye false yapıyoruz

                c.Yorumlars.Add(y);
                c.SaveChanges();

                // 3. Başarılı mesajı döndür
                return Json(new { success = true, message = "Yorumunuz başarıyla gönderildi. Onaylandıktan sonra yayınlanacaktır." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Hata olursa mesaj döndür
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public PartialViewResult PartialNavbar() { var deger = c.Anasayfas.ToList(); return PartialView(deger); }
    }
}