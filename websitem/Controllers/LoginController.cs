using websitem.Models.Siniflar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace websitem.Controllers
{
    public class LoginController : Controller
    {
        Context c = new Context();

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(Admin p,bool BeniHatirla=false)
        {
            if (p.KullaniciAdi != null) p.KullaniciAdi = p.KullaniciAdi.Trim();
            if (p.Sifre != null) p.Sifre = p.Sifre.Trim();

            // Veritabanında bu kullanıcı adı ve şifre var mı kontrol et:
            var bilgiler = c.Admins.FirstOrDefault(x => x.KullaniciAdi == p.KullaniciAdi && x.Sifre == p.Sifre);

            if (bilgiler != null)
            {
                // Varsa sisteme giriş yap (bilet oluştur):
                FormsAuthentication.SetAuthCookie(bilgiler.KullaniciAdi, BeniHatirla);

                //Kullanıcı adını oturuma (Session) kaydet.
                // Bunu yapmazsak AdminProfil sayfasında "Kim bu?" diye hata alırız.
                Session["KullaniciAdi"] = bilgiler.KullaniciAdi;

                // Admin paneline yönlendir:
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                ViewBag.Hata = "Kullanıcı adı veya şifre hatalı.";
                // Yoksa sayfada kal (Hata mesajı da verebiliriz):
                return View();
            }
        }

        public ActionResult LogOut()
        {
            // Sistemden çıkış yap:
            FormsAuthentication.SignOut();
            // Giriş sayfasına geri gönder:
            return RedirectToAction("Index", "Login");
        }

        [HttpGet]
        public ActionResult KayitOl()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult KayitOl(Admin p, string SifreTekrar)
        {
            // 1. Şifre Uyuşmazlığı Kontrolü
            if (p.Sifre != SifreTekrar)
            {
                ViewBag.Hata = "Girdiğiniz şifreler birbiriyle uyuşmuyor!";
                return View();
            }

            // Veritabanında bu kullanıcı adı VEYA bu email var mı diye bakıyoruz.
            var kayitVarMi = c.Admins.FirstOrDefault(x => x.KullaniciAdi == p.KullaniciAdi || x.Email == p.Email);

            if (kayitVarMi != null)
            {
                // Eğer kayıt varsa, hangisinin çakıştığını kullanıcıya kibarca söyleyelim
                if (kayitVarMi.KullaniciAdi == p.KullaniciAdi)
                {
                    ViewBag.Hata = "Bu kullanıcı adı zaten alınmış. Lütfen başka bir tane deneyin.";
                }
                else
                {
                    ViewBag.Hata = "Bu mail adresi sistemde zaten kayıtlı. Şifrenizi mi unuttunuz?";
                    ViewBag.ButonGoster = true;
                }
                return View();
            }

            // 3. TRY-CATCH (HATA YÖNETİMİ)
            // Veritabanına kaydederken sunucu hatası olursa program patlamasın.
            try
            {
                if (ModelState.IsValid)
                {
                    c.Admins.Add(p);
                    c.SaveChanges();

                    // Başarılı olursa Login sayfasına gönderiyoruz.
                    // Oraya bir de "Başarılı" mesajı gönderelim
                    TempData["Basarili"] = "Kaydınız başarıyla oluşturuldu, şimdi giriş yapabilirsiniz.";
                    return RedirectToAction("Index", "Login");
                }
            }
            catch (Exception)
            {
                ViewBag.Hata = "Kayıt sırasında sistemsel bir hata oluştu. Lütfen daha sonra tekrar deneyin.";
            }

            return View();
        }

        [HttpGet]
        public ActionResult SifremiUnuttum()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SifremiUnuttum(string Email)
        {
            // 1. Email boş mu kontrolü
            if (string.IsNullOrEmpty(Email))
            {
                ViewBag.Hata = "Lütfen mail adresinizi giriniz.";
                return View();
            }

            // 2. Veritabanında bu mail var mı?
            var admin = c.Admins.FirstOrDefault(x => x.Email == Email);

            if (admin != null)
            {
                // Mail bulundu! 
                // Şifreyi direkt göstermek yerine, "Bu kişinin şifresi değişecek" diye Session'a atıyoruz.
                Session["SifreSifirlanacakEmail"] = admin.Email;

                // Kullanıcıyı yeni şifre belirleme ekranına gönderiyoruz.
                return RedirectToAction("SifreYenile");
            }
            else
            {
                // Mail bulunamadı
                ViewBag.Hata = "Sisteme tanımlı böyle bir mail adresi bulunamadı.";
                return View();
            }
        }

        [HttpGet]
        public ActionResult SifreYenile()
        {
            // Eğer güvenlik açığı olmasın diye, session yoksa buraya giremesin
            if (Session["SifreSifirlanacakEmail"] == null)
            {
                return RedirectToAction("SifremiUnuttum");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SifreYenile(string YeniSifre, string SifreTekrar)
        {
            if (YeniSifre != SifreTekrar)
            {
                ViewBag.Hata = "Şifreler uyuşmuyor, lütfen tekrar deneyin.";
                return View();
            }
            // Session'dan maili al
            string mail = (string)Session["SifreSifirlanacakEmail"];

            var admin = c.Admins.FirstOrDefault(x => x.Email == mail);

            if (admin != null)
            {
                if (admin.Sifre == YeniSifre)
                {
                    ViewBag.Hata = "Yeni şifreniz, eski şifrenizle aynı olamaz. Lütfen farklı bir şifre belirleyin.";
                    return View();
                }
                admin.Sifre = YeniSifre; // Şifreyi güncelle
                c.SaveChanges(); // Veritabanına kaydet

                // İşlem bitince Session'ı temizle ve Login'e gönder
                Session.Remove("SifreSifirlanacakEmail");
                TempData["Basarili"] = "Şifreniz başarıyla güncellendi. Yeni şifrenizle giriş yapabilirsiniz.";
                return RedirectToAction("Index");
            }

            return View();
        }
    }
}
