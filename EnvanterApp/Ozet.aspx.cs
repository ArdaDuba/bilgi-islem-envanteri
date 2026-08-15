using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// "Kaç tane var?" ekrani. Secilen cihaz turu icin secilen alana gore sayim
/// yapar (or. yazicilarda siyah kartus kodlarina gore) ve her satirdan
/// o kayitlarin listesine gidilir.
/// </summary>
public partial class Ozet_Page : Page
{
    protected string Tur;
    protected string Alan;
    protected string Arama;
    protected string Durum;
    protected string Departman;
    protected List<Suzgec> Suzgecler;      // listeden gelen aktif süzgeçler
    private int _enBuyuk = 1;

    protected void Page_Load(object sender, EventArgs e)
    {
        Tur = (Request.QueryString["tur"] ?? "Yazici").Trim();
        Alan = (Request.QueryString["alan"] ?? "").Trim();
        Arama = (Request.QueryString["q"] ?? "").Trim();
        Durum = (Request.QueryString["durum"] ?? "").Trim();
        Departman = (Request.QueryString["bolum"] ?? "").Trim();
        Suzgecler = Suzgec.Hepsini(Request.QueryString.GetValues("f"));

        if (!IsPostBack)
        {
            foreach (string b in Depo.Departmanlar())
                ddlDepartman.Items.Add(new ListItem(b, b));
            // Kullanıcının eklediği türler de kutuda çıksın
            foreach (string t in Depo.KullanilanTurler())
            {
                if (t == Turler.Bilgisayar || t == Turler.Yazici || t == Turler.Monitor) continue;
                if (ddlTur.Items.FindByValue(t) == null)
                    ddlTur.Items.Add(new ListItem(Turler.Etiket(t), t));
            }

            AlanlariYukle();
            txtArama.Text = Arama;
            Sec(ddlTur, Tur);
            Sec(ddlDepartman, Departman);
            Say();
        }
    }

