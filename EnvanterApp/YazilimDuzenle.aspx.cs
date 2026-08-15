using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>Yazilim ekle/duzenle formu — yalnizca yoneticiler erisebilir.</summary>
public partial class YazilimDuzenle_Page : Page
{
    private int _id;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!YoneticiMi())
        {
            Response.Redirect(ResolveUrl("~/Default.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        int.TryParse(Request.QueryString["id"], out _id);

        if (!IsPostBack && _id > 0)
        {
            Yazilim y = YazilimDepo.Getir(_id);
            if (y == null)
            {
                Response.Redirect(ResolveUrl("~/Yazilimlar.aspx"), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            litBaslik.Text = "Yazılımı Düzenle";
            Doldur(y);
        }
    }

    private static bool YoneticiMi()
    {
        Kullanici ben = KullaniciDepo.Getir(HttpContext.Current.User.Identity.Name);
        return ben != null && ben.YoneticiMi;
    }

    private void Doldur(Yazilim y)
    {
        txtAd.Text = y.Ad;
        txtFirma.Text = y.Firma;
        txtIlgili.Text = y.IlgiliKisi;
        txtTelefon.Text = y.Telefon;
        txtBaslangic.Text = Cihaz.TarihIso(y.BaslangicTarihi);
        txtBitis.Text = Cihaz.TarihIso(y.BitisTarihi);
        Sec(ddlDurum, y.AktifMi ? "Aktif" : "Pasif");
        txtNotlar.Text = y.Notlar;
    }

    private static void Sec(DropDownList liste, string deger)
    {
        ListItem oge = liste.Items.FindByValue(deger ?? "");
        if (oge != null) { liste.ClearSelection(); oge.Selected = true; }
    }

    protected void btnKaydet_Click(object sender, EventArgs e)
    {
        if (!YoneticiMi())
        {
            Response.Redirect(ResolveUrl("~/Default.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        string ad = txtAd.Text.Trim();
        if (ad.Length == 0)
        {
            pnlHata.Visible = true;
            litHata.Text = "Yazılım adı boş bırakılamaz.";
            return;
        }

        Yazilim y = _id > 0 ? YazilimDepo.Getir(_id) : new Yazilim();
        if (y == null)
        {
            Response.Redirect(ResolveUrl("~/Yazilimlar.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        y.Ad = ad;
        y.Firma = txtFirma.Text.Trim();
        y.IlgiliKisi = txtIlgili.Text.Trim();
        y.Telefon = txtTelefon.Text.Trim();
        y.BaslangicTarihi = Cihaz.TarihIso(txtBaslangic.Text);
        y.BitisTarihi = Cihaz.TarihIso(txtBitis.Text);
        y.Durum = ddlDurum.SelectedValue;
        y.Notlar = txtNotlar.Text.Trim();

        if (_id > 0) YazilimDepo.Guncelle(y);
        else YazilimDepo.Ekle(y);

        Response.Redirect(ResolveUrl("~/Yazilimlar.aspx"), false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
