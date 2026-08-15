using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>Kullanici yonetimi — yalnizca yonetici rolu erisebilir.</summary>
public partial class Kullanicilar_Page : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Kullanici ben = KullaniciDepo.Getir(User.Identity.Name);
        if (ben == null || !ben.YoneticiMi)
        {
            Response.Redirect(ResolveUrl("~/Default.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (!IsPostBack) Listele();
    }

    private void Listele()
    {
        rptKullanicilar.DataSource = KullaniciDepo.Hepsi();
        rptKullanicilar.DataBind();
    }

    protected void btnEkle_Click(object sender, EventArgs e)
    {
        string ad = txtKullanici.Text.Trim();
        if (ad.Length < 3)
        {
            Mesaj("Kullanıcı adı en az 3 karakter olmalı.");
            return;
        }

        string gecici = KullaniciDepo.Ekle(ad, txtAdSoyad.Text.Trim(), ddlRol.SelectedValue);
        if (gecici == null)
        {
            Mesaj("Bu kullanıcı adı zaten var.");
            return;
        }

        txtKullanici.Text = ""; txtAdSoyad.Text = "";
        Mesaj("Kullanıcı oluşturuldu. Geçici parola: " + gecici +
              "  (kullanıcı ilk girişte değiştirecek)");
        Listele();
    }

    protected void rptKullanicilar_Command(object sender, RepeaterCommandEventArgs e)
    {
        string ad = Convert.ToString(e.CommandArgument);
        Kullanici k = KullaniciDepo.Getir(ad);
        if (k == null) return;

        bool sonYonetici = k.YoneticiMi && k.Aktif && KullaniciDepo.AktifYoneticiSayisi() <= 1;

        if (e.CommandName == "sifirla")
        {
            string gecici = KullaniciDepo.ParolaSifirla(ad);
            Mesaj(ad + " için geçici parola: " + gecici);
        }
        else if (e.CommandName == "durum")
        {
            if (k.Aktif && sonYonetici) { Mesaj("Son aktif yönetici pasifleştirilemez."); Listele(); return; }
            KullaniciDepo.DurumDegistir(ad, !k.Aktif);
        }
        else if (e.CommandName == "rol")
        {
            // Son aktif yöneticinin yetkisi düşürülemez (sistemde yönetici kalmalı)
            if (k.YoneticiMi && sonYonetici) { Mesaj("Son aktif yöneticinin yetkisi düşürülemez."); Listele(); return; }
            string yeniRol = k.YoneticiMi ? Roller.Kullanici : Roller.Yonetici;
            KullaniciDepo.RolDegistir(ad, yeniRol);
            Mesaj(ad + " artık " + Roller.Etiket(yeniRol) + ".");
        }
        else if (e.CommandName == "sil")
        {
            if (string.Equals(ad, User.Identity.Name, StringComparison.OrdinalIgnoreCase))
            { Mesaj("Kendi hesabınızı silemezsiniz."); Listele(); return; }
            if (sonYonetici) { Mesaj("Son aktif yönetici silinemez."); Listele(); return; }
            KullaniciDepo.Sil(ad);
        }
        Listele();
    }

    private void Mesaj(string metin)
    {
        pnlMesaj.Visible = true;
        litMesaj.Text = Server.HtmlEncode(metin);
    }

    protected string Yaz(object d)
    {
        string s = Convert.ToString(d);
        if (string.IsNullOrEmpty(s) || s.Trim().Length == 0) return "<span class=\"bosdeger\">—</span>";
        return Server.HtmlEncode(s.Trim());
    }

    protected string Rol(object d)
    {
        return Server.HtmlEncode(Roller.Etiket(Convert.ToString(d)));
    }

    protected string Durum(object aktif, object kilitli)
    {
        if (Convert.ToBoolean(kilitli)) return "<span class=\"rozet arizali\">Kilitli</span>";
        if (Convert.ToBoolean(aktif)) return "<span class=\"rozet aktif\">Aktif</span>";
        return "<span class=\"rozet hurda\">Pasif</span>";
    }
}
