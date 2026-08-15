# Bilgi İşlem Envanteri

Kurumsal bir bilgi işlem envanterini (bilgisayarlar, sunucular, dizüstüler, yazıcılar, monitörler ve yazılım lisansları) tek yerden takip etmek için geliştirilmiş **ASP.NET Web Forms** uygulaması. Staj projesi olarak hazırlanmıştır.

> **Not:** Depodaki tüm örnek görseller ve varsayılan içerik tamamen uydurma demo verisiyle üretilmiştir. Gerçek kurumsal veri (`App_Data` içeriği, envanter dosyaları) repoya dâhil edilmemiştir.

## Özellikler

* **Cihaz yönetimi**: bilgisayar, sunucu, dizüstü, yazıcı, monitör kayıtları; bölüm bazlı gruplu liste.
* **Bağlı cihaz ilişkisi**: monitör ve yazıcılar bir bilgisayara bağlanabilir; bilgisayar silinince bağlı cihaz silinmez, boşta kalır.
* **Üst üste süzgeç**: birden çok alanda filtreleme (ör. işletim sistemi ve RAM), filtreler adres çubuğunda taşınır.
* **Sayım / Özet**: seçilen alana göre gruplayıp adet sayar (ör. kartuş koduna göre), çubuk grafikle gösterir.
* **İşlem geçmişi**: her cihaza yapılan işlemler; ayrı "İşlemler" ekranında tarih, bölüm, tür filtreli görünüm.
* **Yazılım lisans takibi**: lisans bitiş tarihi, kalan gün; 30 günün altı ve pasif lisanslar kırmızı ile vurgulanır.
* **CSV dışa aktarma**: Excel uyumlu (UTF-8 BOM ve noktalı virgül); cihaz listesi, işlemler ve tek cihaz geçmişi.
* **Rol tabanlı yetki**: Yönetici / Kullanıcı; silme ve yazılım/kullanıcı yönetimi yalnızca yöneticide.
* **Kullanıcı yönetimi**: hesap ekleme, rol değiştirme, parola sıfırlama, pasifleştirme (son yönetici korumalı).
* **Güvenlik**: Forms Authentication, CSRF için `ViewStateUserKey`, `machineKey` ile ViewState/çerez şifreleme, 5 hatalı denemede 15 dakika hesap kilidi.

## Teknoloji

* ASP.NET Web Forms (.NET Framework 4.5), C#
* Veri deposu: XML dosyaları (`XmlSerializer`, `ReaderWriterLockSlim`, atomik yazma); ayrı bir veritabanı gerektirmez
* IIS (Windows Server 2012+); derleme adımı yoktur, dosyalar istek anında derlenir

## Ekran Görüntüleri

**Giriş**

![Giriş](screenshots/01_login.png)

**Cihaz listesi**

![Liste](screenshots/02_ana_liste.png)

**Cihaz detayı**

![Detay](screenshots/06_cihaz_detay.png)

**Sayım / Özet**

![Özet](screenshots/08_ozet_sayim.png)

**Yazılım lisansları**

![Yazılımlar](screenshots/09_yazilimlar.png)

**Kullanıcılar**

![Kullanıcılar](screenshots/10_kullanicilar.png)

Diğer görseller [`screenshots/`](screenshots/) klasöründedir.

## Kurulum (IIS / Windows Server)

`EnvanterApp_KUR.bat` yönetici olarak çalıştırılır; ASP.NET 4.5'i açar, dosyaları `C:\inetpub\EnvanterApp`'a kopyalar, uygulama havuzu ve siteyi (8080) oluşturur. Ayrıntı için [`EnvanterApp/KURULUM.md`](EnvanterApp/KURULUM.md).

İlk açılışta bir **admin** hesabı otomatik oluşur ve ilk girişte parola değiştirmeniz istenir.

### Kurarken mutlaka yapın

* `EnvanterApp/Web.config` içindeki **`machineKey`** anahtarlarını kendi sunucunuz için yeniden üretin (depodaki değer örnektir).
* İlk admin parolasını değiştirin.

## Proje yapısı

```
EnvanterApp/
  App_Code/     Model ve veri katmanı (Cihaz, Depo, Kullanici, Yazilim, ...)
  App_Data/     XML veri deposu (gerçek veri repoya dâhil DEĞİL)
  css/
  *.aspx / *.cs Sayfalar (Login, Default, Detay, Duzenle, Islemler, Ozet, Yazilimlar, ...)
  Disari.ashx   CSV dışa aktarma
  Site.master   Ortak şablon
  Web.config
```

Hazırlayan: **Arda Duba**
