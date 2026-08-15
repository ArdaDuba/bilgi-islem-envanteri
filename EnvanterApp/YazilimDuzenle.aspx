<%@ Page Language="C#" MasterPageFile="~/Site.master" CodeFile="YazilimDuzenle.aspx.cs" Inherits="YazilimDuzenle_Page" %>

<asp:Content ContentPlaceHolderID="icerik" runat="server">

    <h1><asp:Literal ID="litBaslik" runat="server" Text="Yeni Yazılım" /></h1>

    <asp:Panel ID="pnlHata" runat="server" Visible="false" CssClass="hata">
        <asp:Literal ID="litHata" runat="server" />
    </asp:Panel>

    <div class="kart">
        <h2 style="margin-top:0;">Yazılım Bilgileri</h2>
        <div class="form-izgara">
            <div class="alan">
                <label for="<%= txtAd.ClientID %>">Yazılım Adı *</label>
                <asp:TextBox ID="txtAd" runat="server" MaxLength="120" />
            </div>
            <div class="alan">
                <label for="<%= txtFirma.ClientID %>">Firma</label>
                <asp:TextBox ID="txtFirma" runat="server" MaxLength="120" />
            </div>
            <div class="alan">
                <label for="<%= txtIlgili.ClientID %>">İlgili Kişi</label>
                <asp:TextBox ID="txtIlgili" runat="server" MaxLength="80" />
            </div>
            <div class="alan">
                <label for="<%= txtTelefon.ClientID %>">Firma Telefon</label>
                <asp:TextBox ID="txtTelefon" runat="server" MaxLength="40" />
            </div>
            <div class="alan">
                <label for="<%= txtBaslangic.ClientID %>">Lisans Başlangıç Tarihi</label>
                <asp:TextBox ID="txtBaslangic" runat="server" TextMode="Date" />
            </div>
            <div class="alan">
                <label for="<%= txtBitis.ClientID %>">Lisans Bitiş Tarihi</label>
                <asp:TextBox ID="txtBitis" runat="server" TextMode="Date" />
            </div>
            <div class="alan">
                <label for="<%= ddlDurum.ClientID %>">Durum</label>
                <asp:DropDownList ID="ddlDurum" runat="server">
                    <asp:ListItem Value="Aktif" Text="Aktif" />
                    <asp:ListItem Value="Pasif" Text="Pasif" />
                </asp:DropDownList>
            </div>
            <div class="alan genis">
                <label for="<%= txtNotlar.ClientID %>">Notlar</label>
                <asp:TextBox ID="txtNotlar" runat="server" TextMode="MultiLine" />
            </div>
        </div>

        <div class="form-dugmeler">
            <asp:Button ID="btnKaydet" runat="server" CssClass="btn btn-ana" Text="Kaydet"
                        OnClick="btnKaydet_Click" />
            <asp:HyperLink ID="lnkVazgec" runat="server" CssClass="btn" Text="Vazgeç"
                           NavigateUrl="~/Yazilimlar.aspx" />
        </div>
    </div>

</asp:Content>
