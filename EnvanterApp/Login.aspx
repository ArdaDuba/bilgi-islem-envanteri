<%@ Page Language="C#" CodeFile="Login.aspx.cs" Inherits="Login_Page" EnableViewState="false" EnableEventValidation="false" ViewStateMode="Disabled" %>
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Giriş — Bilgi İşlem Envanteri</title>
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/site.css") %>" />
</head>
<body class="giris-govde">
    <%-- Düz HTML form: ASP.NET ViewState/EventValidation kullanılmaz,
         böylece machineKey ne durumda olursa olsun "MAC doğrulama" hatası çıkmaz.
         Kimlik bilgileri Request.Form'dan okunur. --%>
    <form method="post" action="<%= ResolveUrl("~/Login.aspx") %>" autocomplete="off">
        <div class="giris-kutu" id="girisKutu">

            <div class="maskot" id="maskot">
                <svg viewBox="0 0 220 210" role="img" aria-label="Kapibara maskot">
                    <ellipse cx="110" cy="198" rx="76" ry="9" fill="#000" opacity=".10" />
                    <ellipse cx="46"  cy="60" rx="15" ry="13" fill="#6d5133" transform="rotate(-18 46 60)" />
                    <ellipse cx="46"  cy="60" rx="7"  ry="6"  fill="#4e3a24" transform="rotate(-18 46 60)" />
                    <ellipse cx="174" cy="60" rx="15" ry="13" fill="#6d5133" transform="rotate(18 174 60)" />
                    <ellipse cx="174" cy="60" rx="7"  ry="6"  fill="#4e3a24" transform="rotate(18 174 60)" />
                    <path d="M60 62 h100 q26 0 30 26 l6 52 q4 40 -34 50 q-52 12 -104 0 q-38 -10 -34 -50 l6 -52 q4 -26 30 -26 z"
                          fill="#8a6942" />
                    <path d="M74 92 h72 q22 0 25 22 l5 40 q3 30 -28 38 q-40 9 -76 0 q-31 -8 -28 -38 l5 -40 q3 -22 25 -22 z"
                          fill="#9c7a4f" />
                    <g class="gozler">
                        <ellipse cx="72"  cy="92" rx="7.5" ry="8.5" fill="#2b1d11" />
                        <ellipse cx="148" cy="92" rx="7.5" ry="8.5" fill="#2b1d11" />
                        <circle cx="74.5" cy="89" r="2.4" fill="#fff" opacity=".9" />
                        <circle cx="150.5" cy="89" r="2.4" fill="#fff" opacity=".9" />
                    </g>
                    <path d="M74 128 h72 q16 0 16 18 v14 q0 20 -22 24 q-30 6 -60 0 q-22 -4 -22 -24 v-14 q0 -18 16 -18 z"
                          fill="#b08f63" />
                    <path d="M92 132 h36 q10 0 10 10 v6 q0 10 -12 10 h-32 q-12 0 -12 -10 v-6 q0 -10 10 -10 z"
                          fill="#493420" />
                    <ellipse cx="101" cy="142" rx="4" ry="5.5" fill="#241809" />
                    <ellipse cx="119" cy="142" rx="4" ry="5.5" fill="#241809" />
                    <path d="M110 160 v8 M110 168 q-12 8 -21 0 M110 168 q12 8 21 0"
                          stroke="#5d4429" stroke-width="3.6" fill="none" stroke-linecap="round" />
                    <g stroke="#6b4f34" stroke-width="1.5" stroke-linecap="round" opacity=".7">
                        <path d="M68 140 L24 130" /><path d="M68 149 L20 149" /><path d="M68 158 L26 168" />
                        <path d="M152 140 L196 130" /><path d="M152 149 L200 149" /><path d="M152 158 L194 168" />
                    </g>
                    <g class="pençe pençe-sol">
                        <ellipse cx="56" cy="190" rx="25" ry="16" fill="#7a5c3a" />
                        <path d="M43 185 h26 M43 193 h26" stroke="#63492d" stroke-width="2" stroke-linecap="round" />
                    </g>
                    <g class="pençe pençe-sag">
                        <ellipse cx="164" cy="190" rx="25" ry="16" fill="#7a5c3a" />
                        <path d="M151 185 h26 M151 193 h26" stroke="#63492d" stroke-width="2" stroke-linecap="round" />
                    </g>
                </svg>
            </div>

            <h1>Bilgi İşlem Envanteri</h1>
            <p class="giris-alt" id="giris-alt">Devam etmek için giriş yapın</p>

            <% if (HataVar) { %>
            <div class="hata"><%= HataMetni %></div>
            <% } %>

            <div class="alan">
                <label for="k">Kullanıcı Adı</label>
                <input type="text" id="k" name="k" maxlength="40" value="<%= SonKullanici %>" />
            </div>
            <div class="alan">
                <label for="p">Parola</label>
                <input type="password" id="p" name="p" maxlength="100" />
            </div>

            <button type="submit" class="btn btn-ana giris-dugme">Giriş Yap</button>

            <p class="giris-not">Hazırlayan: Arda Duba</p>
        </div>

        <script type="text/javascript">
            (function () {
                var parola = document.getElementById('p');
                var kutu = document.getElementById('girisKutu');
                var alt = document.getElementById('giris-alt');
                if (!parola || !kutu) return;
                var normalMetin = alt ? alt.innerHTML : '';
                parola.onfocus = function () {
                    kutu.className = 'giris-kutu parola-modu';
                    if (alt) alt.innerHTML = 'Bakmıyorum, söz.';
                };
                parola.onblur = function () {
                    kutu.className = 'giris-kutu';
                    if (alt) alt.innerHTML = normalMetin;
                };
                var k = document.getElementById('k');
                if (k && !k.value) k.focus(); else if (parola) parola.focus();
            })();
        </script>
    </form>
</body>
</html>
