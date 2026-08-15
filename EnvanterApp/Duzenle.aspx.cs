using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Duzenle_Page : Page
{
    private int _id;

    protected void Page_Load(object sender, EventArgs e)
    {
        int.TryParse(Request.QueryString["id"], out _id);

        if (!IsPostBack)
        {
            foreach (string d in Durumlar.Hepsi)
                ddlDurum.Items.Add(new ListItem(d, d));

            TurleriYukle();
            BolumleriYukle();
            TipVerisiniYaz();
            BagliCihazlariYukle();

            if (_id > 0)
            {
                Cihaz c = Depo.Getir(_id);
                if (c == null)
                {
                    Response.Redirect(ResolveUrl("~/Default.aspx"), false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                litBaslik.Text = "Cihazı Düzenle";
                lnkVazgec.NavigateUrl = ResolveUrl("~/Detay.aspx?id=") + c.Id;
                Doldur(c);
            }
            else
            {
                // Yeni kayıt: listede hangi sekme/bölüm açıksa onunla başlasın.
                string tur = Request.QueryString["tur"];
                if (!string.IsNullOrEmpty(tur)) Sec(ddlTur, tur);
                Sec(ddlDepartman, (Request.QueryString["bolum"] ?? "").Trim());
            }
        }
    }

    /// <summary>
    /// Tür listesi: sabit türler + daha önce eklenmiş kullanıcı türleri,
    /// en sonda "+ Yeni tür ekle…" seçeneği.
    /// </summary>
    private void TurleriYukle()
    {
        foreach (string t in Depo.KullanilanTurler())
            ddlTur.Items.Add(new ListItem(Turler.Etiket(t), t));
        ddlTur.Items.Add(new ListItem("+ Yeni tür ekle…", YeniTurSecenegi));
    }

    private const string YeniSecenek = "__yeni__";
    private const string YeniTurSecenegi = YeniSecenek;
    private string _seciliTip = "";

    /// <summary>Bölüm açılır listesi + "yeni bölüm ekle" seçeneği.</summary>
    private void BolumleriYukle()
    {
        ddlDepartman.Items.Add(new ListItem("— Bölüm seçin —", ""));
        foreach (string b in Depo.Departmanlar())
            ddlDepartman.Items.Add(new ListItem(b, b));
        ddlDepartman.Items.Add(new ListItem("+ Yeni bölüm ekle…", YeniSecenek));
    }

    /// <summary>
    /// Her türün cihaz tipleri JavaScript'e aktarılır; tür değişince cihaz tipi
    /// açılır listesi buradan yeniden doldurulur (yazıcıda yazıcı tipleri,
    /// bilgisayarda masaüstü/laptop).
    /// </summary>
    private void TipVerisiniYaz()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("<script type=\"text/javascript\">var TIPLER={");
        bool ilk = true;
        foreach (string tur in Depo.KullanilanTurler())
        {
            if (!ilk) sb.Append(",");
            ilk = false;
            sb.Append("\"").Append(JsKacir(tur)).Append("\":[");
            bool ilkTip = true;
            foreach (string t in Depo.CihazTipleri(tur))
            {
                if (!ilkTip) sb.Append(",");
                ilkTip = false;
                sb.Append("\"").Append(JsKacir(t)).Append("\"");
            }
            sb.Append("]");
        }
        sb.Append("};var SECILI_TIP=\"").Append(JsKacir(_seciliTip)).Append("\";</script>");
        litTipVerisi.Text = sb.ToString();
    }

    /// <summary>JavaScript metni icin tirnak ve ozel karakter kacisi.</summary>
    private static string JsKacir(string metin)
    {
        if (string.IsNullOrEmpty(metin)) return "";
        return metin.Replace("\\", "\\\\").Replace("\"", "\\\"")
                    .Replace("<", "\\u003c").Replace(">", "\\u003e")
                    .Replace("\r", "").Replace("\n", " ");
    }

    /// <summary>Monitör/yazıcının bağlanabileceği bilgisayarlar.</summary>
    private void BagliCihazlariYukle()
    {
        ddlBagliCihaz.Items.Add(new ListItem("— Boşta (hiçbir cihaza bağlı değil) —", "0"));
        foreach (Cihaz c in Depo.BaglanabilirCihazlar())
        {
            string etiket = c.GorunenAd;
            if (!string.IsNullOrEmpty(c.Departman)) etiket = c.Departman + " › " + etiket;
            ddlBagliCihaz.Items.Add(new ListItem(etiket, c.Id.ToString()));
        }
    }

    private void Doldur(Cihaz c)
    {
        Sec(ddlDepartman, c.Departman);
        _seciliTip = c.CihazTipi ?? "";
        txtAd.Text = c.Ad;
        Sec(ddlTur, c.Tur);
        Sec(ddlDurum, string.IsNullOrEmpty(c.Durum) ? Durumlar.Aktif : c.Durum);
        txtNetAdi.Text = c.NetAdi;
        txtKullanici.Text = c.Kullanici;
        txtMarka.Text = c.Marka;
        txtModel.Text = c.Model;
        txtSeriNo.Text = c.SeriNo;

        txtIslemci.Text = c.Islemci;
        txtRam.Text = c.Ram;
        txtHdd.Text = c.Hdd;
        txtIp.Text = c.IpAdresi;

        txtOs.Text = c.IsletimSistemi;
        txtLisansTuru.Text = c.LisansTuru;
        txtUrunNo.Text = c.UrunNumarasi;
        txtOffice.Text = c.Office;
        txtOfficeKey.Text = c.OfficeAnahtari;

        txtSiyah.Text = c.SiyahKartus;
        txtRenkli.Text = c.RenkliKartus;
        txtToner.Text = c.Toner;

        txtInc.Text = c.Inc;
        Sec(ddlBagliCihaz, c.BagliCihazId.ToString());

        txtFatura.Text = c.FaturaNo;
        txtTarih.Text = c.AlisTarihi;
        txtFirma.Text = c.Firma;
        txtNotlar.Text = c.Notlar;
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

    protected void btnKaydet_Click(object sender, EventArgs e)
    {
        string ad = txtAd.Text.Trim();

        // "+ Yeni ... ekle…" seçiliyse değer yandaki kutudan gelir
        string bolum = ddlDepartman.SelectedValue;
        if (bolum == YeniSecenek)
        {
            bolum = txtYeniBolum.Text.Trim();
            if (bolum.Length == 0)
            {
                pnlHata.Visible = true;
                litHata.Text = "Yeni bölüm seçtiniz ama bölüm adını yazmadınız.";
                return;
            }
        }

        string tur = ddlTur.SelectedValue;
        if (tur == YeniSecenek)
        {
            tur = txtYeniTur.Text.Trim();
            if (tur.Length == 0)
            {
                pnlHata.Visible = true;
                litHata.Text = "Yeni tür seçtiniz ama tür adını yazmadınız.";
                return;
            }
        }

        string cihazTipi = Request.Form[ddlCihazTipi.UniqueID];   // liste JS ile dolduğu için formdan okunur
        if (cihazTipi == null) cihazTipi = "";
        cihazTipi = cihazTipi.Trim();
        if (cihazTipi == YeniSecenek)
        {
            cihazTipi = txtYeniTip.Text.Trim();
            if (cihazTipi.Length == 0)
            {
                pnlHata.Visible = true;
                litHata.Text = "Yeni cihaz tipi seçtiniz ama tip adını yazmadınız.";
                return;
            }
        }

        if (ad.Length == 0 || bolum.Length == 0)
        {
            pnlHata.Visible = true;
            litHata.Text = (ad.Length == 0 && bolum.Length == 0)
                ? "Bölüm ve cihaz adı alanları boş bırakılamaz."
                : (ad.Length == 0 ? "Cihaz adı alanı boş bırakılamaz."
                                  : "Bölüm alanı boş bırakılamaz.");
            return;
        }

        Cihaz c = _id > 0 ? Depo.Getir(_id) : new Cihaz();
        if (c == null)
        {
            Response.Redirect(ResolveUrl("~/Default.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        c.Departman = bolum;
        c.Ad = ad;
        c.Tur = tur;
        c.Durum = ddlDurum.SelectedValue;
        c.NetAdi = txtNetAdi.Text.Trim();
        c.Kullanici = txtKullanici.Text.Trim();
        c.Marka = txtMarka.Text.Trim();
        c.Model = txtModel.Text.Trim();
        c.SeriNo = txtSeriNo.Text.Trim();

        c.Islemci = txtIslemci.Text.Trim();
        c.Ram = txtRam.Text.Trim();
        c.Hdd = txtHdd.Text.Trim();
        c.IpAdresi = txtIp.Text.Trim();

        c.IsletimSistemi = txtOs.Text.Trim();
        c.LisansTuru = txtLisansTuru.Text.Trim();
        c.UrunNumarasi = txtUrunNo.Text.Trim();
        c.Office = txtOffice.Text.Trim();
        c.OfficeAnahtari = txtOfficeKey.Text.Trim();

        c.CihazTipi = cihazTipi;
        c.SiyahKartus = txtSiyah.Text.Trim();
        c.RenkliKartus = txtRenkli.Text.Trim();
        c.Toner = txtToner.Text.Trim();

        c.Inc = txtInc.Text.Trim();

        // Bağlı cihaz yalnızca monitör ve yazıcılar için anlamlı
        int bagli = 0;
        int.TryParse(ddlBagliCihaz.SelectedValue, out bagli);
        c.BagliCihazId = c.BagliCihazTutar ? bagli : 0;

        c.FaturaNo = txtFatura.Text.Trim();
        c.AlisTarihi = txtTarih.Text.Trim();
        c.Firma = txtFirma.Text.Trim();
        c.Notlar = txtNotlar.Text.Trim();

        int id;
        if (_id > 0)
        {
            Depo.Guncelle(c);
            id = c.Id;
        }
        else
        {
            id = Depo.Ekle(c);
        }

        Response.Redirect(ResolveUrl("~/Detay.aspx?id=") + id, false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
