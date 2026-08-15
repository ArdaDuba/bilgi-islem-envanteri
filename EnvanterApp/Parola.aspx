<%@ Page Language="C#" MasterPageFile="~/Site.master" CodeFile="Parola.aspx.cs" Inherits="Parola_Page" %>

<asp:Content ContentPlaceHolderID="icerik" runat="server">
    <h1>Parola Değiştir</h1>

    <asp:Panel ID="pnlUyari" runat="server" Visible="false" CssClass="hata">
        <asp:Literal ID="litUyari" runat="server" />
    </asp:Panel>

    <div class="kart" style="max-width:520px;">
        <div class="form-izgara">
            <div class="alan genis">
                <label for="<%= txtEski.ClientID %>">Mevcut parola</label>
                <asp:TextBox ID="txtEski" runat="server" TextMode="Password" MaxLength="100" />
            </div>
            <div class="alan genis">
                <label for="<%= txtYeni.ClientID %>">Yeni parola</label>
                <asp:TextBox ID="txtYeni" runat="server" TextMode="Password" MaxLength="100" />
                <span class="ipucu">En az 8 karakter, büyük harf, küçük harf ve rakam içermeli.</span>
            </div>
            <div class="alan genis">
                <label for="<%= txtYeni2.ClientID %>">Yeni parola (tekrar)</label>
                <asp:TextBox ID="txtYeni2" runat="server" TextMode="Password" MaxLength="100" />
            </div>
        </div>
        <div class="form-dugmeler">
            <asp:Button ID="btnKaydet" runat="server" CssClass="btn btn-ana" Text="Parolayı Değiştir"
                        OnClick="btnKaydet_Click" />
        </div>
    </div>
</asp:Content>
