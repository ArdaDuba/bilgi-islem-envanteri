using System;
using System.Security.Principal;
using System.Web;
using System.Web.UI;

public partial class SiteMaster : MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // MasterPage'de "User" ozelligi yoktur; kimlik Context.User uzerinden alinir.
        IPrincipal kullaniciKimligi = Context.User;
        if (kullaniciKimligi == null || kullaniciKimligi.Identity == null ||
            !kullaniciKimligi.Identity.IsAuthenticated)
            return;

        string kullaniciAdi = kullaniciKimligi.Identity.Name;
        Kullanici k = KullaniciDepo.Getir(kullaniciAdi);
        string ad = (k != null && !string.IsNullOrEmpty(k.AdSoyad)) ? k.AdSoyad : kullaniciAdi;

        // Yazilimlar sekmesi tum kullanicilarda gorunur (Bilgisayarlar'in solunda);
        // ekleme/duzenleme/silme ise yalnizca yoneticide yapilabilir.
        litYazilimMenu.Text = "<a href=\"" + ResolveUrl("~/Yazilimlar.aspx") + "\">Yazılımlar</a>";

        string html = "<span class=\"oturum-ad\">" + Server.HtmlEncode(ad) + "</span>";
        if (k != null && k.YoneticiMi)
            html += "<a href=\"" + ResolveUrl("~/Kullanicilar.aspx") + "\">Kullanıcılar</a>";
        html += "<a href=\"" + ResolveUrl("~/Parola.aspx") + "\">Parola</a>";
        html += "<a href=\"" + ResolveUrl("~/Cikis.aspx") + "\">Çıkış</a>";
        litKullanici.Text = html;
    }
}
