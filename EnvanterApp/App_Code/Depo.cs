using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Web;
using System.Xml.Serialization;

/// <summary>
/// Verinin tamami App_Data/envanter.xml dosyasinda tutulur; veritabani
/// kurulumu gerektirmez. Es zamanli erisim ReaderWriterLockSlim ile
/// korunur, her kayitta bir onceki dosya .bak olarak saklanir.
/// </summary>
public static class Depo
{
    private static readonly ReaderWriterLockSlim Kilit = new ReaderWriterLockSlim();
    private static readonly object BaslatmaKilidi = new object();
    private static readonly XmlSerializer Serilestirici = new XmlSerializer(typeof(EnvanterVerisi));
    private static EnvanterVerisi _veri;

    private static string DosyaYolu
    {
        get { return HttpContext.Current.Server.MapPath("~/App_Data/envanter.xml"); }
    }

    /// <summary>
    /// Dosyayi bellege ilk defa okur. Okuma/yazma kilidinden ayri bir kilit
    /// kullanilir; aksi halde okuma kilidi tutulurken yazma kilidi istenir ve
    /// ReaderWriterLockSlim hata verir.
    /// </summary>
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
                {
                    _veri = (EnvanterVerisi)Serilestirici.Deserialize(fs);
                }
            }
            else
            {
                _veri = new EnvanterVerisi();
            }
            if (_veri.Cihazlar == null) _veri.Cihazlar = new List<Cihaz>();
        }
    }

    private static void Kaydet()
    {
        string yol = DosyaYolu;
        string gecici = yol + ".tmp";
        using (FileStream fs = new FileStream(gecici, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            Serilestirici.Serialize(fs, _veri);
        }
        if (File.Exists(yol))
        {
            File.Copy(yol, yol + ".bak", true);
            File.Delete(yol);
        }
        File.Move(gecici, yol);
    }

    /// <summary>Tur filtresi: "Bilgisayar" sekmesi sunucu ve notebook'u da kapsar.</summary>
    private static bool TureUyuyor(Cihaz c, string tur)
    {
        if (string.IsNullOrEmpty(tur)) return true;
        if (tur == Turler.Yazici) return c.YaziciMi;
        if (tur == Turler.Monitor) return c.MonitorMu;
        if (tur == Turler.Bilgisayar) return c.BilgisayarMi;
        return string.Equals(c.Tur, tur, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Ozette ve filtrede bos degeri temsil eden etiket.</summary>
    public const string BosDeger = "(boş)";

    /// <summary>
    /// Filtrelenmis ve bolum/ad sirasina dizilmis cihaz listesi.
    /// alan+deger verilirse o alanin degeri birebir esitse gecer
    /// (or. alan="SiyahKartus", deger="103" -> sadece 103 kartus kullananlar).
    /// </summary>
    /// <summary>
    /// Filtrelenmis ve bolum/ad sirasina dizilmis cihaz listesi.
    /// Suzgeclerin HEPSI birden saglanmalidir (VE mantigi).
    /// </summary>
    public static List<Cihaz> Listele(string tur, string arama, string durum, string departman,
                                      List<Suzgec> suzgecler)
    {
        Hazirla();
        Kilit.EnterReadLock();
        try
        {
            List<Cihaz> sonuc = new List<Cihaz>();
            foreach (Cihaz c in _veri.Cihazlar)
            {
                if (!TureUyuyor(c, tur)) continue;
                if (!string.IsNullOrEmpty(durum) &&
                    !string.Equals(c.Durum, durum, StringComparison.OrdinalIgnoreCase)) continue;
                if (!string.IsNullOrEmpty(departman) &&
                    !string.Equals(c.Departman ?? "", departman, StringComparison.OrdinalIgnoreCase)) continue;

                bool uyar = true;
                if (suzgecler != null)
                {
                    foreach (Suzgec sz in suzgecler)
                        if (!sz.Uyuyor(c)) { uyar = false; break; }
                }
                if (!uyar) continue;

                if (!c.Eslesiyor(arama)) continue;
                sonuc.Add(c);
            }
            sonuc.Sort(Sirala);
            return sonuc;
        }
        finally
        {
            Kilit.ExitReadLock();
        }
    }

    public static List<Cihaz> Listele(string tur, string arama, string durum, string departman,
                                      string alan, string deger)
    {
        List<Suzgec> l = new List<Suzgec>();
        if (!string.IsNullOrEmpty(alan) && !string.IsNullOrEmpty(deger))
            l.Add(new Suzgec(alan, deger));
        return Listele(tur, arama, durum, departman, l);
    }

    public static List<Cihaz> Listele(string tur, string arama, string durum, string departman)
    {
        return Listele(tur, arama, durum, departman, (List<Suzgec>)null);
    }

    public static List<Cihaz> Listele(string tur, string arama, string durum)
    {
        return Listele(tur, arama, durum, null, (List<Suzgec>)null);
    }

    private static int Sirala(Cihaz a, Cihaz b)
    {
        int k = string.Compare(Cihaz.Sadelestir(a.Departman), Cihaz.Sadelestir(b.Departman),
                               StringComparison.Ordinal);
        if (k != 0) return k;
        return string.Compare(Cihaz.Sadelestir(a.GorunenAd), Cihaz.Sadelestir(b.GorunenAd),
                              StringComparison.Ordinal);
    }

    /// <summary>Ayni listeyi bolum bolum gruplanmis olarak dondurur.</summary>
    public static List<BolumGrubu> Gruplayarak(string tur, string arama, string durum, string departman,
                                               List<Suzgec> suzgecler)
    {
        List<Cihaz> cihazlar = Listele(tur, arama, durum, departman, suzgecler);
        List<BolumGrubu> gruplar = new List<BolumGrubu>();
        BolumGrubu aktif = null;
        foreach (Cihaz c in cihazlar)
        {
            string ad = string.IsNullOrEmpty(c.Departman) ? "(bölüm girilmemiş)" : c.Departman.Trim();
            if (aktif == null || !string.Equals(aktif.Ad, ad, StringComparison.OrdinalIgnoreCase))
            {
                aktif = new BolumGrubu();
                aktif.Ad = ad;
                gruplar.Add(aktif);
            }
            aktif.Cihazlar.Add(c);
        }
        return gruplar;
    }

    /// <summary>Filtre kutusu icin butun bolum adlari (alfabetik).</summary>
    public static List<string> Departmanlar()
    {
        Hazirla();
        Kilit.EnterReadLock();
        try
        {
            List<string> l = new List<string>();
            foreach (Cihaz c in _veri.Cihazlar)
            {
                string d = (c.Departman ?? "").Trim();
                if (d.Length == 0) continue;
                bool var = false;
                foreach (string x in l)
                    if (string.Equals(x, d, StringComparison.OrdinalIgnoreCase)) { var = true; break; }
                if (!var) l.Add(d);
            }
            l.Sort(delegate(string a, string b)
            {
                return string.Compare(Cihaz.Sadelestir(a), Cihaz.Sadelestir(b), StringComparison.Ordinal);
            });
            return l;
        }
        finally
        {
            Kilit.ExitReadLock();
        }
    }

    /// <summary>
    /// Secili alana gore sayim: "kac tane siyah kartus 103 var" gibi sorulara cevap.
    /// Cok degerli olabilecek alanlar (kartus/toner) icin tek tek sayilir.
    /// </summary>
    public static List<OzetSatiri> Ozet(string tur, string alan, string arama, string durum,
                                        string departman, List<Suzgec> suzgecler)
    {
        List<Cihaz> cihazlar = Listele(tur, arama, durum, departman, suzgecler);
        List<OzetSatiri> satirlar = new List<OzetSatiri>();
        Dictionary<string, OzetSatiri> dizin = new Dictionary<string, OzetSatiri>(StringComparer.OrdinalIgnoreCase);

        foreach (Cihaz c in cihazlar)
        {
            string deger = (c.AlanDegeri(alan) ?? "").Trim();
            bool bos = deger.Length == 0;
            if (bos) deger = "(boş)";

            OzetSatiri s;
            if (!dizin.TryGetValue(deger, out s))
            {
                s = new OzetSatiri();
                s.Deger = deger;
                s.Bos = bos;
                dizin[deger] = s;
                satirlar.Add(s);
            }
            s.Adet++;
        }

        satirlar.Sort(delegate(OzetSatiri a, OzetSatiri b)
        {
            if (a.Bos != b.Bos) return a.Bos ? 1 : -1;          // "(boş)" en sona
            if (a.Adet != b.Adet) return b.Adet - a.Adet;       // cok olan once
            return string.Compare(Cihaz.Sadelestir(a.Deger), Cihaz.Sadelestir(b.Deger),
                                  StringComparison.Ordinal);
        });
        return satirlar;
    }

    /// <summary>
    /// Secim kutularinda gosterilecek turler: sabit turler + kayitlarda
    /// gecen kullanici tanimli turler (Tablet, Switch, Telefon...).
    /// </summary>
    public static List<string> KullanilanTurler()
    {
        Hazirla();
        Kilit.EnterReadLock();
        try
        {
            List<string> l = new List<string>();
            foreach (string t in Turler.Hepsi) l.Add(t);
            foreach (Cihaz c in _veri.Cihazlar)
            {
                string t = (c.Tur ?? "").Trim();
                if (t.Length == 0) continue;
                bool var = false;
                foreach (string x in l)
                    if (string.Equals(x, t, StringComparison.OrdinalIgnoreCase)) { var = true; break; }
                if (!var) l.Add(t);
            }
            return l;
        }
        finally
        {
            Kilit.ExitReadLock();
        }
    }

    /// <summary>
    /// Her tur icin hazir gelen cihaz tipleri. Kullanici bunlarin disinda
    /// istedigi tipi yazabilir; yazdigi tip o turun onerilerine eklenir.
    /// </summary>
    public static string[] HazirTipler(string tur)
    {
        if (string.Equals(tur, Turler.Yazici, StringComparison.OrdinalIgnoreCase))
            return new string[] { "Mürekkep Kartuşlu", "Tanklı", "Barkod", "Laser" };
        if (string.Equals(tur, Turler.Monitor, StringComparison.OrdinalIgnoreCase))
            return new string[] { "LCD", "LED", "CRT" };
        if (string.Equals(tur, Turler.Sunucu, StringComparison.OrdinalIgnoreCase))
            return new string[] { "Tower", "Rack", "Sanal" };
        if (string.Equals(tur, Turler.Notebook, StringComparison.OrdinalIgnoreCase))
            return new string[] { "Laptop", "All-in-One" };
        if (string.Equals(tur, Turler.Bilgisayar, StringComparison.OrdinalIgnoreCase))
            return new string[] { "Masaüstü", "Laptop", "All-in-One" };
        // Kullanicinin kendi ekledigi turlerde hazir tip yok; kullandikca birikir
        return new string[0];
    }

    /// <summary>
    /// Cihaz tipi kutusunun onerileri: o turun hazir tipleri + o turdeki
    /// kayitlarda gecen tipler. Yazicida yazici tipleri, bilgisayarda
    /// masaustu/laptop gorunur.
    /// </summary>
    public static List<string> CihazTipleri(string tur)
    {
        Hazirla();
        Kilit.EnterReadLock();
        try
        {
            List<string> l = new List<string>();
            foreach (string t in HazirTipler(tur)) l.Add(t);
            foreach (Cihaz c in _veri.Cihazlar)
            {
                if (!string.Equals(c.Tur, tur, StringComparison.OrdinalIgnoreCase)) continue;
                string t = (c.CihazTipi ?? "").Trim();
                if (t.Length == 0) continue;
                bool var = false;
                foreach (string x in l)
                    if (string.Equals(x, t, StringComparison.OrdinalIgnoreCase)) { var = true; break; }
                if (!var) l.Add(t);
            }
            return l;
        }
        finally
        {
            Kilit.ExitReadLock();
        }
    }

    /// <summary>
    /// Bir alanin kullanilan butun degerleri ve adetleri — filtre kutusunu doldurur.
    /// Ozet ile ayni sayimi kullanir, boylece kutudaki adetler ekrandakiyle tutar.
    /// </summary>
    public static List<OzetSatiri> AlanDegerleri(string tur, string alan, string arama,
                                                 string durum, string departman, List<Suzgec> suzgecler)
    {
        return Ozet(tur, alan, arama, durum, departman, suzgecler);
    }

    public static List<OzetSatiri> Ozet(string tur, string alan, string arama, string durum, string departman)
    {
        return Ozet(tur, alan, arama, durum, departman, null);
    }

    public static Cihaz Getir(int id)
    {
        if (id <= 0) return null;
        Hazirla();
        Kilit.EnterReadLock();
        try
        {
            foreach (Cihaz c in _veri.Cihazlar)
                if (c.Id == id) return c;
            return null;
        }
        finally
        {
            Kilit.ExitReadLock();
        }
    }

    /// <summary>Bir bilgisayara bagli cihazlar (monitorler ve yazicilar).</summary>
    public static List<Cihaz> BagliCihazlar(int cihazId)
    {
        Hazirla();
        Kilit.EnterReadLock();
        try
        {
            List<Cihaz> l = new List<Cihaz>();
            foreach (Cihaz c in _veri.Cihazlar)
                if (c.BagliCihazTutar && c.BagliCihazId == cihazId) l.Add(c);
            l.Sort(Sirala);
            return l;
        }
        finally
        {
            Kilit.ExitReadLock();
        }
    }

    /// <summary>Monitor/yazici formundaki "bagli cihaz" listesi.</summary>
    public static List<Cihaz> BaglanabilirCihazlar()
    {
        Hazirla();
        Kilit.EnterReadLock();
        try
        {
            List<Cihaz> l = new List<Cihaz>();
            foreach (Cihaz c in _veri.Cihazlar)
                if (c.BilgisayarMi) l.Add(c);
            l.Sort(Sirala);
            return l;
        }
        finally
        {
            Kilit.ExitReadLock();
        }
    }

    public static int Ekle(Cihaz cihaz)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            _veri.SonId++;
            cihaz.Id = _veri.SonId;
            cihaz.KayitZamani = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            cihaz.GuncellemeZamani = cihaz.KayitZamani;
            _veri.Cihazlar.Add(cihaz);
            Kaydet();
            return cihaz.Id;
        }
        finally
        {
            Kilit.ExitWriteLock();
        }
    }

    public static void Guncelle(Cihaz cihaz)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            for (int i = 0; i < _veri.Cihazlar.Count; i++)
            {
                if (_veri.Cihazlar[i].Id == cihaz.Id)
                {
                    cihaz.KayitZamani = _veri.Cihazlar[i].KayitZamani;
                    cihaz.GuncellemeZamani = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
                    _veri.Cihazlar[i] = cihaz;
                    Kaydet();
                    return;
                }
            }
        }
        finally
        {
            Kilit.ExitWriteLock();
        }
    }

    /// <summary>Cihaz silinince ona bagli monitorler boşta kalir, silinmez.</summary>
    public static void Sil(int id)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            bool bulundu = false;
            for (int i = 0; i < _veri.Cihazlar.Count; i++)
            {
                if (_veri.Cihazlar[i].Id == id)
                {
                    _veri.Cihazlar.RemoveAt(i);
                    bulundu = true;
                    break;
                }
            }
            if (!bulundu) return;

            foreach (Cihaz c in _veri.Cihazlar)
                if (c.BagliCihazId == id) c.BagliCihazId = 0;

            Kaydet();
        }
        finally
        {
            Kilit.ExitWriteLock();
        }
    }

    /// <summary>Cihaza yeni islem kaydi ekler.</summary>
    public static void IslemEkle(int cihazId, string tarih, string aciklama)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            foreach (Cihaz c in _veri.Cihazlar)
            {
                if (c.Id != cihazId) continue;
                if (c.Islemler == null) c.Islemler = new List<IslemKaydi>();

                int sonId = 0;
                foreach (IslemKaydi i in c.Islemler)
                    if (i.Id > sonId) sonId = i.Id;

                IslemKaydi yeni = new IslemKaydi();
                yeni.Id = sonId + 1;
                yeni.Tarih = string.IsNullOrEmpty(tarih) ? DateTime.Now.ToString("yyyy-MM-dd") : Cihaz.TarihIso(tarih);
                yeni.Aciklama = aciklama;
                yeni.KayitZamani = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
                c.Islemler.Add(yeni);
                Kaydet();
                return;
            }
        }
        finally
        {
            Kilit.ExitWriteLock();
        }
    }

    /// <summary>Var olan islem kaydini gunceller.</summary>
    public static void IslemGuncelle(int cihazId, int islemId, string tarih, string aciklama)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            foreach (Cihaz c in _veri.Cihazlar)
            {
                if (c.Id != cihazId || c.Islemler == null) continue;
                foreach (IslemKaydi i in c.Islemler)
                    if (i.Id == islemId)
                    {
                        i.Tarih = string.IsNullOrEmpty(tarih) ? i.Tarih : Cihaz.TarihIso(tarih);
                        i.Aciklama = aciklama;
                        Kaydet();
                        return;
                    }
            }
        }
        finally
        {
            Kilit.ExitWriteLock();
        }
    }

    public static void IslemSil(int cihazId, int islemId)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            foreach (Cihaz c in _veri.Cihazlar)
            {
                if (c.Id != cihazId || c.Islemler == null) continue;
                for (int i = 0; i < c.Islemler.Count; i++)
                    if (c.Islemler[i].Id == islemId)
                    {
                        c.Islemler.RemoveAt(i);
                        Kaydet();
                        return;
                    }
            }
        }
        finally
        {
            Kilit.ExitWriteLock();
        }
    }

    /// <summary>Islem gecmisi, en yeni tarih basta olacak sekilde.</summary>
    public static List<IslemKaydi> Islemler(int cihazId)
    {
        Cihaz c = Getir(cihazId);
        List<IslemKaydi> l = new List<IslemKaydi>();
        if (c == null || c.Islemler == null) return l;
        l.AddRange(c.Islemler);
        l.Sort(delegate(IslemKaydi a, IslemKaydi b)
        {
            DateTime ta, tb;
            bool oa = DateTime.TryParse(a.Tarih, out ta);
            bool ob = DateTime.TryParse(b.Tarih, out tb);
            if (oa && ob && ta != tb) return tb.CompareTo(ta);
            return b.Id.CompareTo(a.Id);
        });
        return l;
    }

    /// <summary>
    /// Butun cihazlarin islem kayitlari, tarihe gore (en yeni once) sirali duz liste.
    /// Arama; islem metninde, cihaz adinda ve bolumde gecerlidir.
    /// </summary>
    public static List<IslemSatiri> TumIslemler(string arama, string departman, string tur)
    {
        return TumIslemler(arama, departman, tur, null, null);
    }

    /// <summary>
    /// Islem kayitlari; istege bagli tarih araligiyla (bas/bit dahil) suzulur.
    /// Tarihi cozulemeyen kayitlar, aralik verildiginde listeye alinmaz.
    /// </summary>
    public static List<IslemSatiri> TumIslemler(string arama, string departman, string tur,
                                                DateTime? basTarih, DateTime? bitTarih)
    {
        Hazirla();
        Kilit.EnterReadLock();
        try
        {
            string aranan = Cihaz.Sadelestir((arama ?? "").Trim());
            List<IslemSatiri> satirlar = new List<IslemSatiri>();

            foreach (Cihaz c in _veri.Cihazlar)
            {
                if (c.Islemler == null || c.Islemler.Count == 0) continue;
                if (!TureUyuyor(c, tur)) continue;
                if (!string.IsNullOrEmpty(departman) &&
                    !string.Equals(c.Departman ?? "", departman, StringComparison.OrdinalIgnoreCase)) continue;

                foreach (IslemKaydi i in c.Islemler)
                {
                    if (basTarih.HasValue || bitTarih.HasValue)
                    {
                        DateTime it;
                        if (!Cihaz.TarihCoz(i.Tarih, out it)) continue;
                        if (basTarih.HasValue && it.Date < basTarih.Value.Date) continue;
                        if (bitTarih.HasValue && it.Date > bitTarih.Value.Date) continue;
                    }

                    if (aranan.Length > 0)
                    {
                        string metin = Cihaz.Sadelestir((i.Aciklama ?? "") + " " + c.GorunenAd + " " +
                                                        (c.Departman ?? "") + " " + (c.NetAdi ?? "") + " " +
                                                        (c.Kullanici ?? ""));
                        if (metin.IndexOf(aranan, StringComparison.Ordinal) < 0) continue;
                    }
                    IslemSatiri sat = new IslemSatiri();
                    sat.CihazId = c.Id;
                    sat.IslemId = i.Id;
                    sat.CihazAdi = c.GorunenAd;
                    sat.NetAdi = c.NetAdi;
                    sat.Kullanici = c.Kullanici;
                    sat.Departman = c.Departman;
                    sat.Tur = Turler.Etiket(c.Tur);
                    sat.CihazTipi = c.CihazTipi;
                    sat.Durum = c.Durum;
                    sat.Tarih = i.Tarih;
                    sat.Aciklama = i.Aciklama;
                    satirlar.Add(sat);
                }
            }

            satirlar.Sort(delegate(IslemSatiri a, IslemSatiri b)
            {
                DateTime ta, tb;
                bool oa = DateTime.TryParse(a.Tarih, out ta);
                bool ob = DateTime.TryParse(b.Tarih, out tb);
                if (oa && ob && ta != tb) return tb.CompareTo(ta);
                if (oa != ob) return oa ? -1 : 1;
                return string.Compare(Cihaz.Sadelestir(a.CihazAdi), Cihaz.Sadelestir(b.CihazAdi),
                                      StringComparison.Ordinal);
            });

            return satirlar;
        }
        finally
        {
            Kilit.ExitReadLock();
        }
    }

    /// <summary>Ust bardaki sayaclar icin.</summary>
    public static int Sayi(string tur)
    {
        return Listele(tur, null, null, null).Count;
    }

    /// <summary>
    /// Alt bilgi cubugundaki sayilar. Her biri icin ayri ayri tarama yapmak
    /// yerine tek gecuste hesaplanir.
    /// </summary>
    public static string AltBilgi()
    {
        Hazirla();
        Kilit.EnterReadLock();
        try
        {
            int toplam = 0, pc = 0, yazici = 0, monitor = 0;
            List<string> bolumler = new List<string>();
            foreach (Cihaz c in _veri.Cihazlar)
            {
                toplam++;
                if (c.YaziciMi) yazici++;
                else if (c.MonitorMu) monitor++;
                else pc++;

                string d = (c.Departman ?? "").Trim();
                if (d.Length == 0) continue;
                bool var = false;
                foreach (string x in bolumler)
                    if (string.Equals(x, d, StringComparison.OrdinalIgnoreCase)) { var = true; break; }
                if (!var) bolumler.Add(d);
            }
            return "Toplam " + toplam + " kayıt &middot; " + pc + " bilgisayar &middot; " +
                   yazici + " yazıcı &middot; " + monitor + " monitör &middot; " +
                   bolumler.Count + " bölüm";
        }
        finally
        {
            Kilit.ExitReadLock();
        }
    }
}
