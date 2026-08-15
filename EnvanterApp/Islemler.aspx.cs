using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Butun cihazlarin islem kayitlari tek listede, tarihe gore gruplanmis.
/// </summary>
public partial class Islemler_Page : Page
{
    protected string Arama;
    protected string Departman;
    protected string Tur;
    protected string Bas;               // baslangic tarihi (ISO metin, "" = sinir yok)
    protected string Bit;               // bitis tarihi
    protected int Sayfa;

    private const int SayfaBoyu = 15;   // bir sayfada gosterilecek islem sayisi

    protected void Page_Load(object sender, EventArgs e)
    {
        Arama = (Request.QueryString["q"] ?? "").Trim();
        Departman = (Request.QueryString["bolum"] ?? "").Trim();
        Tur = (Request.QueryString["tur"] ?? "").Trim();
        Bas = Cihaz.TarihIso(Request.QueryString["bas"]);
        Bit = Cihaz.TarihIso(Request.QueryString["bit"]);
        if (!int.TryParse(Request.QueryString["s"], out Sayfa) || Sayfa < 1) Sayfa = 1;

        if (!IsPostBack)
        {
            foreach (string b in Depo.Departmanlar())
                ddlDepartman.Items.Add(new ListItem(b, b));

            txtArama.Text = Arama;
            txtBas.Text = Bas;
            txtBit.Text = Bit;
            Sec(ddlTur, Tur);
            Sec(ddlDepartman, Departman);
            Listele();
        }
    }

    /// <summary>ISO tarih metnini DateTime?'a cevirir (bos ise null).</summary>
    private static DateTime? TarihNesnesi(string iso)
    {
        DateTime d;
        if (Cihaz.TarihCoz(iso, out d)) return d;
        return null;
    }

    private static void Sec(DropDownList liste, string deger)
    {
        ListItem oge = liste.Items.FindByValue(deger ?? "");
        if (oge != null)
        {
            liste.ClearSelection();
            oge.Selected = true;
        }
    }

    private void Listele()
    {
        List<IslemSatiri> hepsi = Depo.TumIslemler(Arama, Departman, Tur,
                                                   TarihNesnesi(Bas), TarihNesnesi(Bit));
        int toplam = hepsi.Count;

        int sayfaSayisi = (toplam + SayfaBoyu - 1) / SayfaBoyu;
        if (sayfaSayisi < 1) sayfaSayisi = 1;
        if (Sayfa > sayfaSayisi) Sayfa = sayfaSayisi;

        int basla = (Sayfa - 1) * SayfaBoyu;
        int adet = Math.Min(SayfaBoyu, toplam - basla);
        List<IslemSatiri> sayfaKayitlari = adet > 0 ? hepsi.GetRange(basla, adet) : new List<IslemSatiri>();

        rptIslemler.DataSource = sayfaKayitlari;
        rptIslemler.DataBind();
        rptIslemler.Visible = sayfaKayitlari.Count > 0;
        pnlBos.Visible = toplam == 0;

        SayfalamayiYaz(toplam, sayfaSayisi);

        // CSV: o anki süzgeçlere uyan işlemlerin tamamı (sayfalamadan bağımsız)
        lnkCsv.NavigateUrl = ResolveUrl("~/Disari.ashx") +
            "?mod=islemler" +
            "&q=" + HttpUtility.UrlEncode(Arama) +
            "&tur=" + HttpUtility.UrlEncode(Tur) +
            "&bolum=" + HttpUtility.UrlEncode(Departman) +
            "&bas=" + HttpUtility.UrlEncode(Bas) +
            "&bit=" + HttpUtility.UrlEncode(Bit);

        StringBuilder ozet = new StringBuilder();
        ozet.Append(toplam).Append(" işlem kaydı");
        if (Departman.Length > 0) ozet.Append(" · bölüm: ").Append(Server.HtmlEncode(Departman));
        if (Arama.Length > 0) ozet.Append(" · arama: \"").Append(Server.HtmlEncode(Arama)).Append("\"");
        if (Bas.Length > 0 || Bit.Length > 0)
            ozet.Append(" · tarih: ").Append(Bas.Length > 0 ? Cihaz.TarihGoster(Bas) : "…")
                .Append(" – ").Append(Bit.Length > 0 ? Cihaz.TarihGoster(Bit) : "…");
        litOzet.Text = ozet.ToString();
    }

