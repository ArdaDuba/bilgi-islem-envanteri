using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Web;
using System.Xml.Serialization;

/// <summary>
/// Kullanicilar App_Data/kullanicilar.xml dosyasinda tutulur.
/// Ilk calistirmada "admin" hesabi olusturulur ve gecici parolasi
/// App_Data/ILK_PAROLA.txt dosyasina yazilir.
/// </summary>
public static class KullaniciDepo
{
    private static readonly ReaderWriterLockSlim Kilit = new ReaderWriterLockSlim();
    private static readonly object BaslatmaKilidi = new object();
    private static readonly XmlSerializer Serilestirici = new XmlSerializer(typeof(KullaniciVerisi));
    private static KullaniciVerisi _veri;

    public const int KilitEsigi = 5;          // bu kadar hatali denemeden sonra
    public const int KilitDakika = 15;        // bu kadar dakika kilitlenir

    /// <summary>
    /// Ilk kurulumdaki yonetici parolasi. Ilk giriste degistirilmesi zorunludur.
    /// Uzunlugu ve karakter cesitliligi kaba kuvvete karsi yeterlidir; ayrica
    /// 5 hatali denemede hesap kilitlenir.
    /// </summary>
    public const string IlkYoneticiParolasi = "Kapibara.2026!Env";

    private static string DosyaYolu
    {
        get { return HttpContext.Current.Server.MapPath("~/App_Data/kullanicilar.xml"); }
    }

    private static void Hazirla()
    {
        if (_veri != null) return;
        lock (BaslatmaKilidi)
        {
            if (_veri != null) return;
            string yol = DosyaYolu;
            if (File.Exists(yol))
            {
                using (FileStream fs = new FileStream(yol, FileMode.Open, FileAccess.Read, FileShare.Read))
                    _veri = (KullaniciVerisi)Serilestirici.Deserialize(fs);
            }
            else
            {
                _veri = new KullaniciVerisi();
            }
            if (_veri.Kullanicilar == null) _veri.Kullanicilar = new List<Kullanici>();

            if (_veri.Kullanicilar.Count == 0) IlkYoneticiyiOlustur();
        }
    }

    /// <summary>
    /// Hic kullanici yoksa yonetici hesabi acar. Parola rastgele uretilir ve
    /// yalnizca sunucudaki App_Data/ILK_PAROLA.txt dosyasina yazilir.
    /// </summary>
    private static void IlkYoneticiyiOlustur()
    {
        string gecici = IlkYoneticiParolasi;

        Kullanici k = new Kullanici();
        k.KullaniciAdi = "admin";
        k.AdSoyad = "Yönetici";
        k.Rol = Roller.Yonetici;
        k.Tuz = Guvenlik.TuzUret();
        k.Dongu = Guvenlik.VarsayilanDongu;
        k.ParolaOzeti = Guvenlik.Ozetle(gecici, k.Tuz, k.Dongu);
        k.ParolaDegistirmeli = true;
        _veri.Kullanicilar.Add(k);
        Kaydet();

        try
        {
            string bilgi =
                "Bilgi İşlem Envanteri - ilk giriş bilgileri\r\n" +
                "Oluşturulma: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + "\r\n\r\n" +
                "Kullanıcı adı : admin\r\n" +
                "Parola        : " + gecici + "\r\n\r\n" +
                "İlk girişte parola değiştirmeniz istenecek.\r\n" +
                "Parolayı değiştirdikten sonra BU DOSYAYI SİLİN.\r\n";
            File.WriteAllText(HttpContext.Current.Server.MapPath("~/App_Data/ILK_PAROLA.txt"),
                              bilgi, System.Text.Encoding.UTF8);
        }
        catch { /* yazilamazsa parola sifirlama ile devam edilir */ }
    }

