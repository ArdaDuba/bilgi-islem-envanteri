using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;

public partial class Cikis_Page : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        FormsAuthentication.SignOut();
        Session.Clear();
        Session.Abandon();

        // Oturum cerezini de gecersiz kil
        if (Request.Cookies["ASP.NET_SessionId"] != null)
        {
            HttpCookie c = new HttpCookie("ASP.NET_SessionId", "");
            c.Expires = DateTime.Now.AddDays(-1);
            c.HttpOnly = true;
            Response.Cookies.Add(c);
        }

        Response.Redirect(ResolveUrl("~/Login.aspx"), false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
