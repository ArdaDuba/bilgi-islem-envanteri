<%@ Page Language="C#" MasterPageFile="~/Site.master" CodeFile="Yazilimlar.aspx.cs" Inherits="Yazilimlar_Page" %>

<asp:Content ContentPlaceHolderID="icerik" runat="server">

    <div style="display:flex; align-items:center; justify-content:space-between; gap:12px; flex-wrap:wrap;">
        <h1 style="margin:0;">Yazılımlar</h1>
        <span style="display:flex; gap:8px; flex-wrap:wrap;">
            <asp:HyperLink ID="lnkCsv" runat="server" CssClass="btn"
                           NavigateUrl="~/Disari.ashx?mod=yazilim" Text="CSV indir" />
            <asp:HyperLink ID="lnkYeni" runat="server" CssClass="btn btn-ana"
                           NavigateUrl="~/YazilimDuzenle.aspx" Text="+ Yeni Yazılım" />
        </span>
    </div>
    <p style="margin:6px 0 14px; color:#7b8794;">
        <asp:Literal ID="litOzet" runat="server" />
    </p>

    <asp:Repeater ID="rptYazilimlar" runat="server" OnItemCommand="rptYazilimlar_Command">
        <HeaderTemplate>
            <table class="liste">
                <colgroup>
                    <col style="width:16%" /><col style="width:12%" /><col style="width:11%" />
                    <col style="width:10%" /><col style="width:9%" /><col style="width:9%" />
                    <col style="width:9%" /><col style="width:7%" /><col style="width:11%" />
                    <col style="width:6%" />
                </colgroup>
                <tr>
                    <th>Yazılım Adı</th>
                    <th>Firma</th>
                    <th>İlgili Kişi</th>
                    <th>Firma Telefon</th>
                    <th>Lisans Başlangıç</th>
                    <th>Lisans Bitiş</th>
                    <th>Kalan Süre</th>
                    <th>Durum</th>
                    <th>Not</th>
                    <th></th>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td class="bolum"><%# Yaz(Eval("Ad")) %></td>
                <td><%# Yaz(Eval("Firma")) %></td>
                <td><%# Yaz(Eval("IlgiliKisi")) %></td>
                <td class="tek"><%# Yaz(Eval("Telefon")) %></td>
                <td><%# Tarih(Eval("BaslangicTarihi")) %></td>
                <td><%# Tarih(Eval("BitisTarihi")) %></td>
                <td><%# KalanHtml(Eval("KalanGun")) %></td>
                <td><%# DurumHtml(Eval("Durum")) %></td>
                <td class="yazilim-not"><%# Yaz(Eval("Notlar")) %></td>
                <td>
                    <span class="islem-eylem" style="justify-content:flex-end;">
                        <asp:HyperLink runat="server" Text="düzenle" Visible='<%# Yonetici %>'
                                       NavigateUrl='<%# DuzenleLinki(Eval("Id")) %>' />
                        <asp:LinkButton runat="server" CssClass="islem-sil" CommandName="sil"
                                        CommandArgument='<%# Eval("Id") %>' Text="sil"
                                        Visible='<%# Yonetici %>'
                                        OnClientClick="return confirm('Bu yazılım kaydı silinecek. Onaylıyor musunuz?');" />
                    </span>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate></table></FooterTemplate>
    </asp:Repeater>

    <asp:Panel ID="pnlBos" runat="server" Visible="false" CssClass="bos">
        Henüz yazılım kaydı yok. Sağ üstteki “+ Yeni Yazılım” ile ekleyebilirsiniz.
    </asp:Panel>

</asp:Content>