    /// <summary>Sag/sol ok tuslu, "sayfa X / Y" bicimli sade sayfalama.</summary>
    private void SayfalamayiYaz(int toplam, int sayfaSayisi)
    {
        if (sayfaSayisi <= 1) { litSayfalama.Text = ""; return; }

        StringBuilder sb = new StringBuilder();
        if (Sayfa > 1)
            sb.Append("<a class=\"btn sayfa-ok\" href=\"").Append(SayfaAdresi(Sayfa - 1))
              .Append("\" title=\"Önceki sayfa\">&#8592;</a>");
        else
            sb.Append("<span class=\"btn sayfa-ok pasif\">&#8592;</span>");

        sb.Append("<span class=\"sayfa-bilgi\">Sayfa ").Append(Sayfa).Append(" / ").Append(sayfaSayisi).Append("</span>");

        if (Sayfa < sayfaSayisi)
            sb.Append("<a class=\"btn sayfa-ok\" href=\"").Append(SayfaAdresi(Sayfa + 1))
              .Append("\" title=\"Sonraki sayfa\">&#8594;</a>");
        else
            sb.Append("<span class=\"btn sayfa-ok pasif\">&#8594;</span>");

        litSayfalama.Text = sb.ToString();
    }

    /// <summary>Mevcut arama/tür/bölüm süzgeçlerini koruyarak sayfa adresi üretir.</summary>
    private string SayfaAdresi(int sayfa)
    {
        return ResolveUrl("~/Islemler.aspx") +
               "?q=" + HttpUtility.UrlEncode(Arama) +
               "&tur=" + HttpUtility.UrlEncode(Tur) +
               "&bolum=" + HttpUtility.UrlEncode(Departman) +
               "&bas=" + HttpUtility.UrlEncode(Bas) +
               "&bit=" + HttpUtility.UrlEncode(Bit) +
               "&s=" + sayfa;
    }

    protected void btnAra_Click(object sender, EventArgs e)
    {
        string url = ResolveUrl("~/Islemler.aspx") +
                     "?q=" + HttpUtility.UrlEncode(txtArama.Text.Trim()) +
                     "&tur=" + HttpUtility.UrlEncode(ddlTur.SelectedValue) +
                     "&bolum=" + HttpUtility.UrlEncode(ddlDepartman.SelectedValue) +
                     "&bas=" + HttpUtility.UrlEncode(Cihaz.TarihIso(txtBas.Text)) +
                     "&bit=" + HttpUtility.UrlEncode(Cihaz.TarihIso(txtBit.Text));
        Response.Redirect(url, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    /// <summary>
    /// Düzenle: cihazın detay sayfasını, o işlem kaydı düzenleme modunda açar.
    /// Kayıt tek yerde tutulduğu için burada yapılan değişiklik cihaz
    /// sayfasındaki geçmişte de aynen görünür.
    /// </summary>
    protected string DuzenleLinki(object cihazId, object islemId)
    {
        return ResolveUrl("~/Detay.aspx?id=") + Convert.ToString(cihazId) +
               "&islem=" + Convert.ToString(islemId) + "&donus=islemler";
    }

    protected string Detay(object id)
    {
        return ResolveUrl("~/Detay.aspx?id=") + Convert.ToString(id);
    }

    /// <summary>Tür ve cihaz tipi tek hücrede: "Bilgisayar / Masaüstü".</summary>
    protected string TurTip(object tur, object tip)
    {
        string t = (Convert.ToString(tur) ?? "").Trim();
        string ti = (Convert.ToString(tip) ?? "").Trim();
        if (t.Length == 0 && ti.Length == 0) return "<span class=\"bosdeger\">—</span>";
        if (ti.Length == 0) return Server.HtmlEncode(t);
        if (t.Length == 0) return Server.HtmlEncode(ti);
        return Server.HtmlEncode(t) + "<br /><span class=\"islem-tip\">" + Server.HtmlEncode(ti) + "</span>";
    }

    protected string Yaz(object deger)
    {
        string s = Convert.ToString(deger);
        if (string.IsNullOrEmpty(s) || s.Trim().Length == 0)
            return "<span class=\"bosdeger\">—</span>";
        return Server.HtmlEncode(s.Trim()).Replace("\n", "<br />");
    }
}
