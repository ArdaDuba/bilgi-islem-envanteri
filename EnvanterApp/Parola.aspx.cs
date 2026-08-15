using System;
using System.Web;
using System.Web.UI;

public partial class Parola_Page : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && Request.QueryString["ilk"] == "1")
            Uyari("İlk giriş: devam etmeden önce parolanızı değiştirmelisiniz.");
    }

    protected void btnKaydet_Click(object sender, EventArgs e)
    {
        string yeni = txtYeni.Text;

        if (yeni != txtYeni2.Text)
        {
            Uyari("Yeni parolalar birbiriyle uyuşmuyor.");
            return;
        }

        string kural = Guvenlik.ParolaKontrol(yeni);
        if (kural != null)
        {
            Uyari(kural);
            return;
        }

        if (string.Equals(yeni, txtEski.Text, StringComparison.Ordinal))
        {
            Uyari("Yeni parola eskisiyle aynı olamaz.");
            return;
        }

        if (!KullaniciDepo.ParolaDegistir(User.Identity.Name, txtEski.Text, yeni))
        {
            Uyari("Mevcut parolanız hatalı.");
            return;
        }

        Response.Redirect(ResolveUrl("~/Default.aspx"), false);
        Context.ApplicationInstance.CompleteRequest();
    }

    private void Uyari(string metin)
    {
        pnlUyari.Visible = true;
        litUyari.Text = Server.HtmlEncode(metin);
        txtEski.Text = ""; txtYeni.Text = ""; txtYeni2.Text = "";
    }
}
