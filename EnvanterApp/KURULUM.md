# Bilgi İşlem Envanteri — Kurulum (Windows Server 2012 / IIS 8)

Uygulama **ASP.NET Web Forms (.NET Framework 4.5)** ile yazıldı ve **derleme
gerektirmez**. Visual Studio, publish adımı veya veritabanı kurulumu yok:
klasörü sunucuya kopyalayıp IIS'te site olarak tanımlamak yeterli. Tüm veri
`App_Data\envanter.xml` dosyasında tutulur.

---

## 1. IIS ve ASP.NET rolünü aç

Sunucu Yöneticisi (Server Manager) → **Rol ve Özellik Ekle**:

1. **Web Sunucusu (IIS)** rolünü seç.
2. Rol hizmetlerinde şunların işaretli olduğundan emin ol:
   - Web Sunucusu → Uygulama Geliştirme → **ASP.NET 4.5**
   - Web Sunucusu → Uygulama Geliştirme → **.NET Genişletilebilirliği 4.5**
   - Web Sunucusu → Uygulama Geliştirme → **ISAPI Uzantıları** ve **ISAPI Filtreleri**
   - Web Sunucusu → Ortak HTTP Özellikleri → **Statik İçerik**, **Varsayılan Belge**
3. Kurulumu tamamla.

Komut satırından tek seferde:

```
dism /online /enable-feature /featurename:IIS-ASPNET45 /all
```

## 2. Dosyaları kopyala

`EnvanterApp` klasörünün tamamını sunucuya kopyala, örneğin:

```
C:\inetpub\Envanter\
```

Klasör içeriği:

```
Default.aspx / .cs      Cihaz listesi — bölüm bölüm gruplu, arama ve filtre
Detay.aspx   / .cs      Bir cihazın tüm özellikleri
Duzenle.aspx / .cs      Yeni cihaz ekleme ve düzenleme
Ozet.aspx    / .cs      Sayım / özet ekranı (kaç tane var?)
Islemler.aspx/ .cs      Tüm işlem kayıtları (bölüm · cihaz · tarih · işlem)
Disari.ashx             Listeyi CSV (Excel) olarak indirme
Site.master  / .cs      Ortak sayfa düzeni
App_Code\               Cihaz.cs (model), Depo.cs (XML veri katmanı)
App_Data\envanter.xml   VERİ — mevcut 201 kayıt yüklü geldi
css\site.css            Görünüm
Web.config              IIS ve ASP.NET ayarları
```

## 3. IIS'te site oluştur

IIS Yöneticisi → **Siteler** → sağ tık → **Web Sitesi Ekle**:

- **Site adı:** Envanter
- **Fiziksel yol:** `C:\inetpub\Envanter`
- **Bağlama (Binding):** http, port **80** (80 doluysa örneğin **8080**)

Uygulama havuzu (Application Pool) ayarları:

- **.NET CLR sürümü: v4.0**
- **Yönetilen ardışık düzen modu: Integrated**

## 4. Yazma izni ver (ÖNEMLİ)

Kayıt ekleme/düzenleme/silme işlemleri `App_Data` klasörüne yazar. Bu klasöre
uygulama havuzu kimliğine **Değiştir (Modify)** izni verilmeli:

```
icacls "C:\inetpub\Envanter\App_Data" /grant "IIS AppPool\Envanter":(OI)(CI)M
```

(`Envanter` yerine kendi uygulama havuzunun adını yaz.)

İzin verilmezse sayfalar açılır ama kaydetmede hata alırsın.

## 5. İlk giriş

Site ilk açıldığında **admin** hesabı otomatik oluşturulur:

```
Kullanıcı adı : admin
Parola        : Kapibara.2026!Env
```

Aynı bilgi sunucuda `App_Data\ILK_PAROLA.txt` dosyasına da yazılır.
Sistem ilk girişte parola değiştirmenizi ister.
**Parolayı değiştirdikten sonra bu dosyayı silin.**

