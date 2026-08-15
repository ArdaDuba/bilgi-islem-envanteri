<%@ Page Language="C#" MasterPageFile="~/Site.master" CodeFile="Kullanicilar.aspx.cs" Inherits="Kullanicilar_Page" %>

<asp:Content ContentPlaceHolderID="icerik" runat="server">
    <h1>Kullanıcılar</h1>

    <asp:Panel ID="pnlMesaj" runat="server" Visible="false" CssClass="hata">
        <asp:Literal ID="litMesaj" runat="server" />
    </asp:Panel>

    <div class="kart">
        <h2 style="margin-top:0;">Yeni Kullanıcı</h2>
        <div class="form-izgara">
            <div class="alan">
                <label for="<%= txtKullanici.ClientID %>">Kullanıcı adı</label>
                <asp:TextBox ID="txtKullanici" runat="server" MaxLength="40" />
            </div>
            <div class="alan">
                <label for="<%= txtAdSoyad.ClientID %>">Ad soyad</label>
                <asp:TextBox ID="txtAdSoyad" runat="server" MaxLength="60" />
            </div>
            <div class="alan">
                <label for="<%= ddlRol.ClientID %>">Rol</label>
                <asp:DropDownList ID="ddlRol" runat="server">
                    <asp:ListItem Value="Kullanici" Text="Kullanıcı" />
                    <asp:ListItem Value="Yonetici" Text="Yönetici" />
                </asp:DropDownList>
            </div>
        </div>
        <div class="form-dugmeler">
            <asp:Button ID="btnEkle" runat="server" CssClass="btn btn-ana" Text="Kullanıcı Ekle"
                        OnClick="btnEkle_Click" />
        </div>
    </div>

    <asp:Repeater ID="rptKullanicilar" runat="server" OnItemCommand="rptKullanicilar_Command">
        <HeaderTemplate>
            <table class="liste">
                <tr>
                    <th>Kullanıcı Adı</th><th>Ad Soyad</th><th>Rol</th>
                    <th>Durum</th><th>Son Giriş</th><th></th>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td class="bolum"><%# Yaz(Eval("KullaniciAdi")) %></td>
                <td><%# Yaz(Eval("AdSoyad")) %></td>
                <td><%# Rol(Eval("Rol")) %></td>
                <td><%# Durum(Eval("Aktif"), Eval("Kilitli")) %></td>
                <td><%# Yaz(Eval("SonGiris")) %></td>
                <td>
                    <span class="islem-eylem" style="justify-content:flex-end;">
                        <asp:LinkButton runat="server" CommandName="rol" CommandArgument='<%# Eval("KullaniciAdi") %>'
                                        Text='<%# Convert.ToBoolean(Eval("YoneticiMi")) ? "kullanıcı yap" : "yönetici yap" %>'
                                        OnClientClick='<%# "return confirm(\"" + (Convert.ToBoolean(Eval("YoneticiMi")) ? Server.HtmlEncode(Convert.ToString(Eval("KullaniciAdi"))) + " kullanıcı (silme yetkisi olmayan) yapılacak." : Server.HtmlEncode(Convert.ToString(Eval("KullaniciAdi"))) + " yönetici (tam yetkili) yapılacak.") + " Onaylıyor musunuz?\");" %>' />
                        <asp:LinkButton runat="server" CommandName="sifirla" CommandArgument='<%# Eval("KullaniciAdi") %>'
                                        Text="parola sıfırla"
                                        OnClientClick="return confirm('Bu kullanıcıya yeni geçici parola verilecek. Onaylıyor musunuz?');" />
                        <asp:LinkButton runat="server" CommandName="durum" CommandArgument='<%# Eval("KullaniciAdi") %>'
                                        Text='<%# Convert.ToBoolean(Eval("Aktif")) ? "pasifleştir" : "aktifleştir" %>' />
                        <asp:LinkButton runat="server" CssClass="islem-sil" CommandName="sil"
                                        CommandArgument='<%# Eval("KullaniciAdi") %>' Text="sil"
                                        OnClientClick="return confirm('Kullanıcı silinecek. Onaylıyor musunuz?');" />
                    </span>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate></table></FooterTemplate>
    </asp:Repeater>
</asp:Content>