    /// <summary>Gruplama secenekleri cihaz turune gore degisir.</summary>
    private void AlanlariYukle()
    {
        List<OzetAlani> secenekler = OzetAlani.Secenekler(Tur);
        ddlAlan.DataSource = secenekler;
        ddlAlan.DataBind();

        bool gecerli = false;
        foreach (OzetAlani o in secenekler)
            if (o.Alan == Alan) { gecerli = true; break; }

        if (!gecerli)
            Alan = (Tur == Turler.Yazici) ? "CihazTipi"
                 : (Tur == Turler.Monitor) ? "CihazTipi" : "Departman";

        Sec(ddlAlan, Alan);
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

    private void Say()
    {
        // Sayım, listede aktif olan süzgeçlerin içinde yapılır:
        // "XP PRO + 2048 MB olanların disk dağılımı" gibi.
        List<Suzgec> digerleri = new List<Suzgec>();
        foreach (Suzgec sz in Suzgecler)
            if (sz.Alan != Alan) digerleri.Add(sz);

        List<OzetSatiri> satirlar = Depo.Ozet(Tur, Alan, Arama, Durum, Departman, digerleri);

        int toplam = 0, dolu = 0, farkli = 0;
        foreach (OzetSatiri s in satirlar)
        {
            toplam += s.Adet;
            if (!s.Bos) { dolu += s.Adet; farkli++; }
            if (s.Adet > _enBuyuk) _enBuyuk = s.Adet;
        }

        rptOzet.DataSource = satirlar;
        rptOzet.DataBind();
        rptOzet.Visible = satirlar.Count > 0;
        pnlBos.Visible = satirlar.Count == 0;

        string etiket = OzetAlani.EtiketBul(Tur, Alan);
        StringBuilder bilgi = new StringBuilder();
        bilgi.Append(TurEtiketi()).Append(" · ").Append(Server.HtmlEncode(etiket)).Append(" kırılımı");
        if (Departman.Length > 0) bilgi.Append(" · bölüm: ").Append(Server.HtmlEncode(Departman));
        if (Arama.Length > 0) bilgi.Append(" · arama: \"").Append(Server.HtmlEncode(Arama)).Append("\"");
        foreach (Suzgec sz in digerleri)
            bilgi.Append(" · ").Append(Server.HtmlEncode(OzetAlani.EtiketBul(Tur, sz.Alan)))
                 .Append(" = ").Append(Server.HtmlEncode(sz.Deger));
        litOzet.Text = bilgi.ToString();

        litToplam.Text = "Toplam <b>" + toplam + "</b> kayıt sayıldı. Bunların <b>" + dolu +
                         "</b> tanesinde " + Server.HtmlEncode(etiket.ToLower()) +
                         " bilgisi dolu ve <b>" + farkli + "</b> farklı değer var." +
                         (toplam - dolu > 0
                            ? " <b>" + (toplam - dolu) + "</b> kayıtta bu alan boş."
                            : "");

        lnkListe.NavigateUrl = ResolveUrl("~/Default.aspx") + Sorgu(null, null);
    }

    protected void rptOzet_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType != ListItemType.Header) return;
        Literal l = e.Item.FindControl("litAlanBasligi") as Literal;
        if (l != null) l.Text = Server.HtmlEncode(OzetAlani.EtiketBul(Tur, Alan));
    }

    private string TurEtiketi()
    {
        if (Tur == Turler.Yazici) return "Yazıcılar";
        if (Tur == Turler.Monitor) return "Monitörler";
        if (Tur.Length == 0) return "Tüm cihazlar";
        return "Bilgisayarlar";
    }

    /// <summary>Adres sorgusu; istenirse listeye yeni bir süzgeç ekleyerek.</summary>
    private string Sorgu(string ekAlan, string ekDeger)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("?tur=").Append(HttpUtility.UrlEncode(Tur));
        sb.Append("&q=").Append(HttpUtility.UrlEncode(Arama));
        sb.Append("&durum=").Append(HttpUtility.UrlEncode(Durum));
        sb.Append("&bolum=").Append(HttpUtility.UrlEncode(Departman));
        sb.Append("&alan=").Append(HttpUtility.UrlEncode(Alan));
        foreach (Suzgec sz in Suzgecler)
        {
            if (ekAlan != null && sz.Alan == ekAlan) continue;   // aynı alan değişiyorsa eskisini atla
            sb.Append("&f=").Append(HttpUtility.UrlEncode(sz.Metin()));
        }
        if (ekAlan != null && !string.IsNullOrEmpty(ekDeger))
            sb.Append("&f=").Append(HttpUtility.UrlEncode(new Suzgec(ekAlan, ekDeger).Metin()));
        return sb.ToString();
    }

    protected void btnGoster_Click(object sender, EventArgs e)
    {
        string url = ResolveUrl("~/Ozet.aspx") +
                     "?tur=" + HttpUtility.UrlEncode(ddlTur.SelectedValue) +
                     "&alan=" + HttpUtility.UrlEncode(ddlAlan.SelectedValue) +
                     "&q=" + HttpUtility.UrlEncode(txtArama.Text.Trim()) +
                     "&bolum=" + HttpUtility.UrlEncode(ddlDepartman.SelectedValue);
        foreach (Suzgec sz in Suzgecler)
            url += "&f=" + HttpUtility.UrlEncode(sz.Metin());
        Response.Redirect(url, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    // ---- Şablon yardımcıları ----

    /// <summary>Satırdaki değere tıklayınca o kayıtların listesi açılır.</summary>
    /// <summary>
    /// Satıra tıklayınca listeye gidilir: bu değer, hâlihazırdaki süzgeçlerin
    /// ÜSTÜNE eklenir (mevcut süzgeçler kaybolmaz).
    /// </summary>
    protected string DegerLinki(object deger, object bos)
    {
        string d = Convert.ToString(deger);
        if (Alan == "Departman" && !Convert.ToBoolean(bos))
        {
            string eski = Departman;
            Departman = d;
            string url = ResolveUrl("~/Default.aspx") + Sorgu(null, null);
            Departman = eski;
            return url;
        }
        return ResolveUrl("~/Default.aspx") + Sorgu(Alan, d);
    }

    protected string CubukStili(object adet)
    {
        int a = 0;
        int.TryParse(Convert.ToString(adet), out a);
        int yuzde = (_enBuyuk > 0) ? (int)Math.Round(100.0 * a / _enBuyuk) : 0;
        if (yuzde < 2 && a > 0) yuzde = 2;
        return "width:" + yuzde + "%;";
    }

    protected string Yaz(object deger)
    {
        string s = Convert.ToString(deger);
        if (string.IsNullOrEmpty(s) || s.Trim().Length == 0)
            return "<span class=\"bosdeger\">—</span>";
        return Server.HtmlEncode(s.Trim());
    }
}