Yeni kullanıcıları üst menüdeki **Kullanıcılar** sayfasından açarsınız; her
kullanıcıya geçici parola üretilir ve ilk girişte değiştirmesi istenir.

### Güvenlik ayarları

| Konu | Durum |
|---|---|
| Parola saklama | PBKDF2-HMAC-SHA256, 100.000 döngü, kullanıcıya özel tuz |
| Hesap kilitleme | 5 hatalı denemeden sonra 15 dakika |
| Oturum | Forms Authentication, şifreli + imzalı çerez, HttpOnly, 60 dk |
| CSRF | ViewStateUserKey + ViewState şifreleme |
| Yetki | Giriş yapmayan hiçbir sayfayı göremez; kullanıcı yönetimi yalnızca yönetici |
| Başlıklar | X-Frame-Options, X-Content-Type-Options, CSP, Referrer-Policy |

**Kurarken mutlaka yapın:** `Web.config` içindeki `machineKey` anahtarlarını
kendi sunucunuz için yeniden üretin. IIS Yöneticisi → site → **Makine Anahtarı**
→ sağdaki **Anahtarları Oluştur** → Uygula. (Bu anahtar çerezleri ve ViewState'i
şifreler; paylaşılmamalıdır.)

**HTTPS kullanacaksanız** `Web.config` içinde iki yeri `true` yapın:
`<forms ... requireSSL="true">` ve `<httpCookies ... requireSSL="true">`.
Böylece oturum çerezi yalnızca şifreli bağlantıda gönderilir.

## 6. Aç ve test et

- Sunucuda: `http://localhost/`
- Ağdaki diğer bilgisayarlardan: `http://SUNUCU-ADI/` veya `http://192.168.x.x/`

Ağdan erişilmiyorsa güvenlik duvarında 80 (veya seçtiğin) portunu aç:

```
netsh advfirewall firewall add rule name="Envanter Web" dir=in action=allow protocol=TCP localport=80
```

---

## Kullanım

### Bölümler
Cihazlar **bölüm** (BÖLÜM) altında gruplanır; bir bölümde birden çok net adı
olabilir. Örneğin MÜDÜRİYET bölümünde hem SEKRETERLİK hem MUDURIYET makinesi
görünür. Liste ekranında her bölüm kendi başlığı ve cihaz sayısıyla ayrı blok
hâlinde gelir; başlığa tıklayınca sadece o bölüm listelenir. Bölüm bilgisi
düzenleme formundan değiştirilebilir — kutuya yazmaya başlayınca var olan
bölümler önerilir, yeni bir bölüm adı da girilebilir.

### Monitörler
Monitörler artık bilgisayarın bir alanı değil, **ayrı kayıt**. Böylece hiçbir
cihaza bağlı olmayan monitörler de envanterde durur ("Boşta" olarak görünür).
Bir bilgisayarın detayında ona bağlı monitörler listelenir; monitörün
detayında da bağlı olduğu bilgisayara link verilir. Monitörü başka bir
bilgisayara taşımak için monitör kaydını düzenleyip "Bağlı olduğu cihaz"
alanını değiştirmek yeterli. Bir bilgisayar silinirse monitörü silinmez,
boşta kalır.

### Tür ve cihaz tipi
İki seviyeli sınıflandırma var ve **ikisine de kendiniz yeni değer ekleyebilirsiniz**:

**Tür** — cihazın ne olduğu. Hazır gelenler: Bilgisayar, Notebook, Sunucu,
Yazıcı, Monitör. Yeni bir tür eklerseniz (Tablet, Switch, Telefon…) bundan
sonra hem tür kutusunda hem de liste/sayım ekranlarının tür filtresinde çıkar.

Yazıcı ve Monitör türleri özel davranır (kartuş alanları / bağlı cihaz alanı).
Kendi eklediğiniz türler bilgisayar gibi ele alınır: donanım ve lisans alanları
görünür, "Bilgisayarlar" sekmesinde listelenir, tür filtresiyle tek başına
süzülebilir.

