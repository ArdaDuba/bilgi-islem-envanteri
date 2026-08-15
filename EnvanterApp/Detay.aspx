<%@ Page Language="C#" MasterPageFile="~/Site.master" CodeFile="Detay.aspx.cs" Inherits="Detay_Page" %>

<asp:Content ContentPlaceHolderID="icerik" runat="server">

    <asp:Panel ID="pnlYok" runat="server" Visible="false" CssClass="bos">
        Kayıt bulunamadı. <a href="Default.aspx">Listeye dön</a>
    </asp:Panel>

    <asp:Panel ID="pnlDetay" runat="server">

        <div class="detay-ust">
            <div>
                <div class="ustbolum"><asp:Literal ID="litBolumYolu" runat="server" /></div>
                <h1><asp:Literal ID="litAd" runat="server" /></h1>
                <div style="color:#7b8794;">
                    <asp:Literal ID="litAltBaslik" runat="server" />
                </div>
            </div>
            <div>
                <asp:HyperLink ID="lnkGeri" runat="server" CssClass="btn" Text="&laquo; Listeye dön" />
                <asp:HyperLink ID="lnkDuzenle" runat="server" CssClass="btn btn-ana" Text="Düzenle" />
                <asp:Button ID="btnSil" runat="server" CssClass="btn btn-sil" Text="Sil"
                            OnClick="btnSil_Click"
                            OnClientClick="return confirm('Bu cihaz kaydı silinecek. Onaylıyor musunuz?');" />
            </div>
        </div>

        <div class="kart">
            <h2 style="margin-top:0;">Genel</h2>
            <table class="ozellik">
                <tr><th>Bölüm</th><td><asp:Literal ID="lBolum" runat="server" /></td></tr>
                <tr><th>Cihaz Adı</th><td><asp:Literal ID="lAd" runat="server" /></td></tr>
                <tr id="satirNetAdi" runat="server"><th>Net Adı</th><td class="tek"><asp:Literal ID="lNetAdi" runat="server" /></td></tr>
                <tr id="satirKullanici" runat="server"><th>Kullanıcı</th><td><asp:Literal ID="lKullanici" runat="server" /></td></tr>
                <tr><th>Tür</th><td><asp:Literal ID="lTur" runat="server" /></td></tr>
                <tr><th>Cihaz Tipi</th><td><asp:Literal ID="lCihazTipi" runat="server" /></td></tr>
                <tr><th>Marka</th><td><asp:Literal ID="lMarka" runat="server" /></td></tr>
                <tr><th>Model</th><td><asp:Literal ID="lModel" runat="server" /></td></tr>
                <tr><th>Seri No</th><td class="tek"><asp:Literal ID="lSeriNo" runat="server" /></td></tr>
                <tr><th>Durum</th><td><asp:Literal ID="lDurum" runat="server" /></td></tr>
            </table>
        </div>

        <asp:Panel ID="pnlDonanim" runat="server" CssClass="kart">
            <h2 style="margin-top:0;">Donanım</h2>
            <table class="ozellik">
                <tr><th>İşlemci</th><td><asp:Literal ID="lIslemci" runat="server" /></td></tr>
                <tr><th>RAM</th><td><asp:Literal ID="lRam" runat="server" /></td></tr>
                <tr><th>Disk (HDD)</th><td><asp:Literal ID="lHdd" runat="server" /></td></tr>
                <tr><th>IP Adresi</th><td class="tek"><asp:Literal ID="lIp" runat="server" /></td></tr>
            </table>
        </asp:Panel>

        <%-- Bilgisayara bağlı cihazlar (monitör ve yazıcılar) --%>
        <asp:Panel ID="pnlMonitorler" runat="server" CssClass="kart">
            <h2 style="margin-top:0;">Bağlı Cihazlar</h2>
            <asp:Repeater ID="rptMonitorler" runat="server">
                <HeaderTemplate>
                    <table class="liste">
                        <tr><th>Cihaz</th><th>Tür</th><th>Marka</th><th>Cihaz Tipi</th><th>Seri No</th><th>Durum</th></tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td class="bolum"><a href='<%# DetayLinki(Eval("Id")) %>'><%# Yaz(Eval("GorunenAd")) %></a></td>
                        <td><%# Yaz(Turler.Etiket(Convert.ToString(Eval("Tur")))) %></td>
                        <td><%# Yaz(Eval("Marka")) %></td>
                        <td><%# Yaz(Eval("CihazTipi")) %></td>
                        <td class="tek"><%# Yaz(Eval("SeriNo")) %></td>
                        <td><%# Yaz(Eval("Durum")) %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></table></FooterTemplate>
            </asp:Repeater>
            <asp:Panel ID="pnlMonitorYok" runat="server" Visible="false">
                <p style="color:#7b8794; margin:0;">Bu cihaza bağlı cihaz kaydı yok.</p>
            </asp:Panel>
        </asp:Panel>

        <%-- Monitörün kendi bilgileri --%>
        <asp:Panel ID="pnlMonitorBilgi" runat="server" CssClass="kart" Visible="false">
            <h2 style="margin-top:0;">Monitör Bilgileri</h2>
            <table class="ozellik">
                <tr><th>İnç</th><td><asp:Literal ID="lInc" runat="server" /></td></tr>
            </table>
        </asp:Panel>

        <%-- Monitör/yazıcının bağlı olduğu cihaz --%>
        <asp:Panel ID="pnlBagli" runat="server" CssClass="kart" Visible="false">
            <h2 style="margin-top:0;">Bağlantı</h2>
            <table class="ozellik">
                <tr><th>Bağlı Olduğu Cihaz</th><td><asp:Literal ID="lBagli" runat="server" /></td></tr>
            </table>
        </asp:Panel>

        <asp:Panel ID="pnlYazilim" runat="server" CssClass="kart">
            <h2 style="margin-top:0;">Yazılım ve Lisans</h2>
            <table class="ozellik">
                <tr><th>İşletim Sistemi</th><td><asp:Literal ID="lOs" runat="server" /></td></tr>
                <tr><th>İşletim Sistemi Lisansı</th><td><asp:Literal ID="lLisansTuru" runat="server" /></td></tr>
                <tr><th>Ürün Numarası</th><td class="tek"><asp:Literal ID="lUrunNo" runat="server" /></td></tr>
                <tr><th>Kurulu Office</th><td><asp:Literal ID="lOffice" runat="server" /></td></tr>
                <tr><th>Office Lisans Anahtarı</th><td class="tek"><asp:Literal ID="lOfficeKey" runat="server" /></td></tr>
            </table>
        </asp:Panel>

        <asp:Panel ID="pnlSarf" runat="server" CssClass="kart" Visible="false">
            <h2 style="margin-top:0;">Sarf Malzemesi</h2>
            <table class="ozellik">
                <tr><th>Siyah Kartuş</th><td><asp:Literal ID="lSiyah" runat="server" /></td></tr>
                <tr><th>Renkli Kartuş</th><td><asp:Literal ID="lRenkli" runat="server" /></td></tr>
                <tr><th>Toner</th><td><asp:Literal ID="lToner" runat="server" /></td></tr>
            </table>
        </asp:Panel>

        <%-- İşlem geçmişi: arıza, parça değişimi, bakım... --%>
        <div class="kart">
            <h2 style="margin-top:0; display:flex; align-items:center; justify-content:space-between; gap:12px;">
                <span>İşlem Geçmişi</span>
                <asp:HyperLink ID="lnkIslemCsv" runat="server" CssClass="btn" Text="CSV indir"
                               Visible="false" style="font-size:14px; font-weight:normal;" />
            </h2>

            <div class="islem-ekle">
                <div class="form-izgara">
                    <div class="alan" style="flex:0 0 150px;">
                        <label for="<%= txtIslemTarih.ClientID %>">Tarih</label>
                        <asp:TextBox ID="txtIslemTarih" runat="server" TextMode="Date" />
                    </div>
                    <div class="alan genis">
                        <label for="<%= txtIslemAciklama.ClientID %>">Yapılan işlem</label>
                        <asp:TextBox ID="txtIslemAciklama" runat="server" TextMode="MultiLine"
                                      />
                    </div>
                </div>
                <div style="margin-top:10px;">
                    <asp:HiddenField ID="hdnIslemId" runat="server" Value="0" />
                    <asp:Button ID="btnIslemEkle" runat="server" CssClass="btn btn-ana"
                                Text="İşlem Ekle" OnClick="btnIslemEkle_Click" />
                    <asp:Button ID="btnIslemVazgec" runat="server" CssClass="btn" Visible="false"
                                Text="Vazgeç" OnClick="btnIslemVazgec_Click" CausesValidation="false" />
                    <asp:Literal ID="litIslemHata" runat="server" />
                </div>
            </div>

            <asp:Repeater ID="rptIslemler" runat="server" OnItemCommand="rptIslemler_Command">
                <HeaderTemplate><ul class="islem-listesi"></HeaderTemplate>
                <ItemTemplate>
                    <li>
                        <div class="islem-ust">
                            <span class="islem-tarih"><%# Server.HtmlEncode(Cihaz.TarihGoster(Convert.ToString(Eval("Tarih")))) %></span>
                            <span class="islem-eylem">
                                <asp:LinkButton runat="server" CommandName="duzenle"
                                                CommandArgument='<%# Eval("Id") %>' Text="düzenle" />
                                <asp:LinkButton runat="server" CssClass="islem-sil" CommandName="sil"
                                                CommandArgument='<%# Eval("Id") %>' Text="sil"
                                                Visible='<%# Yonetici %>'
                                                OnClientClick="return confirm('Bu işlem kaydı silinecek. Onaylıyor musunuz?');" />
                            </span>
                        </div>
                        <div class="islem-metin"><%# Yaz(Eval("Aciklama")) %></div>
                    </li>
                </ItemTemplate>
                <FooterTemplate></ul></FooterTemplate>
            </asp:Repeater>
            <asp:Panel ID="pnlIslemYok" runat="server" Visible="false">
                <p style="color:#7b8794; margin:0;">Bu cihaz için henüz işlem kaydı yok.</p>
            </asp:Panel>
        </div>

        <div class="kart">
            <h2 style="margin-top:0;">Satın Alma ve Kayıt</h2>
            <table class="ozellik">
                <tr><th>Fatura No</th><td><asp:Literal ID="lFatura" runat="server" /></td></tr>
                <tr><th>Alış Tarihi</th><td><asp:Literal ID="lTarih" runat="server" /></td></tr>
                <tr><th>Firma</th><td><asp:Literal ID="lFirma" runat="server" /></td></tr>
                <tr><th>Notlar</th><td><asp:Literal ID="lNotlar" runat="server" /></td></tr>
                <tr><th>Kayıt / Güncelleme</th><td><asp:Literal ID="lZaman" runat="server" /></td></tr>
            </table>
        </div>

    </asp:Panel>
</asp:Content>
