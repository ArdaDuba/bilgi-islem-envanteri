<%@ Page Language="C#" MasterPageFile="~/Site.master" CodeFile="Ozet.aspx.cs" Inherits="Ozet_Page" %>

<asp:Content ContentPlaceHolderID="icerik" runat="server">

    <h1>Sayım / Özet</h1>
    <p style="margin:0 0 14px; color:#7b8794;">
        <asp:Literal ID="litOzet" runat="server" />
    </p>

    <div class="araclar">
        <asp:DropDownList ID="ddlTur" runat="server">
            <asp:ListItem Value="Bilgisayar" Text="Bilgisayarlar" />
            <asp:ListItem Value="Yazici" Text="Yazıcılar" />
            <asp:ListItem Value="Monitor" Text="Monitörler" />
            <asp:ListItem Value="" Text="Tüm cihazlar" />
        </asp:DropDownList>
        <span style="color:#52606d;">neye göre:</span>
        <asp:DropDownList ID="ddlAlan" runat="server" DataTextField="Etiket" DataValueField="Alan" />
        <asp:DropDownList ID="ddlDepartman" runat="server">
            <asp:ListItem Value="" Text="Tüm bölümler" />
        </asp:DropDownList>
        <asp:TextBox ID="txtArama" runat="server" placeholder="Ara" />
        <asp:Button ID="btnGoster" runat="server" CssClass="btn btn-ana" Text="Say" OnClick="btnGoster_Click" />
        <asp:HyperLink ID="lnkListe" runat="server" CssClass="btn" Text="Listeye dön" />
    </div>

    <div class="ozet-sarma">
        <asp:Repeater ID="rptOzet" runat="server" OnItemDataBound="rptOzet_ItemDataBound">
            <HeaderTemplate>
                <table class="liste ozet-tablo">
                    <tr>
                        <th><asp:Literal ID="litAlanBasligi" runat="server" /></th>
                        <th style="width:110px;">Adet</th>
                        <th style="width:45%;">Dağılım</th>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr class="tiklanabilir">
                    <td class="bolum"><a href='<%# DegerLinki(Eval("Deger"), Eval("Bos")) %>'><%# Yaz(Eval("Deger")) %></a></td>
                    <td class="adet"><%# Eval("Adet") %></td>
                    <td><div class="cubuk"><span style='<%# CubukStili(Eval("Adet")) %>'></span></div></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>

        <div class="kart ozet-toplam">
            <asp:Literal ID="litToplam" runat="server" />
        </div>
    </div>

    <asp:Panel ID="pnlBos" runat="server" Visible="false" CssClass="bos">
        Sayılacak kayıt bulunamadı.
    </asp:Panel>

    <script type="text/javascript">
        (function () {
            var satirlar = document.getElementsByTagName('tr');
            for (var i = 0; i < satirlar.length; i++) {
                if (satirlar[i].className !== 'tiklanabilir') continue;
                (function (tr) {
                    var baglanti = tr.getElementsByTagName('a')[0];
                    if (!baglanti) return;
                    tr.onclick = function (olay) {
                        var hedef = (olay || window.event).target || (olay || window.event).srcElement;
                        if (hedef && hedef.tagName === 'A') return;
                        location.href = baglanti.href;
                    };
                })(satirlar[i]);
            }
        })();
    </script>

</asp:Content>