**Cihaz tipi** — o türün içindeki alt sınıf. Seçenekler seçili türe göre değişir:

| Tür | Hazır gelen tipler |
|---|---|
| Bilgisayar | Masaüstü, Laptop, All-in-One |
| Notebook | Laptop, All-in-One |
| Sunucu | Tower, Rack, Sanal |
| Yazıcı | Mürekkep Kartuşlu, Tanklı, Barkod, Laser |
| Monitör | LCD, LED, CRT |
| kendi eklediğiniz türler | (yok — kullandıkça birikir) |

Düzenleme ekranında **Bölüm**, **Tür** ve **Cihaz Tipi** üçü de açılır liste
hâlindedir ve her birinin en altında bir **"+ Yeni … ekle…"** seçeneği vardır.
Onu seçtiğinizde hemen altında bir kutu açılır, yeni değeri yazıp kaydedersiniz;
o değer bundan sonra listede seçilebilir olur. Yeni bir değer seçip kutuyu boş
bırakırsanız uyarı verir.

Cihaz tipi listesi seçili türe bağlıdır: türü değiştirdiğinizde tip listesi
anında o türün tipleriyle yenilenir. Bir türe eklediğiniz tip diğer türlerin
listesine karışmaz (yazıcıya eklediğiniz "Nokta vuruşlu" bilgisayarda çıkmaz).

Cihaz tipi hem listede sütun olarak görünür, hem süzgeçte, hem de sayım
ekranında kırılım olarak kullanılabilir.

### Süzgeç ("sadece bunları göster") — birden fazlası bir arada
Liste ekranında **Süz: `<alan>` = `<değer>`** çubuğu var; değer kutusunda her
seçeneğin yanında kaç kayıt olduğu yazar ve seçtiğiniz an liste süzülür.
Aynı işi iki kısayol daha yapar:

- Tablodaki bir değere tıklamak (ör. bir yazıcının "Ribbon" yazan hücresi)
- Sayım ekranındaki bir satıra tıklamak

**Süzgeçler üst üste eklenir ve hepsi birden geçerlidir.** Alan kutusundan
başka bir alan seçip yeni bir değer eklediğinizde önceki süzgeç kaybolmaz:

> İşletim sistemi = XP PRO → 53 kayıt
> \+ RAM = 2048 → 17 kayıt
> \+ Disk = 160 → 2 kayıt

Aynı alana ikinci kez değer verirseniz o alanın süzgeci değişir (aynı anda
hem 2048 hem 4096 RAM aranmaz). Her süzgeç üstte kendi etiketiyle görünür,
yanındaki **×** ile tek tek kaldırılır; ikiden fazlası varken
**Süzgeçleri temizle** düğmesi çıkar.

Süzgeç kesin eşleşmedir: "siyah kartuş = 103" sadece o 6 yazıcıyı getirir,
seri numarasında 103 geçen başka kayıtları karıştırmaz. Değer kutusundaki
adetler diğer süzgeçler uygulandıktan sonraki sayıları gösterir, yani boş
sonuç verecek bir seçenek listede çıkmaz.

Süzgeçler bölüm, durum ve arama kutusuyla da birleşir; adres çubuğunda
`f=Alan:Değer` olarak tutulur, dolayısıyla geri tuşu çalışır ve süzülmüş
görünümün linkini paylaşabilirsiniz. **CSV indir** de o anki süzgeci uygular.

Sayım ekranı aktif süzgeçlerin içinde sayar: XP PRO + 2048 MB süzgeci
açıkken disk kırılımına bakarsanız sadece o 17 makinenin diskleri sayılır.

### İşlem geçmişi (servis kaydı)
Bir cihazın detay sayfasında **İşlem Geçmişi** bölümü var. Cihaza yapılan her
müdahale ayrı bir kayıt olarak eklenir: tarih, yapan kişi ve ne yapıldığı.

