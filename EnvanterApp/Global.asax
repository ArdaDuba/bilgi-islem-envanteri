<%@ Application Language="C#" %>
<script runat="server">
    /// <summary>
    /// defaultDocument Web.config'ten cikarildigi icin kok adres ("/") elle
    /// yonlendirilir. Boylece http://sunucu/ dogrudan uygulamaya girer.
    /// </summary>
    void Application_BeginRequest(object sender, EventArgs e)
    {
        string yol = Request.Url.AbsolutePath;
        if (yol == "/" || yol.EndsWith("/", StringComparison.Ordinal) && yol.Length <= Request.ApplicationPath.Length + 1)
        {
            Response.Redirect(ResolveAppUrl("Default.aspx"), false);
            CompleteRequest();
        }
    }

    private string ResolveAppUrl(string sayfa)
    {
        string kok = Request.ApplicationPath ?? "/";
        if (!kok.EndsWith("/")) kok += "/";
        return kok + sayfa;
    }

    /// <summary>
    /// Her sayfaya ViewStateUserKey atanir; boylece baska bir kullanicinin
    /// ViewState'i ile CSRF denemesi (one-click attack) engellenir.
    /// </summary>
    void Application_PreRequestHandlerExecute(object sender, EventArgs e)
    {
        System.Web.UI.Page sayfa = Context.CurrentHandler as System.Web.UI.Page;
        if (sayfa == null) return;

        if (Context.User != null && Context.User.Identity.IsAuthenticated)
            sayfa.ViewStateUserKey = Context.User.Identity.Name;
        else if (Session != null)
            sayfa.ViewStateUserKey = Session.SessionID;
    }

    /// <summary>Kullanicinin rolunu her istekte kimlige ekler.</summary>
    void Application_PostAuthenticateRequest(object sender, EventArgs e)
    {
        if (Context.User == null || !Context.User.Identity.IsAuthenticated) return;

        Kullanici k = KullaniciDepo.Getir(Context.User.Identity.Name);
        if (k == null || !k.Aktif)
        {
            System.Web.Security.FormsAuthentication.SignOut();
            Context.User = new System.Security.Principal.GenericPrincipal(
                new System.Security.Principal.GenericIdentity(""), new string[0]);
            return;
        }

        Context.User = new System.Security.Principal.GenericPrincipal(
            Context.User.Identity, new string[] { k.Rol });
    }
</script>
