using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using PagedList.Mvc;
using System.Web.Security;
using websitem.Models.Siniflar;

namespace websitem.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        Context c = new Context();

        // GET: Admin
        public ActionResult Index()
        {
            ViewBag.YetenekSayisi = c.Yeteneklers.Count();
            ViewBag.BlogSayisi = c.Blogs.Count();
            ViewBag.YorumSayisi = c.Yorumlars.Count();
            ViewBag.ProjeSayisi = c.Portfolyoes.Count();
            return View();
        }

        
        public ActionResult YetenekListesi()
        {
            var degerler = c.Yeteneklers.ToList();

            // Bu değerleri sayfaya gönder:
            return View(degerler);
        }

        [HttpGet] // Sayfa yüklenince çalışacak kısım
        public ActionResult YetenekEkle()
        {
            return View();
        }

        [HttpPost] // Butona basılınca çalışacak kısım
        public ActionResult YetenekEkle(Yetenekler y)
        {
            // 1. Formdan gelen 'y' nesnesini veritabanına ekle:
            c.Yeteneklers.Add(y);

            // 2. Değişiklikleri kaydet (Commit):
            c.SaveChanges();

            // 3. İş bitince bizi listeye geri gönder:
            return RedirectToAction("YetenekListesi");
        }

        public ActionResult YetenekSil(int id)
        {
            // 1. Gönderilen ID'ye sahip yeteneği bul:
            var deger = c.Yeteneklers.Find(id);

            // 2. O yeteneği tablodan kaldır:
            c.Yeteneklers.Remove(deger);

            // 3. Değişiklikleri kaydet:
            c.SaveChanges();

            // 4. Tekrar listeye dön:
            return RedirectToAction("YetenekListesi");
        }

        [HttpGet]
        public ActionResult YetenekGetir(int id)
        {
            // 1. ID'ye göre düzenlenecek yeteneği bul:
            var deger = c.Yeteneklers.Find(id);

            // 2. Bu değeri sayfaya taşı:
            return View("YetenekGetir", deger);
        }

        [HttpPost]
        public ActionResult YetenekGuncelle(Yetenekler y)
        {
            // 1. Veritabanındaki eski halini bul:
            var deger = c.Yeteneklers.Find(y.ID);

            // 2. Yeni girilen bilgileri eski bilgilerin yerine yaz:
            deger.Yetenek = y.Yetenek;
            deger.Derece = y.Derece;

            // 3. Değişiklikleri kaydet:
            c.SaveChanges();

            // 4. Listeye geri dön:
            return RedirectToAction("YetenekListesi");
        }

        // --- HAKKIMDA İŞLEMLERİ ---

        [HttpGet]
        public ActionResult Hakkimda()
        {
            // ID'si 1 olan (yani tek olan) hakkımda yazısını getir:
            var deger = c.Anasayfas.Find(1);
            return View(deger);
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Hakkimda(Anasayfa p, HttpPostedFileBase resim) 
        {
            var deger = c.Anasayfas.Find(1);

            // Yazı Bilgilerini Güncelle
            deger.Isim = p.Isim;
            deger.Unvan = p.Unvan;
            deger.ProfilYazisi = p.ProfilYazisi;
            deger.Aciklama = p.Aciklama;
            deger.Iletisim = p.Iletisim;
            deger.Telefon = p.Telefon;
            deger.Adres = p.Adres;
            deger.Email = p.Email;

            // RESİM YÜKLEME İŞLEMİ 
            if (resim != null && resim.ContentLength > 0)
            {
                // Dosya adını ve uzantısını al
                string dosyaadi = System.IO.Path.GetFileNameWithoutExtension(resim.FileName);
                string uzanti = System.IO.Path.GetExtension(resim.FileName);

                string yol = "~/Gorseller/" + dosyaadi + uzanti;
                resim.SaveAs(Server.MapPath(yol));

                // Veritabanına yolu kaydet
                deger.Gorsel = "/Gorseller/" + dosyaadi + uzanti;
            }

            c.SaveChanges();
            return RedirectToAction("Hakkimda");
        }

       
        public ActionResult PortfolyoListesi()
        {
            // Sayfalama için ToPagedList ekledik
            var degerler = c.Portfolyoes.ToList();
            return View(degerler);
        }

        // 2. Yeni Proje Ekleme Sayfası (Sadece sayfayı açar)
        [HttpGet]
        public ActionResult YeniProje()
        {
            ViewBag.Kategoriler = c.Kategoris.ToList();
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult YeniProje(Portfolyo p, HttpPostedFileBase resimDosyasi, HttpPostedFileBase projeDosyasi, string[] SecilenKategoriler)
        {
            // 1. RESİM YÜKLEME
            if (resimDosyasi != null && resimDosyasi.ContentLength > 0)
            {
                // Sadece dosya adını al (uzantısız):
                string dosyaadi = Path.GetFileNameWithoutExtension(resimDosyasi.FileName);
                string uzanti = Path.GetExtension(resimDosyasi.FileName);
                string yol = "~/Gorseller/" + dosyaadi + uzanti;

                resimDosyasi.SaveAs(Server.MapPath(yol));
                p.Gorsel = "/Gorseller/" + dosyaadi + uzanti;
            }

            // 2. PROJE DOSYASI YÜKLEME 
            if (projeDosyasi != null && projeDosyasi.ContentLength > 0)
            {
                // Sadece dosya adını al (uzantısız):
                string dosyaadi = Path.GetFileNameWithoutExtension(projeDosyasi.FileName);
                string uzanti = Path.GetExtension(projeDosyasi.FileName);
                string yol = "~/Gorseller/" + dosyaadi + uzanti;

                projeDosyasi.SaveAs(Server.MapPath(yol));
                p.ProjeDosyasi = "/Gorseller/" + dosyaadi + uzanti;
            }

            if (SecilenKategoriler != null)
            {
                p.Kategori = string.Join(", ", SecilenKategoriler);
            }
            else
            {
                p.Kategori = "Tümü"; // Hiçbir şey seçilmezse
            }

            c.Portfolyoes.Add(p);
            c.SaveChanges();
            return RedirectToAction("PortfolyoListesi");
        }

        public ActionResult PortfolyoSil(int id)
        {
            var p = c.Portfolyoes.Find(id);
            c.Portfolyoes.Remove(p);
            c.SaveChanges();
            return RedirectToAction("PortfolyoListesi");
        }

        [HttpGet]
        public ActionResult PortfolyoGetir(int id)
        {
            var p = c.Portfolyoes.Find(id);
            ViewBag.Kategoriler = c.Kategoris.ToList();
            return View("PortfolyoGetir", p);
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult PortfolyoGuncelle(Portfolyo p, HttpPostedFileBase resimDosyasi, HttpPostedFileBase projeDosyasi, string[] SecilenKategoriler)
        {
            // Veritabanındaki eski kaydı buluyoruz
            var deger = c.Portfolyoes.Find(p.ID);

            if (SecilenKategoriler != null)
            {
                deger.Kategori = string.Join(", ", SecilenKategoriler);
            }
            else
            {
                // Eğer tüm seçimleri kaldırırsa Genel olsun
                deger.Kategori = "Tümü";
            }

            // 1. Yazı alanlarını güncelle
            deger.ProjeAdi = p.ProjeAdi;
            deger.Link = p.Link;
            deger.Aciklama = p.Aciklama;

            // 2. Eğer YENİ RESİM seçildiyse güncelle, yoksa eskisi kalsın
            if (resimDosyasi != null && resimDosyasi.ContentLength > 0)
            {
                string dosyaadi = Path.GetFileNameWithoutExtension(resimDosyasi.FileName);
                string uzanti = Path.GetExtension(resimDosyasi.FileName);
                string yol = "~/Gorseller/" + dosyaadi + uzanti;
                resimDosyasi.SaveAs(Server.MapPath(yol));

                deger.Gorsel = "/Gorseller/" + dosyaadi + uzanti; // Yeni yolu ata
            }

            // 3. Eğer YENİ PROJE DOSYASI seçildiyse güncelle
            if (projeDosyasi != null && projeDosyasi.ContentLength > 0)
            {
                string dosyaadi = Path.GetFileNameWithoutExtension(projeDosyasi.FileName);
                string uzanti = Path.GetExtension(projeDosyasi.FileName);
                string yol = "~/Gorseller/" + dosyaadi + uzanti;
                projeDosyasi.SaveAs(Server.MapPath(yol));

                deger.ProjeDosyasi = "/Gorseller/" + dosyaadi + uzanti; // Yeni yolu ata
            }

            c.SaveChanges();
            return RedirectToAction("PortfolyoListesi");
        }

        public ActionResult BlogListesi()
        {
            var degerler = c.Blogs.ToList();
            return View(degerler);
        }

        [HttpGet]
        public ActionResult BlogEkle()
        {
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult BlogEkle(Blog b, HttpPostedFileBase dosya)
        {
            // Resim yükleme işlemi (Portfolyo ile aynı mantık)
            if (dosya != null && dosya.ContentLength > 0)
            {
                string dosyaadi = Path.GetFileNameWithoutExtension(dosya.FileName);
                string uzanti = Path.GetExtension(dosya.FileName);
                string yol = "~/Gorseller/" + dosyaadi + uzanti;
                dosya.SaveAs(Server.MapPath(yol));
                b.Gorsel = "/Gorseller/" + dosyaadi + uzanti;
            }

            b.Tarih = DateTime.Now; // Yazının eklendiği anın tarihini atar
            c.Blogs.Add(b);
            c.SaveChanges();
            return RedirectToAction("BlogListesi");
        }

        [HttpGet]
        public ActionResult BlogDetay(int id)
        {
            var b = c.Blogs.Find(id);
            return View(b);
        }

        public ActionResult BlogSil(int id)
        {
            var b = c.Blogs.Find(id);
            c.Blogs.Remove(b);
            c.SaveChanges();
            return RedirectToAction("BlogListesi");
        }

        [HttpGet]
        public ActionResult BlogGetir(int id)
        {
            var b = c.Blogs.Find(id);
            return View("BlogGetir", b);
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult BlogGuncelle(Blog b, HttpPostedFileBase dosya)
        {
            var deger = c.Blogs.Find(b.ID);
            deger.Baslik = b.Baslik;
            deger.Icerik = b.Icerik;
            // Tarihi güncellemiyoruz, ilk yazıldığı tarih kalsın

            if (dosya != null && dosya.ContentLength > 0)
            {
                string dosyaadi = Path.GetFileNameWithoutExtension(dosya.FileName);
                string uzanti = Path.GetExtension(dosya.FileName);
                string yol = "~/Gorseller/" + dosyaadi + uzanti;
                dosya.SaveAs(Server.MapPath(yol));
                deger.Gorsel = "/Gorseller/" + dosyaadi + uzanti;
            }

            c.SaveChanges();
            return RedirectToAction("BlogListesi");
        }

        public ActionResult YorumListesi()
        {
            var degerler = c.Yorumlars.ToList();
            return View(degerler);
        }

        public ActionResult YorumDetay(int id)
        {
            var yorum = c.Yorumlars.Find(id);
            return View(yorum);
        }

        public ActionResult YorumSil(int id)
        {
            var y = c.Yorumlars.Find(id);
            c.Yorumlars.Remove(y);
            c.SaveChanges();
            return RedirectToAction("YorumListesi");
        }

        // Yorumun durumunu True (Onaylı) veya False (Onaysız) yapmak için:
        public ActionResult YorumDurumDegistir(int id)
        {
            var y = c.Yorumlars.Find(id);
            if (y.Onay == true)
            {
                y.Onay = false; // Zaten onaylıysa onayı kaldır
            }
            else
            {
                y.Onay = true; // Onaysızsa onayla
            }
            c.SaveChanges();
            return RedirectToAction("YorumListesi");
        }

        public ActionResult IletisimListesi()
        {
            // Mesajları tarihe göre tersten sıralayalım (en yeni en üstte) ve sayfalayalım
            var degerler = c.Iletisims.OrderByDescending(x => x.ID).ToList();
            return View(degerler);
        }

        public ActionResult IletisimSil(int id)
        {
            var m = c.Iletisims.Find(id);
            c.Iletisims.Remove(m);
            c.SaveChanges();
            return RedirectToAction("IletisimListesi");
        }

        [HttpGet]
        public ActionResult IletisimDetay(int id)
        {
            var mesaj = c.Iletisims.Find(id);

            // EĞER MESAJ OKUNMAMIŞSA, OKUNDU OLARAK İŞARETLE
            if (mesaj.Okundu == false)
            {
                mesaj.Okundu = true;
                c.SaveChanges();
            }

            return View(mesaj);
        }

        public ActionResult MesajOkunmadiIsaretle(int id)
        {
            var mesaj = c.Iletisims.Find(id);
            mesaj.Okundu = false; // Tekrar okunmadı yapıyoruz
            c.SaveChanges();

            return RedirectToAction("IletisimListesi");
        }

        public PartialViewResult PartialNavbar()
        {
            // Sadece Okundu durumu FALSE olanları say
            ViewBag.MesajSayisi = c.Iletisims.Where(x => x.Okundu == false).Count();

            // Onay bekleyen yorumlar
            ViewBag.YorumSayisi = c.Yorumlars.Where(x => x.Onay == false).Count();

            return PartialView("_NavbarPartial");
        }

        [HttpGet]
        public ActionResult AdminProfil()
        {
            // Giriş yapan adminin adını buluyoruz
            string kadi = Session["KullaniciAdi"] as string;
            // Eğer session boşsa (LoginController'da session atamayı unuttuysak) hata vermesin diye kontrol:
            if (string.IsNullOrEmpty(kadi))
            {
                // Geçici çözüm: İlk admini getir (Tek kişi sensin zaten)
                var tekAdmin = c.Admins.FirstOrDefault();
                return View(tekAdmin);
            }

            var admin = c.Admins.FirstOrDefault(x => x.KullaniciAdi == kadi);
            return View(admin);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AdminProfil(Admin p, HttpPostedFileBase dosya)
        {
            var admin = c.Admins.Find(p.ID);

            bool kritikDegisiklik = (admin.KullaniciAdi != p.KullaniciAdi) || (admin.Sifre != p.Sifre);

            admin.KullaniciAdi = p.KullaniciAdi;
            admin.Sifre = p.Sifre;
            admin.AdSoyad = p.AdSoyad;
            admin.Email = p.Email;

            if (dosya != null && dosya.ContentLength > 0)
            {
                string dosyaadi = Path.GetFileNameWithoutExtension(dosya.FileName);
                string uzanti = Path.GetExtension(dosya.FileName);
                string yol = "~/Gorseller/" + dosyaadi + uzanti;
                dosya.SaveAs(Server.MapPath(yol));
                admin.Gorsel = "/Gorseller/" + dosyaadi + uzanti;
            }

            c.SaveChanges();
            if (kritikDegisiklik)
            {
                // EĞER KRİTİK BİLGİ DEĞİŞTİYSE -> ÇIKIŞ YAP VE LOGIN'E GÖNDER
                FormsAuthentication.SignOut();
                Session.Abandon();
                return RedirectToAction("Index", "Login");
            }
            else
            {
                TempData["Basarili"] = "Profil bilgileriniz başarıyla güncellendi.";
                return RedirectToAction("Index");
            }
        }

        public PartialViewResult PartialSidebar()
        {
            // Okunmamış mesaj sayısı
            ViewBag.MesajSayisi = c.Iletisims.Where(x => x.Okundu == false).Count();

            // Onay bekleyen yorum sayısı
            ViewBag.YorumSayisi = c.Yorumlars.Where(x => x.Onay == false).Count();

            // Admin resmini de buradan çekebiliriz (Layout'ta karmaşa olmasın diye)
            var adminResim = c.Admins.Select(x => x.Gorsel).FirstOrDefault();
            ViewBag.AdminResim = string.IsNullOrEmpty(adminResim) ? "/Template/Admin/dist/img/user2-160x160.jpg" : adminResim;

            return PartialView();
        }
    }
}