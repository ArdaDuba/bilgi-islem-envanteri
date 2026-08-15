using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Detay_Page : Page
{
    private int _id;

    /// <summary>Silme yetkisi yalnızca yöneticide; şablon bu bayrağı kullanır.</summary>
    protected bool Yonetici;

    /// <summary>Oturumdaki kullanıcı yönetici mi? (silme yetkisi kontrolü)</summary>
    private bool YoneticiMi()
    {
        Kullanici ben = KullaniciDepo.Getir(User.Identity.Name);
        return ben != null && ben.YoneticiMi;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        int.TryParse(Request.QueryString["id"], out _id);
        Cihaz c = Depo.Getir(_id);

        if (c == null)
        {
            pnlDetay.Visible = false;
            pnlYok.Visible = true;
            return;
        }

        Yonetici = YoneticiMi();
        btnSil.Visible = Yonetici;   // cihaz silme butonu sadece yöneticide

        string tur = c.YaziciMi ? Turler.Yazici : (c.MonitorMu ? Turler.Monitor : Turler.Bilgisayar);
        lnkGeri.NavigateUrl = ResolveUrl("~/Default.aspx?tur=") + tur;
        lnkDuzenle.NavigateUrl = ResolveUrl("~/Duzenle.aspx?id=") + c.Id;

        // Üst satırda bölüm yolu: BÖLÜM › cihaz
        string bolum = (c.Departman ?? "").Trim();
        if (bolum.Length > 0)
        {
            litBolumYolu.Text = "<a href=\"" + ResolveUrl("~/Default.aspx") + "?tur=" +
                                HttpUtility.UrlEncode(tur) + "&bolum=" + HttpUtility.UrlEncode(bolum) +
                                "\">" + Server.HtmlEncode(bolum) + "</a> &rsaquo;";
        }

        litAd.Text = Server.HtmlEncode(c.GorunenAd);
        litAltBaslik.Text = Server.HtmlEncode(Turler.Etiket(c.Tur)) +
                            (c.MarkaModel.Length > 0 ? " · " + Server.HtmlEncode(c.MarkaModel) : "") +
                            " · Kayıt No " + c.Id;

        lBolum.Text = D(c.Departman);
        lAd.Text = D(c.Ad);
        lNetAdi.Text = D(c.NetAdi);
        lKullanici.Text = D(c.Kullanici);
        lTur.Text = D(Turler.Etiket(c.Tur));
        lCihazTipi.Text = D(c.CihazTipi);
        lMarka.Text = D(c.Marka);
        lModel.Text = D(c.Model);
        lSeriNo.Text = D(c.SeriNo);
        lDurum.Text = D(c.Durum);

        // Net adı ve kullanıcı sadece bilgisayarlarda anlamlı
        satirNetAdi.Visible = c.BilgisayarMi;
        satirKullanici.Visible = c.BilgisayarMi;

        pnlDonanim.Visible = c.BilgisayarMi;
        pnlYazilim.Visible = c.BilgisayarMi;
        pnlMonitorler.Visible = c.BilgisayarMi;
        pnlSarf.Visible = c.YaziciMi;
        pnlMonitorBilgi.Visible = c.MonitorMu;
        pnlBagli.Visible = c.BagliCihazTutar;

        if (c.BilgisayarMi)
        {
            lIslemci.Text = D(c.Islemci);
            lRam.Text = D(Birim(c.Ram, "MB"));
            lHdd.Text = D(Birim(c.Hdd, "GB"));
            lIp.Text = D(c.IpAdresi);

            lOs.Text = D(c.IsletimSistemi);
            lLisansTuru.Text = D(c.LisansTuru);
            lUrunNo.Text = D(c.UrunNumarasi);
            lOffice.Text = D(c.Office);
            lOfficeKey.Text = D(c.OfficeAnahtari);

            List<Cihaz> baglilar = Depo.BagliCihazlar(c.Id);
            rptMonitorler.DataSource = baglilar;
            rptMonitorler.DataBind();
            rptMonitorler.Visible = baglilar.Count > 0;
            pnlMonitorYok.Visible = baglilar.Count == 0;
        }
        else if (c.MonitorMu)
        {
            lInc.Text = D(Birim(c.Inc, "\""));
        }
        else
        {
            lSiyah.Text = D(c.SiyahKartus);
            lRenkli.Text = D(c.RenkliKartus);
            lToner.Text = D(c.Toner);
        }

        // Bağlı olduğu cihaz — monitör ve yazıcılarda gösterilir
        if (c.BagliCihazTutar)
        {
            Cihaz sahip = Depo.Getir(c.BagliCihazId);
            if (sahip != null)
                lBagli.Text = "<a href=\"" + ResolveUrl("~/Detay.aspx?id=") + sahip.Id + "\">" +
                              Server.HtmlEncode(sahip.GorunenAd) + "</a>";
            else
                lBagli.Text = "<span class=\"rozet bosta\">Boşta — hiçbir cihaza bağlı değil</span>";
        }

        lFatura.Text = D(c.FaturaNo);
        lTarih.Text = D(c.AlisTarihi);
        lFirma.Text = D(c.Firma);
        lNotlar.Text = D(c.Notlar);

        IslemleriGoster();
        if (!IsPostBack) IstenenIslemiAc();

        string zaman = Bos(c.KayitZamani, "—");
        if (!string.IsNullOrEmpty(c.GuncellemeZamani) && c.GuncellemeZamani != c.KayitZamani)
            zaman += "  (son güncelleme: " + c.GuncellemeZamani + ")";
        lZaman.Text = Server.HtmlEncode(zaman);
    }

    /// <summary>İşlem geçmişini tarih sırasıyla listeler.</summary>
    private void IslemleriGoster()
    {
        List<IslemKaydi> islemler = Depo.Islemler(_id);
        rptIslemler.DataSource = islemler;
        rptIslemler.DataBind();
        rptIslemler.Visible = islemler.Count > 0;
        pnlIslemYok.Visible = islemler.Count == 0;

        // Yalnızca bu cihazın işlem geçmişini CSV olarak indir
        lnkIslemCsv.NavigateUrl = ResolveUrl("~/Disari.ashx?mod=islemler&cihaz=") + _id;
        lnkIslemCsv.Visible = islemler.Count > 0;

        if (!IsPostBack)
            txtIslemTarih.Text = DateTime.Now.ToString("yyyy-MM-dd");
    }

    /// <summary>Kaydet: düzenleme modundaysa günceller, değilse yeni kayıt ekler.</summary>
    /// <summary>Adreste islem=N varsa o kaydı doğrudan düzenleme moduna alır.</summary>
    private void IstenenIslemiAc()
    {
        int islemId;
        if (!int.TryParse(Request.QueryString["islem"], out islemId) || islemId <= 0) return;

        foreach (IslemKaydi i in Depo.Islemler(_id))
            if (i.Id == islemId)
            {
                hdnIslemId.Value = i.Id.ToString();
                txtIslemTarih.Text = Cihaz.TarihIso(i.Tarih);
                txtIslemAciklama.Text = i.Aciklama;
                btnIslemEkle.Text = "Güncelle";
                btnIslemVazgec.Visible = true;
                break;
            }
    }

    /// <summary>İşlemler listesinden gelindiyse oraya döner.</summary>
    private string DonusAdresi()
    {
        if (Request.QueryString["donus"] == "islemler")
            return ResolveUrl("~/Islemler.aspx");
        return ResolveUrl("~/Detay.aspx?id=") + _id;
    }

    protected void btnIslemEkle_Click(object sender, EventArgs e)
    {
        string aciklama = txtIslemAciklama.Text.Trim();
        if (aciklama.Length == 0)
        {
            litIslemHata.Text = "<span class=\"islem-hata\">Yapılan işlemi yazmadınız.</span>";
            return;
        }

        int duzenlenen = 0;
        int.TryParse(hdnIslemId.Value, out duzenlenen);

        if (duzenlenen > 0)
        {
            Depo.IslemGuncelle(_id, duzenlenen, txtIslemTarih.Text.Trim(), aciklama);
            Response.Redirect(DonusAdresi(), false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        Depo.IslemEkle(_id, txtIslemTarih.Text.Trim(), aciklama);
        Response.Redirect(ResolveUrl("~/Detay.aspx?id=") + _id, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    /// <summary>Düzenlemeden vazgeç: form boş hâline döner.</summary>
    protected void btnIslemVazgec_Click(object sender, EventArgs e)
    {
        Response.Redirect(DonusAdresi(), false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void rptIslemler_Command(object sender, RepeaterCommandEventArgs e)
    {
        int islemId;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out islemId)) return;

        if (e.CommandName == "sil")
        {
            if (!YoneticiMi()) return;   // yalnızca yönetici silebilir
            Depo.IslemSil(_id, islemId);
            Response.Redirect(ResolveUrl("~/Detay.aspx?id=") + _id, false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        if (e.CommandName == "duzenle")
        {
            foreach (IslemKaydi i in Depo.Islemler(_id))
                if (i.Id == islemId)
                {
                    hdnIslemId.Value = i.Id.ToString();
                    txtIslemTarih.Text = i.Tarih;
                    txtIslemAciklama.Text = i.Aciklama;
                    btnIslemEkle.Text = "Güncelle";
                    btnIslemVazgec.Visible = true;
                    break;
                }
        }
    }

    protected void btnSil_Click(object sender, EventArgs e)
    {
        if (!YoneticiMi())   // yalnızca yönetici silebilir (gizli butona sahte POST'a karşı)
        {
            Response.Redirect(ResolveUrl("~/Detay.aspx?id=") + _id, false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        Cihaz c = Depo.Getir(_id);
        string tur = "Bilgisayar";
        if (c != null) tur = c.YaziciMi ? Turler.Yazici : (c.MonitorMu ? Turler.Monitor : Turler.Bilgisayar);
        Depo.Sil(_id);
        Response.Redirect(ResolveUrl("~/Default.aspx?tur=") + tur, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    // ---- Şablon yardımcıları ----

    protected string DetayLinki(object id)
    {
        return ResolveUrl("~/Detay.aspx?id=") + Convert.ToString(id);
    }

    protected string Yaz(object deger)
    {
        return D(Convert.ToString(deger));
    }

    private static string Bos(string deger, string yedek)
    {
        if (string.IsNullOrEmpty(deger) || deger.Trim().Length == 0) return yedek;
        return deger.Trim();
    }

    private static string Birim(string deger, string birim)
    {
        if (string.IsNullOrEmpty(deger)) return deger;
        deger = deger.Trim();
        int sayi;
        if (int.TryParse(deger, out sayi)) return deger + " " + birim;
        return deger;
    }

    /// <summary>Boş değerleri "—" olarak, dolu değerleri kodlanmış biçimde yazar.</summary>
    private string D(string deger)
    {
        if (string.IsNullOrEmpty(deger) || deger.Trim().Length == 0)
            return "<span class=\"bosdeger\">—</span>";
        return Server.HtmlEncode(deger.Trim()).Replace("\n", "<br />");
    }
}
