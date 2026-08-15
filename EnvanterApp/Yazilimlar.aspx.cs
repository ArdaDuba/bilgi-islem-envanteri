using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Yazilim lisanslari listesi. Tum kullanicilar goruntuleyebilir; ekleme,
/// duzenleme ve silme yalnizca yoneticilerde.
/// </summary>
public partial class Yazilimlar_Page : Page
{
    /// <summary>Ekle/duzenle/sil kontrollerini yalnizca yoneticide gostermek icin.</summary>
    protected bool Yonetici;

    protected void Page_Load(object sender, EventArgs e)
    {
        Yonetici = YoneticiMi();
        lnkYeni.Visible = Yonetici;   // "+ Yeni Yazilim" sadece yoneticide
        lnkCsv.Visible = Yonetici;    // CSV indir sadece yoneticide
        if (!IsPostBack) Listele();
    }

    private static bool YoneticiMi()
    {
        Kullanici ben = KullaniciDepo.Getir(HttpContext.Current.User.Identity.Name);
        return ben != null && ben.YoneticiMi;
    }

    private void Listele()
    {
        List<Yazilim> hepsi = YazilimDepo.Hepsi();
        rptYazilimlar.DataSource = hepsi;
        rptYazilimlar.DataBind();
        rptYazilimlar.Visible = hepsi.Count > 0;
        pnlBos.Visible = hepsi.Count == 0;

        int aktif = 0, suresiYakin = 0;
        foreach (Yazilim y in hepsi)
        {
            if (y.AktifMi) aktif++;
            if (y.KalanGun.HasValue && y.KalanGun.Value < 30) suresiYakin++;
        }
        litOzet.Text = hepsi.Count + " yazılım · " + aktif + " aktif" +
                       (suresiYakin > 0 ? " · " + suresiYakin + " tanesinin süresi 30 günün altında" : "");
    }

    protected void rptYazilimlar_Command(object sender, RepeaterCommandEventArgs e)
    {
        if (!YoneticiMi()) return;   // sadece yonetici silebilir (savunma katmani)
        if (e.CommandName == "sil")
        {
            int id;
            if (int.TryParse(Convert.ToString(e.CommandArgument), out id))
                YazilimDepo.Sil(id);
            Listele();
        }
    }

    // ---- Sablon yardimcilari ----

    protected string DuzenleLinki(object id)
    {
        return ResolveUrl("~/YazilimDuzenle.aspx?id=") + Convert.ToString(id);
    }

    protected string Tarih(object iso)
    {
        string s = Cihaz.TarihGoster(Convert.ToString(iso));
        if (string.IsNullOrEmpty(s)) return "<span class=\"bosdeger\">—</span>";
        return Server.HtmlEncode(s);
    }

    /// <summary>Kalan gunu yazar; 30 gunun altindaysa sari uyari rozetiyle.</summary>
    protected string KalanHtml(object kalanObj)
    {
        if (kalanObj == null) return "<span class=\"bosdeger\">—</span>";
        int gun = Convert.ToInt32(kalanObj);
        string metin = gun < 0 ? "Süresi doldu" : gun + " gün";
        if (gun < 30) return "<span class=\"rozet uyari\">" + Server.HtmlEncode(metin) + "</span>";
        return Server.HtmlEncode(metin);
    }

    /// <summary>Aktif = yesil, Pasif = gri.</summary>
    protected string DurumHtml(object durumObj)
    {
        bool pasif = string.Equals((Convert.ToString(durumObj) ?? "").Trim(), "Pasif",
                                   StringComparison.OrdinalIgnoreCase);
        return pasif ? "<span class=\"rozet pasif\">Pasif</span>"
                     : "<span class=\"rozet aktif\">Aktif</span>";
    }

    protected string Yaz(object deger)
    {
        string s = Convert.ToString(deger);
        if (string.IsNullOrEmpty(s) || s.Trim().Length == 0)
            return "<span class=\"bosdeger\">—</span>";
        return Server.HtmlEncode(s.Trim()).Replace("\n", "<br />");
    }
}