Örnek: "10.03.2026 – Arda – Güç kaynağı arızalıydı, 500W ile değiştirildi."
Ertesi gün başka bir işlem yapıldığında yeni kayıt eklenir; eskisi silinmez.
Kayıtlar **en yeni üstte** olacak şekilde sıralanır, yanlış girilen bir kayıt
"sil" bağlantısıyla kaldırılabilir.

Üst menüdeki **İşlemler** sayfasında bütün cihazların işlem kayıtları tek
listede toplanır: **Bölüm · Cihaz · Tarih · Yapılan İşlem**, en yeni tarih
üstte. Bölüm ve cihaz türüne göre süzülebilir, arama kutusu hem işlem
metninde hem cihaz/bölüm adında arar. Cihaz adına tıklayınca o cihazın
detayına gidilir.

Tarih kutusu bugünün tarihiyle hazır gelir, isterseniz geçmiş bir tarih
yazabilirsiniz. İşlem notları arama kutusuna da dahildir: "güç kaynağı"
aratınca o notun yazıldığı cihaz bulunur.

### Sayım / Özet ("kaç tane var?")
Üst menüdeki **Sayım** ekranı, seçilen cihaz türü için seçilen alana göre
adet verir:

- **Cihaz tipi** kırılımı — kaç tanklı, kaç barkodlu, kaç kartuşlu yazıcı;
  kaç masaüstü, kaç laptop.
- Yazıcılarda **siyah kartuş / renkli kartuş / toner** kırılımı —
  örneğin siyah kartuşu **103** olan kaç yazıcı var, **106A** toner kaç
  yazıcıda kullanılıyor.
- Monitörlerde **inç** dağılımı.
- Bilgisayarlarda işlemci, RAM, disk, işletim sistemi, Office, kullanıcı.
- Her türde bölüm, marka, model, durum ve alındığı firma.

Satırdaki değere tıklayınca o kayıtların listesi açılır. Bölüm filtresiyle
birleştirilebilir: "İPLİKHANE'de kaç tane 103 kartuş kullanan yazıcı var" gibi.

- **Bilgisayarlar / Yazıcılar / Monitörler** sekmeleri üst menüde.
- Arama kutusu bölüm, marka, seri no, işlemci, lisans anahtarı, toner kodu gibi
  tüm alanlarda arar. Türkçe karakter duyarsızdır: `iplik`, `İPLİK`, `IPLIK`
  aynı sonucu verir.
- Listede bir satıra tıklayınca o cihazın **tüm özellikleri** açılır
  (işlemci, RAM, disk, monitör, işletim sistemi ve lisans anahtarı, Office,
  fatura/firma bilgisi).
- **+ Yeni Cihaz** ile kayıt eklenir. Tür "Yazıcı" seçilirse form otomatik
  olarak kartuş/toner alanlarına, "Monitör" seçilirse monitör alanlarına döner.
- **CSV indir** ile o anki filtrelenmiş liste Excel'de açılabilir biçimde iner.

## Yedekleme

Yedeklenmesi gereken dosyalar: **`App_Data\envanter.xml`** (envanter) ve
**`App_Data\kullanicilar.xml`** (kullanıcı hesapları)

Her kayıt işleminde bir önceki hâli otomatik olarak `envanter.xml.bak` olarak
saklanır. Günlük yedek için zamanlanmış görev:

```
copy "C:\inetpub\Envanter\App_Data\envanter.xml" "D:\Yedek\envanter_%date%.xml"
```

## Sadece belirli kişiler değiştirebilsin (isteğe bağlı)

Varsayılan olarak iç ağdaki herkes görüntüleyip düzenleyebilir. Domain
hesabıyla sınırlamak için:

1. IIS Yöneticisi → site → **Kimlik Doğrulama**:
   **Anonim Kimlik Doğrulama = Devre Dışı**, **Windows Kimlik Doğrulama = Etkin**.
