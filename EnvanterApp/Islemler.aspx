<%@ Page Language="C#" MasterPageFile="~/Site.master" CodeFile="Islemler.aspx.cs" Inherits="Islemler_Page" %>

<asp:Content ContentPlaceHolderID="icerik" runat="server">

    <h1>İşlemler</h1>
    <p style="margin:0 0 14px; color:#7b8794;">
        <asp:Literal ID="litOzet" runat="server" />
    </p>

    <div class="araclar">
        <asp:TextBox ID="txtArama" runat="server"  />
        <span class="tarih-araligi">
            <label>Tarih:</label>
            <asp:TextBox ID="txtBas" runat="server" TextMode="Date" CssClass="tarih-kutu" />
            <span class="tarih-tire">—</span>
            <asp:TextBox ID="txtBit" runat="server" TextMode="Date" CssClass="tarih-kutu" />
        </span>
        <asp:DropDownList ID="ddlTur" runat="server">
            <asp:ListItem Value="" Text="Tüm cihazlar" />
            <asp:ListItem Value="Bilgisayar" Text="Bilgisayarlar" />
            <asp:ListItem Value="Yazici" Text="Yazıcılar" />
            <asp:ListItem Value="Monitor" Text="Monitörler" />
        </asp:DropDownList>
        <asp:DropDownList ID="ddlDepartman" runat="server">
            <asp:ListItem Value="" Text="Tüm bölümler" />
        </asp:DropDownList>
        <asp:Button ID="btnAra" runat="server" CssClass="btn btn-ana" Text="Ara" OnClick="btnAra_Click" />
        <asp:HyperLink ID="lnkCsv" runat="server" CssClass="btn" Text="CSV indir" />
        <asp:HyperLink ID="lnkTemizle" runat="server" CssClass="btn" NavigateUrl="~/Islemler.aspx"
                       Text="Tümünü göster" />
    </div>

    <asp:Repeater ID="rptIslemler" runat="server">
        <HeaderTemplate>
            <table class="liste islem-tablo">
                <colgroup>
                    <col style="width:9%" /><col style="width:14%" /><col style="width:16%" />
                    <col style="width:9%" /><col style="width:44%" /><col style="width:8%" />
                </colgroup>
                <tr>
                    <th>Tarih</th>
                    <th>Bölüm</th>
                    <th>Cihaz</th>
                    <th>Tür</th>
                    <th>Yapılan İşlem</th>
                    <th></th>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr class="tiklanabilir">
                <td class="islem-tarih-h"><%# Server.HtmlEncode(Cihaz.TarihGoster(Convert.ToString(Eval("Tarih")))) %></td>
                <td><%# Yaz(Eval("Departman")) %></td>
                <td class="bolum"><a href='<%# Detay(Eval("CihazId")) %>'><%# Yaz(Eval("CihazAdi")) %></a></td>
                <td><%# TurTip(Eval("Tur"), Eval("CihazTipi")) %></td>
                <td class="islem-metin"><%# Yaz(Eval("Aciklama")) %></td>
                <td><a class="islem-duzenle-btn" href='<%# DuzenleLinki(Eval("CihazId"), Eval("IslemId")) %>'>düzenle</a></td>
            </tr>
        </ItemTemplate>
        <FooterTemplate></table></FooterTemplate>
    </asp:Repeater>

    <div class="sayfalama">
        <asp:Literal ID="litSayfalama" runat="server" />
    </div>

    <asp:Panel ID="pnlBos" runat="server" Visible="false" CssClass="bos">
        Henüz işlem kaydı yok. Bir cihazın detay sayfasından "İşlem Ekle" ile kayıt girebilirsiniz.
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
