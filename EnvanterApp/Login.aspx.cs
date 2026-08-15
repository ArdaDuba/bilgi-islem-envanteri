using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;

/// <summary>
/// Giris ekrani. ViewState/EventValidation KULLANILMAZ; kimlik bilgileri
/// dogrudan Request.Form'dan okunur. Boylece machineKey ne durumda olursa
/// olsun "ViewState MAC dogrulamasi basarisiz" hatasi olusmaz.
/// </summary>
public partial class Login_Page : Page
{
    protected bool HataVar;
    protected string HataMetni = "";
    protected string SonKullanici = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        // Zaten giris yapmissa listeye don
        if (Request.IsAuthenticated)
        {
            Git(GuvenliDonus());
            return;
        }

        if (!string.Equals(Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
            return;

        string kullanici = (Request.Form["k"] ?? "").Trim();
        string parola = Request.Form["p"] ?? "";
        SonKullanici = Server.HtmlEncode(kullanici);

        if (kullanici.Length == 0 || parola.Length == 0)
        {
            Hata("Kullanıcı adı ve parola girin.");
            return;
        }

        GirisSonucu sonuc;
        try
        {
            sonuc = KullaniciDepo.Giris(kullanici, parola);
        }
        catch (Exception)
        {
            // Kullanıcı dosyası yazılamıyorsa (izin) buraya düşer
            Hata("Giriş sırasında bir hata oluştu. Sunucu yöneticisine bildirin " +
                 "(App_Data klasörü yazılabilir olmalı).");
            return;
        }

        if (sonuc == GirisSonucu.Kilitli)
        {
            Hata("Çok fazla hatalı deneme. Hesap " + KullaniciDepo.KilitDakika +
                 " dakika süreyle kilitlendi.");
            return;
        }

        if (sonuc == GirisSonucu.Basarisiz)
        {
            Hata("Kullanıcı adı veya parola hatalı.");
            return;
        }

        // Oturum sabitlemeye karsi eski oturumu bosalt, sonra kimlik cerezi ver
        Session.Clear();
        Session.Abandon();
        FormsAuthentication.SetAuthCookie(kullanici, false);

        if (sonuc == GirisSonucu.ParolaDegistir)
        {
            Git(ResolveUrl("~/Parola.aspx?ilk=1"));
            return;
        }
        Git(GuvenliDonus());
    }

    /// <summary>ReturnUrl yalnizca bu uygulama icindeki bir adres olabilir.</summary>
    private string GuvenliDonus()
    {
        string donus = Request.QueryString["ReturnUrl"];
        if (!string.IsNullOrEmpty(donus) &&
            donus.StartsWith("/") && !donus.StartsWith("//") && donus.IndexOf(':') < 0)
            return donus;
        return ResolveUrl("~/Default.aspx");
    }

    private void Hata(string metin)
    {
        HataVar = true;
        HataMetni = Server.HtmlEncode(metin);
    }

    private void Git(string url)
    {
        Response.Redirect(url, false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
