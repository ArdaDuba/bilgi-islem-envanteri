<%@ Page Language="C#" MasterPageFile="~/Site.master" CodeFile="Default.aspx.cs" Inherits="Default_Page" %>

<asp:Content ContentPlaceHolderID="icerik" runat="server">

    <h1><asp:Literal ID="litBaslik" runat="server" /></h1>
    <p style="margin:0 0 14px; color:#7b8794;">
        <asp:Literal ID="litOzet" runat="server" />
    </p>

    <div class="araclar">
        <asp:TextBox ID="txtArama" runat="server" placeholder="Ara" />
        <asp:DropDownList ID="ddlTur" runat="server">
            <asp:ListItem Value="" Text="Tüm cihazlar" />
            <asp:ListItem Value="Bilgisayar" Text="Bilgisayarlar" />
            <asp:ListItem Value="Yazici" Text="Yazıcılar" />
            <asp:ListItem Value="Monitor" Text="Monitörler" />
        </asp:DropDownList>
        <asp:DropDownList ID="ddlDepartman" runat="server">
            <asp:ListItem Value="" Text="Tüm bölümler" />
        </asp:DropDownList>
        <asp:DropDownList ID="ddlDurum" runat="server">
            <asp:ListItem Value="" Text="Tüm durumlar" />
        </asp:DropDownList>
        <asp:Button ID="btnAra" runat="server" CssClass="btn btn-ana" Text="Ara" OnClick="btnAra_Click" />
        <asp:HyperLink ID="lnkOzet" runat="server" CssClass="btn" Text="Sayım / Özet" />
        <asp:HyperLink ID="lnkCsv" runat="server" CssClass="btn" Text="CSV indir" />
    </div>

    <%-- Alan bazlı filtre: "siyah kartuşu 103 olanlar", "Ribbon kullananlar" ... --%>
    <div class="araclar suzgec">
        <span class="suzgec-etiket">Süz:</span>
        <asp:DropDownList ID="ddlAlan" runat="server" AutoPostBack="true"
                          OnSelectedIndexChanged="ddlAlan_Changed"
                          DataTextField="Etiket" DataValueField="Alan" />
        <span class="suzgec-esittir">=</span>
        <asp:DropDownList ID="ddlDeger" runat="server" AutoPostBack="true"
                          OnSelectedIndexChanged="ddlDeger_Changed" />
        <asp:Literal ID="litAktifSuzgec" runat="server" />
        <asp:HyperLink ID="lnkTemizle" runat="server" CssClass="btn" NavigateUrl="~/Default.aspx"
                       Text="Tümünü göster" />
    </div>

    <%-- ---------------- Bilgisayarlar: bölüm bölüm ---------------- --%>
    <asp:Repeater ID="rptPc" runat="server">
        <ItemTemplate>
            <div class="bolum-blok">
                <h2 class="bolum-basligi">
                    <a href='<%# BolumLinki(Eval("Ad")) %>'><%# Yaz(Eval("Ad")) %></a>
                    <span class="bolum-adet"><%# Eval("Adet") %> cihaz</span>
                </h2>
                <asp:Repeater runat="server" DataSource='<%# Eval("Cihazlar") %>'>
                    <HeaderTemplate>
                        <table class="liste">
                            <colgroup>
                                <col style="width:13%" /><col style="width:11%" /><col style="width:10%" />
                                <col style="width:4%" /><col style="width:7%" /><col style="width:8%" />
                                <col style="width:10%" /><col style="width:8%" /><col style="width:5%" />
                                <col style="width:5%" /><col style="width:13%" /><col style="width:6%" />
                            </colgroup>
                            <tr>
                                <th>Cihaz Adı</th>
                                <th>Net Adı</th>
                                <th>Kullanıcı</th>
                                <th>IP</th>
                                <th>Tür</th>
                                <th>Cihaz Tipi</th>
                                <th>Marka / Model</th>
                                <th>İşlemci</th>
                                <th>RAM</th>
                                <th>Disk</th>
                                <th>İşletim Sistemi</th>
                                <th>Durum</th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr class="tiklanabilir">
                            <td class="bolum"><a href='<%# Detay(Eval("Id")) %>'><%# Yaz(Eval("GorunenAd")) %></a></td>
                            <td class="tek"><%# Yaz(Eval("NetAdi")) %></td>
                            <td><%# Yaz(Eval("Kullanici")) %></td>
                            <td class="tek"><%# Yaz(Eval("IpAdresi")) %></td>
                            <td><%# Yaz(Eval("Tur")) %></td>
                            <td><%# Suz(Eval("CihazTipi"), "CihazTipi") %></td>
                            <td><%# Yaz(Eval("MarkaModel")) %></td>
                            <td><%# Suz(Eval("Islemci"), "Islemci") %></td>
                            <td><%# Suz(Eval("Ram"), "Ram") %></td>
                            <td><%# Suz(Eval("Hdd"), "Hdd") %></td>
                            <td><%# Suz(Eval("IsletimSistemi"), "IsletimSistemi") %></td>
                            <td><%# Rozet(Eval("Durum")) %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></table></FooterTemplate>
                </asp:Repeater>
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <%-- ---------------- Yazıcılar: bölüm bölüm ---------------- --%>
    <asp:Repeater ID="rptYazici" runat="server">
        <ItemTemplate>
            <div class="bolum-blok">
                <h2 class="bolum-basligi">
                    <a href='<%# BolumLinki(Eval("Ad")) %>'><%# Yaz(Eval("Ad")) %></a>
                    <span class="bolum-adet"><%# Eval("Adet") %> yazıcı</span>
                </h2>
                <asp:Repeater runat="server" DataSource='<%# Eval("Cihazlar") %>'>
                    <HeaderTemplate>
                        <table class="liste">
                            <colgroup>
                                <col style="width:20%" /><col style="width:8%" /><col style="width:11%" />
                                <col style="width:12%" /><col style="width:9%" /><col style="width:7%" />
                                <col style="width:7%" /><col style="width:6%" /><col style="width:14%" />
                                <col style="width:6%" />
                            </colgroup>
                            <tr>
                                <th>Yazıcı</th>
                                <th>Marka</th>
                                <th>Model</th>
                                <th>Seri No</th>
                                <th>Cihaz Tipi</th>
                                <th>Siyah Kartuş</th>
                                <th>Renkli Kartuş</th>
                                <th>Toner</th>
                                <th>Bağlı Cihaz</th>
                                <th>Durum</th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr class="tiklanabilir">
                            <td class="bolum"><a href='<%# Detay(Eval("Id")) %>'><%# Yaz(Eval("GorunenAd")) %></a></td>
                            <td><%# Suz(Eval("Marka"), "Marka") %></td>
                            <td><%# Yaz(Eval("Model")) %></td>
                            <td class="tek"><%# Yaz(Eval("SeriNo")) %></td>
                            <td><%# Suz(Eval("CihazTipi"), "CihazTipi") %></td>
                            <td><%# Suz(Eval("SiyahKartus"), "SiyahKartus") %></td>
                            <td><%# Suz(Eval("RenkliKartus"), "RenkliKartus") %></td>
                            <td><%# Suz(Eval("Toner"), "Toner") %></td>
                            <td><%# BagliCihaz(Eval("BagliCihazId")) %></td>
                            <td><%# Rozet(Eval("Durum")) %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></table></FooterTemplate>
                </asp:Repeater>
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <%-- ---------------- Monitörler: bölüm bölüm ---------------- --%>
    <asp:Repeater ID="rptMonitor" runat="server">
        <ItemTemplate>
            <div class="bolum-blok">
                <h2 class="bolum-basligi">
                    <a href='<%# BolumLinki(Eval("Ad")) %>'><%# Yaz(Eval("Ad")) %></a>
                    <span class="bolum-adet"><%# Eval("Adet") %> monitör</span>
                </h2>
                <asp:Repeater runat="server" DataSource='<%# Eval("Cihazlar") %>'>
                    <HeaderTemplate>
                        <table class="liste">
                            <colgroup>
                                <col style="width:20%" /><col style="width:10%" /><col style="width:12%" />
                                <col style="width:10%" /><col style="width:6%" /><col style="width:15%" />
                                <col style="width:20%" /><col style="width:7%" />
                            </colgroup>
                            <tr>
                                <th>Monitör</th>
                                <th>Marka</th>
                                <th>Model</th>
                                <th>Cihaz Tipi</th>
                                <th>İnç</th>
                                <th>Seri No</th>
                                <th>Bağlı Cihaz</th>
                                <th>Durum</th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr class="tiklanabilir">
                            <td class="bolum"><a href='<%# Detay(Eval("Id")) %>'><%# Yaz(Eval("GorunenAd")) %></a></td>
                            <td><%# Suz(Eval("Marka"), "Marka") %></td>
                            <td><%# Yaz(Eval("Model")) %></td>
                            <td><%# Suz(Eval("CihazTipi"), "CihazTipi") %></td>
                            <td><%# Suz(Eval("Inc"), "Inc") %></td>
                            <td class="tek"><%# Yaz(Eval("SeriNo")) %></td>
                            <td><%# BagliCihaz(Eval("BagliCihazId")) %></td>
                            <td><%# Rozet(Eval("Durum")) %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></table></FooterTemplate>
                </asp:Repeater>
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <asp:Panel ID="pnlBos" runat="server" Visible="false" CssClass="bos">
        Aramanıza uyan kayıt bulunamadı.
    </asp:Panel>

    <script type="text/javascript">
        // Satırın herhangi bir yerine tıklayınca da detay sayfası açılsın.
        (function () {
            var satirlar = document.getElementsByTagName('tr');
            for (var i = 0; i < satirlar.length; i++) {
                if (satirlar[i].className !== 'tiklanabilir') continue;
                (function (tr) {
                    var baglanti = tr.getElementsByTagName('a')[0];
                    if (!baglanti) return;
                    tr.onclick = function (olay) {
                        var hedef = (olay || window.event).target || (olay || window.event).srcElement;
                        if (hedef && hedef.tagName === 'A') return;   // linke tıklandıysa karışma
                        location.href = baglanti.href;
                    };
                })(satirlar[i]);
            }
        })();
    </script>

</asp:Content>