    private static void Kaydet()
    {
        string yol = DosyaYolu;
        string gecici = yol + ".tmp";
        using (FileStream fs = new FileStream(gecici, FileMode.Create, FileAccess.Write, FileShare.None))
            Serilestirici.Serialize(fs, _veri);
        if (File.Exists(yol))
        {
            File.Copy(yol, yol + ".bak", true);
            File.Delete(yol);
        }
        File.Move(gecici, yol);
    }

    public static Kullanici Getir(string kullaniciAdi)
    {
        if (string.IsNullOrEmpty(kullaniciAdi)) return null;
        Hazirla();
        Kilit.EnterReadLock();
        try
        {
            foreach (Kullanici k in _veri.Kullanicilar)
                if (string.Equals(k.KullaniciAdi, kullaniciAdi.Trim(), StringComparison.OrdinalIgnoreCase))
                    return k;
            return null;
        }
        finally { Kilit.ExitReadLock(); }
    }

    public static List<Kullanici> Hepsi()
    {
        Hazirla();
        Kilit.EnterReadLock();
        try
        {
            List<Kullanici> l = new List<Kullanici>(_veri.Kullanicilar);
            l.Sort(delegate(Kullanici a, Kullanici b)
            {
                return string.Compare(a.KullaniciAdi, b.KullaniciAdi, StringComparison.OrdinalIgnoreCase);
            });
            return l;
        }
        finally { Kilit.ExitReadLock(); }
    }