2. `Web.config` içindeki yetkilendirme bölümünü değiştir:

```xml
<authorization>
  <allow users="DOMAIN\bilgiislem, DOMAIN\ahmet" />
  <deny users="*" />
</authorization>
```

## Sık karşılaşılan hatalar

| Belirti | Sebep / Çözüm |
|---|---|
| `HTTP 500.21 — Handler "PageHandlerFactory" hatası` | ASP.NET 4.5 kayıtlı değil. `%windir%\Microsoft.NET\Framework64\v4.0.30319\aspnet_regiis.exe -i` çalıştır ve IIS'i yeniden başlat. |
| Sayfa açılıyor, kaydet deyince yetki hatası | 4. adımdaki `App_Data` yazma izni verilmemiş. |
| Türkçe karakterler bozuk | Dosyaları kopyalarken düzenleyip UTF-8 dışında kaydetme; `Web.config` içindeki `globalization` satırı silinmemeli. |
| Boş liste geliyor | `App_Data\envanter.xml` kopyalanmamış olabilir. |
| Ağdan açılmıyor | Güvenlik duvarı portu kapalı veya IIS bağlaması yanlış. |

---

## Verinin geldiği kaynak

`App_Data\envanter.xml` toplam **201 kayıt** ile geldi:

| Kaynak | Sonuç |
|---|---|
| `bilgisayarlar_yeni2016.ods` → **eski_liste** | 80 bilgisayar (3 sunucu, 5 notebook ayrı tür) |
| aynı sayfanın monitör sütunları | 70 monitör (69'u cihazına bağlı, 1'i boşta/arızalı) |
| `_Yazıcı envanter.ods` → **YAZICILAR** | 51 yazıcı |
| `bilgisayarlar_yeni2016.ods` → **Bilgisayarlar** ve **SON** | BÖLÜM / NETNAME / IP / kullanıcı bilgisi |

Bölüm bilgisi, `Bilgisayarlar` ve `SON` sayfalarındaki birleştirilmiş BÖLÜMÜ
hücrelerinden çıkarıldı: 80 bilgisayarın **71'i** bu tablolarla birebir eşleşti,
6'sı ad benzerliğinden atandı, 3'ü eşleşmedi ve kendi adıyla bölüm oldu.
Aynı bölümün farklı yazımları (DOK1/DOK-3, MALZEME AMBAR/AMBARI,
KİMYA LAB/LABORATUVARI…) tek isimde toplandı; sonuç **41 bölüm**.

Bölüm ataması tahmine dayandığı için gözden geçirilmeli: yanlış olanları
cihazın **Düzenle** ekranından düzeltebilirsiniz.

Cihaz tipleri de mevcut veriden çıkarıldı ve tahmin içeriyor:

- Yazıcı tipleri `_Yazıcı envanter.ods` dosyasındaki **YAZICI TİPİ** sütunundan
  birebir alındı: Mürekkep Kartuşlu 21, Tanklı 11, Barkod 10, Laser 9
- Monitörlerin eski LCD/CRT bilgisi cihaz tipine taşındı (35 LCD, 35 CRT)
- Bilgisayarlar **Masaüstü** (72), notebook'lar **Laptop** (5) kabul edildi;
  sunucularda tip boş bırakıldı

Aktarılmayanlar:

- Kartuş/toner **stok** sütunları (yazıcı sayfasının sağındaki ikinci tablo) —
  cihaz kaydı olmadıkları için alınmadı; istenirse ayrı "sarf stoğu" ekranı yapılabilir.
- `Bilgisayarlar` ve `SON` sayfaları donanım açısından **eski_liste'den daha
  güncel** görünüyor (W10, i5-4460, S2012 sunucusu gibi kayıtlar var). Şu an
  bunlardan yalnızca bölüm/netname/IP/kullanıcı bilgisi alındı. İstenirse
  envanter tamamen bu güncel sayfalardan yeniden kurulabilir.
