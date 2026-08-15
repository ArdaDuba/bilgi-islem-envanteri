using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Default_Page : Page
{
    protected string Tur;
    protected string Arama;
    protected string Durum;
    protected string Departman;
    protected string Alan;                       // "Süz" kutusunda seçili alan
    protected List<Suzgec> Suzgecler;            // aynı anda uygulanan tüm süzgeçler

    protected void Page_Load(object sender, EventArgs e)
    {
        // tur parametresi yoksa (ör. logoya tıklanınca) tüm cihazlar gösterilir
        Tur = (Request.QueryString["tur"] ?? "").Trim();
        Arama = (Request.QueryString["q"] ?? "").Trim();
        Durum = (Request.QueryString["durum"] ?? "").Trim();
        Departman = (Request.QueryString["bolum"] ?? "").Trim();
        Alan = (Request.QueryString["alan"] ?? "").Trim();
        Suzgecler = Suzgec.Hepsini(Request.QueryString.GetValues("f"));

        // Eski biçim (alan=...&deger=...) da desteklensin
        string eskiDeger = (Request.QueryString["deger"] ?? "").Trim();
        if (Alan.Length > 0 && eskiDeger.Length > 0)
        {
            List<string> ham = new List<string>();
            foreach (Suzgec sz in Suzgecler) ham.Add(sz.Metin());
            ham.Add(Alan + ":" + eskiDeger);
            Suzgecler = Suzgec.Hepsini(ham.ToArray());
        }

        if (!IsPostBack)
        {
            foreach (string d in Durumlar.Hepsi)
                ddlDurum.Items.Add(new ListItem(d, d));
            foreach (string b in Depo.Departmanlar())
                ddlDepartman.Items.Add(new ListItem(b, b));

            // Kullanıcının eklediği türler de kutuda çıksın
            foreach (string t in Depo.KullanilanTurler())
            {
                if (t == Turler.Bilgisayar || t == Turler.Yazici || t == Turler.Monitor) continue;
                if (ddlTur.Items.FindByValue(t) == null)
                    ddlTur.Items.Add(new ListItem(Turler.Etiket(t), t));
            }

            SuzgecKutulari();
            txtArama.Text = Arama;
            Sec(ddlTur, Tur);
            Sec(ddlDurum, Durum);
            Sec(ddlDepartman, Departman);
            Listele();
        }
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
        List<BolumGrubu> gruplar = Depo.Gruplayarak(Tur, Arama, Durum, Departman, Suzgecler);

        bool yazici = Tur == Turler.Yazici;
        bool monitor = Tur == Turler.Monitor;

        rptYazici.Visible = yazici;
        rptMonitor.Visible = monitor;
        rptPc.Visible = !yazici && !monitor;

        Repeater hedef = yazici ? rptYazici : (monitor ? rptMonitor : rptPc);
        hedef.DataSource = gruplar;
        hedef.DataBind();
        pnlBos.Visible = gruplar.Count == 0;

        if (yazici) litBaslik.Text = "Yazıcılar";
        else if (monitor) litBaslik.Text = "Monitörler";
        else if (Tur.Length == 0) litBaslik.Text = "Tüm Cihazlar";
        else if (Tur == Turler.Bilgisayar) litBaslik.Text = "Bilgisayarlar";
        else litBaslik.Text = Turler.Etiket(Tur);

        int adet = 0;
        foreach (BolumGrubu g in gruplar) adet += g.Adet;

        StringBuilder ozet = new StringBuilder();
        ozet.Append(adet).Append(" kayıt · ").Append(gruplar.Count).Append(" bölüm");
        if (Departman.Length > 0) ozet.Append(" · bölüm: ").Append(Server.HtmlEncode(Departman));
        if (Arama.Length > 0) ozet.Append(" · arama: \"").Append(Server.HtmlEncode(Arama)).Append("\"");
        if (Durum.Length > 0) ozet.Append(" · durum: ").Append(Server.HtmlEncode(Durum));
        foreach (Suzgec sz in Suzgecler)
            ozet.Append(" · ").Append(Server.HtmlEncode(OzetAlani.EtiketBul(Tur, sz.Alan)))
                .Append(" = ").Append(Server.HtmlEncode(sz.Deger));
        litOzet.Text = ozet.ToString();

        lnkCsv.NavigateUrl = ResolveUrl("~/Disari.ashx") + Sorgu();
        lnkOzet.NavigateUrl = ResolveUrl("~/Ozet.aspx") + Sorgu();
        // "Tümünü göster": süzgeçleri sıfırlar ama seçili türde kalır
        lnkTemizle.NavigateUrl = ResolveUrl("~/Default.aspx") + "?tur=" + HttpUtility.UrlEncode(Tur);
    }

    // ---- Adres üretimi ----

    private string Sorgu()
    {
        return Sorgu(Suzgecler, Alan);
    }

    /// <summary>Süzgeçler adres çubuğunda f=Alan:Deger olarak taşınır.</summary>
    private string Sorgu(List<Suzgec> suzgecler, string alan)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("?tur=").Append(HttpUtility.UrlEncode(Tur));
        sb.Append("&q=").Append(HttpUtility.UrlEncode(Arama));
        sb.Append("&durum=").Append(HttpUtility.UrlEncode(Durum));
        sb.Append("&bolum=").Append(HttpUtility.UrlEncode(Departman));
        if (!string.IsNullOrEmpty(alan))
            sb.Append("&alan=").Append(HttpUtility.UrlEncode(alan));
        if (suzgecler != null)
            foreach (Suzgec sz in suzgecler)
                sb.Append("&f=").Append(HttpUtility.UrlEncode(sz.Metin()));
        return sb.ToString();
    }

    private string Adres(List<Suzgec> suzgecler, string alan)
    {
        return ResolveUrl("~/Default.aspx") + Sorgu(suzgecler, alan);
    }

    /// <summary>Mevcut süzgeçlere yenisini ekleyen adres.</summary>
    private string EkleyerekAdres(string alan, string deger)
    {
        List<Suzgec> yeni = new List<Suzgec>();
        foreach (Suzgec sz in Suzgecler)
            if (sz.Alan != alan) yeni.Add(sz);      // aynı alanın eski değeri değişir
        yeni.Add(new Suzgec(alan, deger));
        return Adres(yeni, alan);
    }

    /// <summary>Bir süzgeci çıkaran adres.</summary>
    private string CikararakAdres(Suzgec cikan)
    {
        List<Suzgec> yeni = new List<Suzgec>();
        foreach (Suzgec sz in Suzgecler)
            if (!(sz.Alan == cikan.Alan && sz.Deger == cikan.Deger)) yeni.Add(sz);
        return Adres(yeni, Alan);
    }

    /// <summary>
    /// "Süz: alan = değer" kutuları ve aktif süzgeç etiketleri.
    /// Değer kutusundaki adetler, diğer süzgeçler uygulandıktan sonraki
    /// sayıları gösterir; böylece boş sonuç verecek seçenek listede çıkmaz.
    /// </summary>
    private void SuzgecKutulari()
    {
        List<OzetAlani> alanlar = OzetAlani.Secenekler(Tur);
        ddlAlan.DataSource = alanlar;
        ddlAlan.DataBind();

        bool gecerli = false;
        foreach (OzetAlani o in alanlar)
            if (o.Alan == Alan) { gecerli = true; break; }
        if (!gecerli) Alan = "CihazTipi";
        Sec(ddlAlan, Alan);

        // Seçili alandaki süzgeci sayımdan hariç tut ki diğer seçenekler de görünsün
        List<Suzgec> digerleri = new List<Suzgec>();
        string seciliDeger = "";
        foreach (Suzgec sz in Suzgecler)
        {
            if (sz.Alan == Alan) seciliDeger = sz.Deger;
            else digerleri.Add(sz);
        }

        ddlDeger.Items.Clear();
        ddlDeger.Items.Add(new ListItem("(hepsi)", ""));
        foreach (OzetSatiri o in Depo.AlanDegerleri(Tur, Alan, Arama, Durum, Departman, digerleri))
            ddlDeger.Items.Add(new ListItem(o.Deger + "  (" + o.Adet + ")", o.Deger));
        Sec(ddlDeger, seciliDeger);

        StringBuilder sb = new StringBuilder();
        foreach (Suzgec sz in Suzgecler)
        {
            sb.Append("<span class=\"suzgec-etiketi\">")
              .Append(Server.HtmlEncode(OzetAlani.EtiketBul(Tur, sz.Alan)))
              .Append(" = ").Append(Server.HtmlEncode(sz.Deger))
              .Append(" <a href=\"").Append(CikararakAdres(sz))
              .Append("\" title=\"Bu süzgeci kaldır\">&times;</a></span> ");
        }
        if (Suzgecler.Count > 1)
            sb.Append("<a class=\"btn\" href=\"").Append(Adres(new List<Suzgec>(), Alan))
              .Append("\">Süzgeçleri temizle</a>");
        litAktifSuzgec.Text = sb.ToString();
    }

    /// <summary>Alan değişti: mevcut süzgeçler durur, sadece değer kutusu yenilenir.</summary>
    protected void ddlAlan_Changed(object sender, EventArgs e)
    {
        Git(Adres(Suzgecler, ddlAlan.SelectedValue));
    }

    /// <summary>Değer seçildi: süzgeç listeye eklenir, "(hepsi)" ise o alan kaldırılır.</summary>
    protected void ddlDeger_Changed(object sender, EventArgs e)
    {
        string alan = ddlAlan.SelectedValue;
        string deger = ddlDeger.SelectedValue;

        if (deger.Length == 0)
        {
            List<Suzgec> yeni = new List<Suzgec>();
            foreach (Suzgec sz in Suzgecler)
                if (sz.Alan != alan) yeni.Add(sz);
            Git(Adres(yeni, alan));
            return;
        }
        Git(EkleyerekAdres(alan, deger));
    }

    private void Git(string url)
    {
        Response.Redirect(url, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void btnAra_Click(object sender, EventArgs e)
    {
        string yeniTur = ddlTur.SelectedValue;

        // Tür değiştiyse eski türe ait süzgeçler anlamsız kalır (ör. bilgisayarda
        // "siyah kartuş = 103"); bunları taşımıyoruz.
        if (yeniTur != Tur)
        {
            Suzgecler = new List<Suzgec>();
            Alan = "";
        }

        Tur = yeniTur;
        Arama = txtArama.Text.Trim();
        Durum = ddlDurum.SelectedValue;
        Departman = ddlDepartman.SelectedValue;
        Git(Adres(Suzgecler, Alan));
    }

    // ---- Şablon yardımcıları ----

    protected string Detay(object id)
    {
        return ResolveUrl("~/Detay.aspx?id=") + Convert.ToString(id);
    }

    /// <summary>Bölüm başlığı, o bölümü tek başına gösteren listeye gider.</summary>
    protected string BolumLinki(object ad)
    {
        string eski = Departman;
        Departman = Convert.ToString(ad);
        string url = Adres(Suzgecler, Alan);
        Departman = eski;
        return url;
    }

    protected string Yaz(object deger)
    {
        string s = Convert.ToString(deger);
        if (string.IsNullOrEmpty(s) || s.Trim().Length == 0)
            return "<span class=\"bosdeger\">—</span>";
        return Server.HtmlEncode(s.Trim()).Replace("\n", "<br />");
    }

    protected string Ram(object deger) { return Bicimle(deger, "MB"); }
    protected string Hdd(object deger) { return Bicimle(deger, "GB"); }
    protected string Inc(object deger) { return Bicimle(deger, "\""); }

    private string Bicimle(object deger, string birim)
    {
        string s = Convert.ToString(deger);
        if (string.IsNullOrEmpty(s) || s.Trim().Length == 0)
            return "<span class=\"bosdeger\">—</span>";
        s = s.Trim();
        int sayi;
        if (int.TryParse(s, out sayi))
            return Server.HtmlEncode(s) + " " + birim;
        return Server.HtmlEncode(s);
    }

    /// <summary>Monitörün bağlı olduğu bilgisayarın adı ve linki.</summary>
    protected string BagliCihaz(object id)
    {
        int cihazId = 0;
        int.TryParse(Convert.ToString(id), out cihazId);
        if (cihazId <= 0)
            return "<span class=\"rozet bosta\">Boşta</span>";

        Cihaz c = Depo.Getir(cihazId);
        if (c == null)
            return "<span class=\"rozet bosta\">Boşta</span>";

        return "<a href=\"" + Detay(cihazId) + "\">" + Server.HtmlEncode(c.GorunenAd) + "</a>";
    }

    /// <summary>
    /// Hücredeki değeri, o değeri mevcut süzgeçlere EKLEYEN linke çevirir.
    /// Zaten süzülüyorsa link yerine vurgulu metin gösterilir.
    /// </summary>
    protected string Suz(object deger, string alan)
    {
        string d = Convert.ToString(deger);
        if (string.IsNullOrEmpty(d) || d.Trim().Length == 0)
            return "<span class=\"bosdeger\">—</span>";
        d = d.Trim();

        foreach (Suzgec sz in Suzgecler)
            if (sz.Alan == alan && string.Equals(sz.Deger, d, StringComparison.OrdinalIgnoreCase))
                return "<span class=\"suzulu\">" + Server.HtmlEncode(d) + "</span>";

        return "<a class=\"suzgec-link\" href=\"" + EkleyerekAdres(alan, d) +
               "\" title=\"Bu süzgeci ekle\">" + Server.HtmlEncode(d) + "</a>";
    }

    protected string Rozet(object durum)
    {
        string d = (Convert.ToString(durum) ?? "").Trim();
        if (d.Length == 0) d = "Aktif";
        string sinif = "rozet";
        if (d == "Aktif") sinif += " aktif";
        else if (d == "Yedek") sinif += " yedek";
        else if (d == "Kullanım Dışı") sinif += " kullanimdisi";
        else if (d == "Arızalı") sinif += " arizali";
        else if (d == "Hurda") sinif += " hurda";
        return "<span class=\"" + sinif + "\">" + Server.HtmlEncode(d) + "</span>";
    }
}
