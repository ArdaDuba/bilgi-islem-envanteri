<%@ WebHandler Language="C#" Class="Disari" %>

using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

/// <summary>
/// Listedeki kayıtları Excel'in doğrudan açabileceği CSV olarak indirir
/// (UTF-8 BOM + noktalı virgül ayracı, Türkçe Excel uyumu için).
/// </summary>
public class Disari : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string mod = (context.Request.QueryString["mod"] ?? "").Trim();

        // Yazılım CSV'sini yalnızca yöneticiler indirebilir.
        if (string.Equals(mod, "yazilim", StringComparison.OrdinalIgnoreCase) && !YoneticiMi(context))
        {
            context.Response.StatusCode = 403;
            context.Response.ContentType = "text/plain; charset=utf-8";
            context.Response.Write("Bu içeriği indirme yetkiniz yok.");
            context.ApplicationInstance.CompleteRequest();
            return;
        }

        string dosya;
        StringBuilder sb;
        if (string.Equals(mod, "yazilim", StringComparison.OrdinalIgnoreCase))
            sb = YazilimCsv(out dosya);
        else if (string.Equals(mod, "islemler", StringComparison.OrdinalIgnoreCase))
            sb = IslemlerCsv(context, out dosya);
        else
            sb = CihazlarCsv(context, out dosya);

        context.Response.Clear();
        context.Response.ContentType = "text/csv";
        context.Response.ContentEncoding = Encoding.UTF8;
        context.Response.AddHeader("Content-Disposition", "attachment; filename=" + dosya);
        context.Response.BinaryWrite(Encoding.UTF8.GetPreamble());   // Excel için BOM
        context.Response.Write(sb.ToString());
        context.Response.Flush();
        context.ApplicationInstance.CompleteRequest();
    }

    /// <summary>Cihaz listesini (bilgisayar/yazıcı/monitör) CSV'ye çevirir.</summary>
    private static StringBuilder CihazlarCsv(HttpContext context, out string dosya)
    {
        string tur = (context.Request.QueryString["tur"] ?? "").Trim();
        string arama = (context.Request.QueryString["q"] ?? "").Trim();
        string durum = (context.Request.QueryString["durum"] ?? "").Trim();

        string departman = (context.Request.QueryString["bolum"] ?? "").Trim();
        List<Suzgec> suzgecler = Suzgec.Hepsini(context.Request.QueryString.GetValues("f"));
        List<Cihaz> cihazlar = Depo.Listele(tur, arama, durum, departman, suzgecler);
        bool yazici = string.Equals(tur, "Yazici", StringComparison.OrdinalIgnoreCase);
        bool monitor = string.Equals(tur, "Monitor", StringComparison.OrdinalIgnoreCase);

        StringBuilder sb = new StringBuilder();
        if (yazici)
        {
            Satir(sb, "Bölüm", "Yazıcı", "Marka", "Model", "Seri No", "Cihaz Tipi", "Bağlı Cihaz",
                      "Siyah Kartuş", "Renkli Kartuş", "Toner", "Fatura No", "Alış Tarihi", "Firma",
                      "Durum", "Notlar");
            foreach (Cihaz c in cihazlar)
            {
                Cihaz sahip = Depo.Getir(c.BagliCihazId);
                Satir(sb, c.Departman, c.GorunenAd, c.Marka, c.Model, c.SeriNo, c.CihazTipi,
                          sahip != null ? sahip.GorunenAd : "",
                          c.SiyahKartus, c.RenkliKartus, c.Toner, c.FaturaNo, c.AlisTarihi, c.Firma,
                          c.Durum, c.Notlar);
            }
        }
        else if (monitor)
        {
            Satir(sb, "Bölüm", "Monitör", "Marka", "Model", "Cihaz Tipi", "İnç", "Seri No",
                      "Bağlı Cihaz", "Fatura No", "Alış Tarihi", "Firma", "Durum", "Notlar");
            foreach (Cihaz c in cihazlar)
            {
                Cihaz sahip = Depo.Getir(c.BagliCihazId);
                Satir(sb, c.Departman, c.GorunenAd, c.Marka, c.Model, c.CihazTipi, c.Inc, c.SeriNo,
                          sahip != null ? sahip.GorunenAd : "",
                          c.FaturaNo, c.AlisTarihi, c.Firma, c.Durum, c.Notlar);
            }
        }
        else
        {
            Satir(sb, "Bölüm", "Cihaz Adı", "Net Adı", "Kullanıcı", "Tür", "Marka", "Model",
                      "Cihaz Tipi", "Seri No", "İşlemci", "RAM", "HDD", "IP", "İnç", "Bağlı Cihaz",
                      "İşletim Sistemi", "İşletim Sistemi Lisansı", "Ürün Numarası", "Office",
                      "Office Anahtarı", "Fatura No", "Alış Tarihi", "Firma", "Durum", "Notlar");
            foreach (Cihaz c in cihazlar)
            {
                Cihaz sahip = Depo.Getir(c.BagliCihazId);
                Satir(sb, c.Departman, c.GorunenAd, c.NetAdi, c.Kullanici, Turler.Etiket(c.Tur),
                          c.Marka, c.Model, c.CihazTipi, c.SeriNo, c.Islemci, c.Ram, c.Hdd, c.IpAdresi,
                          c.Inc, sahip != null ? sahip.GorunenAd : "",
                          c.IsletimSistemi, c.LisansTuru, c.UrunNumarasi, c.Office,
                          c.OfficeAnahtari, c.FaturaNo, c.AlisTarihi, c.Firma, c.Durum, c.Notlar);
            }
        }

        dosya = (yazici ? "yazicilar_" : (tur == "Monitor" ? "monitorler_" : "cihazlar_")) +
                DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";
        return sb;
    }

    /// <summary>
    /// İşlemler ekranındaki (o anki süzgeçlere uyan) tüm işlem kayıtlarını CSV'ye çevirir.
    /// Sayfalamadan bağımsız; listenin tamamını verir.
    /// </summary>
    private static StringBuilder IslemlerCsv(HttpContext context, out string dosya)
    {
        // Tek cihaz: sadece o cihazın işlem geçmişi (detay sayfasındaki "CSV indir")
        int cihazId;
        if (int.TryParse(context.Request.QueryString["cihaz"], out cihazId) && cihazId > 0)
        {
            Cihaz c = Depo.Getir(cihazId);
            List<IslemKaydi> gecmis = Depo.Islemler(cihazId);

            StringBuilder tek = new StringBuilder();
            Satir(tek, "Tarih", "Yapılan İşlem");
            foreach (IslemKaydi i in gecmis)
                Satir(tek, Cihaz.TarihGoster(i.Tarih), i.Aciklama);

            string ad = c != null ? c.GorunenAd : ("cihaz" + cihazId);
            dosya = "islem_gecmisi_" + DosyaAdi(ad) + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";
            return tek;
        }

        string arama = (context.Request.QueryString["q"] ?? "").Trim();
        string departman = (context.Request.QueryString["bolum"] ?? "").Trim();
        string tur = (context.Request.QueryString["tur"] ?? "").Trim();
        DateTime? bas = TarihNesnesi(context.Request.QueryString["bas"]);
        DateTime? bit = TarihNesnesi(context.Request.QueryString["bit"]);

        List<IslemSatiri> islemler = Depo.TumIslemler(arama, departman, tur, bas, bit);

        StringBuilder sb = new StringBuilder();
        Satir(sb, "Tarih", "Bölüm", "Cihaz", "Tür", "Cihaz Tipi", "Yapılan İşlem");
        foreach (IslemSatiri i in islemler)
            Satir(sb, Cihaz.TarihGoster(i.Tarih), i.Departman, i.CihazAdi,
                      Turler.Etiket(i.Tur), i.CihazTipi, i.Aciklama);

        dosya = "islemler_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";
        return sb;
    }

    /// <summary>Yazılım lisanslarını CSV'ye çevirir (yalnızca yönetici indirir).</summary>
    private static StringBuilder YazilimCsv(out string dosya)
    {
        StringBuilder sb = new StringBuilder();
        Satir(sb, "Yazılım Adı", "Firma", "İlgili Kişi", "Firma Telefon",
                  "Lisans Başlangıç", "Lisans Bitiş", "Kalan Süre", "Durum", "Not");
        foreach (Yazilim y in YazilimDepo.Hepsi())
        {
            string kalan;
            if (!y.KalanGun.HasValue) kalan = "";
            else if (y.KalanGun.Value < 0) kalan = "Süresi doldu";
            else kalan = y.KalanGun.Value + " gün";

            Satir(sb, y.Ad, y.Firma, y.IlgiliKisi, y.Telefon,
                      Cihaz.TarihGoster(y.BaslangicTarihi), Cihaz.TarihGoster(y.BitisTarihi),
                      kalan, y.AktifMi ? "Aktif" : "Pasif", y.Notlar);
        }
        dosya = "yazilimlar_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";
        return sb;
    }

    /// <summary>İsteği yapan kullanıcı yönetici mi?</summary>
    private static bool YoneticiMi(HttpContext context)
    {
        if (context.User == null || context.User.Identity == null || !context.User.Identity.IsAuthenticated)
            return false;
        Kullanici k = KullaniciDepo.Getir(context.User.Identity.Name);
        return k != null && k.YoneticiMi;
    }

    /// <summary>ISO tarih metnini DateTime?'a çevirir (boş/çözülemezse null).</summary>
    private static DateTime? TarihNesnesi(string ham)
    {
        DateTime d;
        if (Cihaz.TarihCoz(ham, out d)) return d;
        return null;
    }

    /// <summary>Cihaz adını dosya adına uygun ASCII biçime indirger.</summary>
    private static string DosyaAdi(string ad)
    {
        if (string.IsNullOrEmpty(ad)) return "cihaz";
        string s = Cihaz.Sadelestir(ad);   // Türkçe harfler ASCII, büyük harf
        StringBuilder sb = new StringBuilder();
        foreach (char ch in s)
            sb.Append(char.IsLetterOrDigit(ch) ? ch : '_');
        string r = sb.ToString().Trim('_');
        return r.Length == 0 ? "cihaz" : r;
    }

    private static void Satir(StringBuilder sb, params string[] hucreler)
    {
        for (int i = 0; i < hucreler.Length; i++)
        {
            if (i > 0) sb.Append(';');
            sb.Append(Kacir(hucreler[i]));
        }
        sb.Append("\r\n");
    }

    private static string Kacir(string deger)
    {
        if (string.IsNullOrEmpty(deger)) return "";
        string s = deger.Replace("\"", "\"\"");
        return "\"" + s + "\"";
    }

    public bool IsReusable { get { return false; } }
}
