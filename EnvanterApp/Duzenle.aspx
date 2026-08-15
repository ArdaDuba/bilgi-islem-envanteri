<%@ Page Language="C#" MasterPageFile="~/Site.master" CodeFile="Duzenle.aspx.cs" Inherits="Duzenle_Page" EnableEventValidation="false" %>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        var YENI = '__yeni__';

        function goster(id, gorunsun) {
            var el = document.getElementById(id);
            if (el) el.style.display = gorunsun ? '' : 'none';
        }

        // Seçilen türe göre alan blokları ve cihaz tipi listesi değişir.
        function turDegisti() {
            var sec = document.getElementById('<%= ddlTur.ClientID %>');
            if (!sec) return;
            var tur = sec.value;
            var bilgisayar = (tur !== 'Yazici' && tur !== 'Monitor');

            goster('blokDonanim', bilgisayar);
            goster('blokYazilim', bilgisayar);
            goster('blokSarf', tur === 'Yazici');
            goster('blokMonitor', tur === 'Monitor');
            goster('blokBagli', tur === 'Monitor' || tur === 'Yazici');
            goster('yeniTurKutusu', tur === YENI);

            tipListesiniKur(tur);
        }

        // Cihaz tipi açılır listesini, seçili türün tiplerinden doldurur.
        function tipListesiniKur(tur, secilecek) {
            var kutu = document.getElementById('<%= ddlCihazTipi.ClientID %>');
            if (!kutu || typeof TIPLER === 'undefined') return;

            var eski = secilecek || kutu.value;
            var tipler = TIPLER[tur] || [];
            kutu.options.length = 0;
            kutu.options[kutu.options.length] = new Option('—', '');
            for (var i = 0; i < tipler.length; i++)
                kutu.options[kutu.options.length] = new Option(tipler[i], tipler[i]);
            kutu.options[kutu.options.length] = new Option('+ Yeni tip ekle…', YENI);

            kutu.value = eski;
            if (kutu.selectedIndex < 0) kutu.value = '';
            tipDegisti();
        }

        function tipDegisti() {
            var kutu = document.getElementById('<%= ddlCihazTipi.ClientID %>');
            goster('yeniTipKutusu', kutu && kutu.value === YENI);
        }

        function bolumDegisti() {
            var kutu = document.getElementById('<%= ddlDepartman.ClientID %>');
            goster('yeniBolumKutusu', kutu && kutu.value === YENI);
        }

        window.onload = function () {
            var tur = document.getElementById('<%= ddlTur.ClientID %>');
            tipListesiniKur(tur ? tur.value : '', SECILI_TIP);
            turDegisti();
            bolumDegisti();
        };
    </script>
</asp:Content>