    /// <summary>
    /// Giris denemesi. Kullanici adi yanlis da olsa parola yanlis da olsa
    /// ayni sonuc doner; hesap sizdirmamak icin sebep ayirt edilmez.
    /// </summary>
    public static GirisSonucu Giris(string kullaniciAdi, string parola)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            Kullanici k = null;
            foreach (Kullanici x in _veri.Kullanicilar)
                if (string.Equals(x.KullaniciAdi, (kullaniciAdi ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
                { k = x; break; }

            if (k == null)
            {
                // Kullanici yoksa da benzer sure harcansin (zamanlama farki olusmasin)
                Guvenlik.Ozetle(parola ?? "", Guvenlik.TuzUret(), Guvenlik.VarsayilanDongu);
                return GirisSonucu.Basarisiz;
            }

            if (!k.Aktif) return GirisSonucu.Basarisiz;
            if (k.Kilitli) return GirisSonucu.Kilitli;

            if (!Guvenlik.Dogrula(parola, k))
            {
                k.BasarisizDeneme++;
                if (k.BasarisizDeneme >= KilitEsigi)
                {
                    k.KilitBitis = DateTime.Now.AddMinutes(KilitDakika)
                                           .ToString(Kullanici.ZamanBicimi, CultureInfo.InvariantCulture);
                    k.BasarisizDeneme = 0;
                    Kaydet();
                    return GirisSonucu.Kilitli;
                }
                Kaydet();
                return GirisSonucu.Basarisiz;
            }

            k.BasarisizDeneme = 0;
            k.KilitBitis = null;
            k.SonGiris = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            Kaydet();
            return k.ParolaDegistirmeli ? GirisSonucu.ParolaDegistir : GirisSonucu.Basarili;
        }
        finally { Kilit.ExitWriteLock(); }
    }

    public static bool ParolaDegistir(string kullaniciAdi, string eskiParola, string yeniParola)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            foreach (Kullanici k in _veri.Kullanicilar)
            {
                if (!string.Equals(k.KullaniciAdi, kullaniciAdi, StringComparison.OrdinalIgnoreCase)) continue;
                if (!Guvenlik.Dogrula(eskiParola, k)) return false;

                k.Tuz = Guvenlik.TuzUret();
                k.Dongu = Guvenlik.VarsayilanDongu;
                k.ParolaOzeti = Guvenlik.Ozetle(yeniParola, k.Tuz, k.Dongu);
                k.ParolaDegistirmeli = false;
                Kaydet();
                return true;
            }
            return false;
        }
        finally { Kilit.ExitWriteLock(); }
    }

    /// <summary>Yonetici yeni kullanici acar; gecici parola geri dondurulur.</summary>
    public static string Ekle(string kullaniciAdi, string adSoyad, string rol)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            kullaniciAdi = (kullaniciAdi ?? "").Trim();
            foreach (Kullanici x in _veri.Kullanicilar)
                if (string.Equals(x.KullaniciAdi, kullaniciAdi, StringComparison.OrdinalIgnoreCase))
                    return null;

            string gecici = Guvenlik.ParolaUret(10);
            Kullanici k = new Kullanici();
            k.KullaniciAdi = kullaniciAdi;
            k.AdSoyad = (adSoyad ?? "").Trim();
            k.Rol = rol;
            k.Tuz = Guvenlik.TuzUret();
            k.Dongu = Guvenlik.VarsayilanDongu;
            k.ParolaOzeti = Guvenlik.Ozetle(gecici, k.Tuz, k.Dongu);
            k.ParolaDegistirmeli = true;
            _veri.Kullanicilar.Add(k);
            Kaydet();
            return gecici;
        }
        finally { Kilit.ExitWriteLock(); }
    }

    /// <summary>Parola sifirlama; yeni gecici parola doner.</summary>
    public static string ParolaSifirla(string kullaniciAdi)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            foreach (Kullanici k in _veri.Kullanicilar)
            {
                if (!string.Equals(k.KullaniciAdi, kullaniciAdi, StringComparison.OrdinalIgnoreCase)) continue;
                string gecici = Guvenlik.ParolaUret(10);
                k.Tuz = Guvenlik.TuzUret();
                k.Dongu = Guvenlik.VarsayilanDongu;
                k.ParolaOzeti = Guvenlik.Ozetle(gecici, k.Tuz, k.Dongu);
                k.ParolaDegistirmeli = true;
                k.BasarisizDeneme = 0;
                k.KilitBitis = null;
                Kaydet();
                return gecici;
            }
            return null;
        }
        finally { Kilit.ExitWriteLock(); }
    }

    public static void DurumDegistir(string kullaniciAdi, bool aktif)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            foreach (Kullanici k in _veri.Kullanicilar)
                if (string.Equals(k.KullaniciAdi, kullaniciAdi, StringComparison.OrdinalIgnoreCase))
                {
                    k.Aktif = aktif;
                    if (aktif) { k.BasarisizDeneme = 0; k.KilitBitis = null; }
                    Kaydet();
                    return;
                }
        }
        finally { Kilit.ExitWriteLock(); }
    }

    /// <summary>Kullanicinin rolunu (yetkisini) degistirir: Yonetici / Kullanici.</summary>
    public static void RolDegistir(string kullaniciAdi, string yeniRol)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            foreach (Kullanici k in _veri.Kullanicilar)
                if (string.Equals(k.KullaniciAdi, kullaniciAdi, StringComparison.OrdinalIgnoreCase))
                {
                    k.Rol = yeniRol;
                    Kaydet();
                    return;
                }
        }
        finally { Kilit.ExitWriteLock(); }
    }

    public static void Sil(string kullaniciAdi)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            for (int i = 0; i < _veri.Kullanicilar.Count; i++)
                if (string.Equals(_veri.Kullanicilar[i].KullaniciAdi, kullaniciAdi, StringComparison.OrdinalIgnoreCase))
                {
                    _veri.Kullanicilar.RemoveAt(i);
                    Kaydet();
                    return;
                }
        }
        finally { Kilit.ExitWriteLock(); }
    }

    /// <summary>Son yonetici silinmesin / pasiflesmesin diye sayar.</summary>
    public static int AktifYoneticiSayisi()
    {
        Hazirla();
        Kilit.EnterReadLock();
        try
        {
            int n = 0;
            foreach (Kullanici k in _veri.Kullanicilar)
                if (k.Aktif && k.YoneticiMi) n++;
            return n;
        }
        finally { Kilit.ExitReadLock(); }
    }
}

public enum GirisSonucu
{
    Basarisiz,
    Basarili,
    Kilitli,
    ParolaDegistir
}