<asp:Content ContentPlaceHolderID="icerik" runat="server">

    <h1><asp:Literal ID="litBaslik" runat="server" Text="Yeni Cihaz" /></h1>

    <asp:Panel ID="pnlHata" runat="server" Visible="false" CssClass="hata">
        <asp:Literal ID="litHata" runat="server" />
    </asp:Panel>

    <div class="kart">
        <h2 style="margin-top:0;">Genel</h2>
        <div class="form-izgara">
            <div class="alan">
                <label for="<%= ddlDepartman.ClientID %>">Bölüm *</label>
                <asp:DropDownList ID="ddlDepartman" runat="server" onchange="bolumDegisti();" />
                <span id="yeniBolumKutusu" style="display:none; margin-top:6px;">
                    <asp:TextBox ID="txtYeniBolum" runat="server" placeholder="Yeni bölüm adı"
                                 AutoCompleteType="Disabled" />
                    
                </span>
            </div>
            <div class="alan">
                <label for="<%= txtAd.ClientID %>">Cihaz Adı *</label>
                <asp:TextBox ID="txtAd" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= ddlTur.ClientID %>">Tür</label>
                <asp:DropDownList ID="ddlTur" runat="server" onchange="turDegisti();" />
                <span id="yeniTurKutusu" style="display:none; margin-top:6px;">
                    <asp:TextBox ID="txtYeniTur" runat="server" placeholder="Yeni tür"
                                 AutoCompleteType="Disabled" />
                    
                </span>
            </div>
            <div class="alan">
                <label for="<%= ddlCihazTipi.ClientID %>">Cihaz Tipi</label>
                <asp:DropDownList ID="ddlCihazTipi" runat="server" onchange="tipDegisti();" />
                <span id="yeniTipKutusu" style="display:none; margin-top:6px;">
                    <asp:TextBox ID="txtYeniTip" runat="server" placeholder="Yeni cihaz tipi"
                                 AutoCompleteType="Disabled" />
                    
                </span>
                <asp:Literal ID="litTipVerisi" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= ddlDurum.ClientID %>">Durum</label>
                <asp:DropDownList ID="ddlDurum" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtNetAdi.ClientID %>">Net Adı</label>
                <asp:TextBox ID="txtNetAdi" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtKullanici.ClientID %>">Kullanıcı</label>
                <asp:TextBox ID="txtKullanici" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtMarka.ClientID %>">Marka</label>
                <asp:TextBox ID="txtMarka" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtModel.ClientID %>">Model</label>
                <asp:TextBox ID="txtModel" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtSeriNo.ClientID %>">Seri No</label>
                <asp:TextBox ID="txtSeriNo" runat="server" />
            </div>
        </div>
    </div>

    <div class="kart" id="blokDonanim">
        <h2 style="margin-top:0;">Donanım</h2>
        <div class="form-izgara">
            <div class="alan">
                <label for="<%= txtIslemci.ClientID %>">İşlemci</label>
                <asp:TextBox ID="txtIslemci" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtRam.ClientID %>">RAM (MB)</label>
                <asp:TextBox ID="txtRam" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtHdd.ClientID %>">Disk (GB)</label>
                <asp:TextBox ID="txtHdd" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtIp.ClientID %>">IP Adresi</label>
                <asp:TextBox ID="txtIp" runat="server" />
            </div>
        </div>
    </div>

    <div class="kart" id="blokYazilim">
        <h2 style="margin-top:0;">Yazılım ve Lisans</h2>
        <div class="form-izgara">
            <div class="alan">
                <label for="<%= txtOs.ClientID %>">İşletim Sistemi</label>
                <asp:TextBox ID="txtOs" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtLisansTuru.ClientID %>">İşletim Sistemi Lisansı</label>
                <asp:TextBox ID="txtLisansTuru" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtUrunNo.ClientID %>">Ürün Numarası</label>
                <asp:TextBox ID="txtUrunNo" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtOffice.ClientID %>">Kurulu Office</label>
                <asp:TextBox ID="txtOffice" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtOfficeKey.ClientID %>">Office Lisans Anahtarı</label>
                <asp:TextBox ID="txtOfficeKey" runat="server" />
            </div>
        </div>
    </div>

    <div class="kart" id="blokSarf" style="display:none;">
        <h2 style="margin-top:0;">Sarf Malzemesi</h2>
        <div class="form-izgara">
            <div class="alan">
                <label for="<%= txtSiyah.ClientID %>">Siyah Kartuş</label>
                <asp:TextBox ID="txtSiyah" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtRenkli.ClientID %>">Renkli Kartuş</label>
                <asp:TextBox ID="txtRenkli" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtToner.ClientID %>">Toner</label>
                <asp:TextBox ID="txtToner" runat="server" />
            </div>
        </div>
    </div>

    <div class="kart" id="blokMonitor" style="display:none;">
        <h2 style="margin-top:0;">Monitör Bilgileri</h2>
        <div class="form-izgara">
            <div class="alan">
                <label for="<%= txtInc.ClientID %>">İnç</label>
                <asp:TextBox ID="txtInc" runat="server" />
            </div>
        </div>
    </div>

    <div class="kart" id="blokBagli" style="display:none;">
        <h2 style="margin-top:0;">Bağlantı</h2>
        <div class="form-izgara">
            <div class="alan genis">
                <label for="<%= ddlBagliCihaz.ClientID %>">Bağlı olduğu cihaz</label>
                <asp:DropDownList ID="ddlBagliCihaz" runat="server" />
            </div>
        </div>
    </div>

    <div class="kart">
        <h2 style="margin-top:0;">Satın Alma</h2>
        <div class="form-izgara">
            <div class="alan">
                <label for="<%= txtFatura.ClientID %>">Fatura No</label>
                <asp:TextBox ID="txtFatura" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtTarih.ClientID %>">Alış Tarihi (gg.aa.yyyy)</label>
                <asp:TextBox ID="txtTarih" runat="server" />
            </div>
            <div class="alan">
                <label for="<%= txtFirma.ClientID %>">Firma</label>
                <asp:TextBox ID="txtFirma" runat="server" />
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
                           NavigateUrl="~/Default.aspx" />
        </div>
    </div>

</asp:Content>
