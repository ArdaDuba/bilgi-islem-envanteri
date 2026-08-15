using System;
using System.Collections.Generic;
using System.Xml.Serialization;

/// <summary>
/// Envanterdeki tek bir cihaz: bilgisayar, notebook, sunucu, yazici veya monitor.
/// Hangi alanlarin gosterilecegini "Tur" belirler.
/// Cihazlar "Departman" (BOLUM) altinda gruplanir; bir bolumde birden cok net adi olabilir.
/// </summary>
public class Cihaz
{
    public int Id { get; set; }
    public string Tur { get; set; }            // Bilgisayar / Notebook / Sunucu / Yazici / Monitor
    public string CihazTipi { get; set; }      // Türe göre serbest sınıflandırma:
                                               // yazıcıda Tanklı/Barkodlu/Kartuşlu,
                                               // bilgisayarda Masaüstü/Laptop, monitörde LCD/CRT
    public string Departman { get; set; }      // BÖLÜM — gruplama seviyesi (ör. MÜDÜRİYET)
    public string Ad { get; set; }             // Cihazin adi / aciklamasi (ör. FABRİKA MÜDÜRÜ)
    public string NetAdi { get; set; }         // NETNAME (ör. MUDURIYET)
    public string Kullanici { get; set; }
    public string Marka { get; set; }
    public string Model { get; set; }
    public string SeriNo { get; set; }

    // Bilgisayar alanlari
    public string Islemci { get; set; }
    public string Ram { get; set; }
    public string Hdd { get; set; }
    public string IpAdresi { get; set; }

    // Monitor alanlari
    public string Inc { get; set; }
    public int BagliCihazId { get; set; }      // 0 = hicbir cihaza bagli degil (boşta)

    // Lisans alanlari
    public string IsletimSistemi { get; set; }
    public string LisansTuru { get; set; }
    public string UrunNumarasi { get; set; }
    public string Office { get; set; }
    public string OfficeAnahtari { get; set; }

    // Yazici alanlari
    public string SiyahKartus { get; set; }
    public string RenkliKartus { get; set; }
    public string Toner { get; set; }

    // Ortak
    public string FaturaNo { get; set; }
    public string AlisTarihi { get; set; }
    public string Firma { get; set; }
    public string Durum { get; set; }          // Aktif / Yedek / Arızalı / Hurda
    public string Notlar { get; set; }
    public string KayitZamani { get; set; }
    public string GuncellemeZamani { get; set; }

    /// <summary>
    /// Cihaza yapilan islemlerin gecmisi: arizaya geldi, parca degisti,
    /// durumu degisti... En yeni kayit basta gosterilir.
    /// </summary>
    public List<IslemKaydi> Islemler { get; set; }

    public Cihaz()
    {
        Tur = Turler.Bilgisayar;
        Durum = Durumlar.Aktif;
        Islemler = new List<IslemKaydi>();
    }

    [XmlIgnore]
    public bool YaziciMi
    {
        get { return string.Equals(Tur, Turler.Yazici, StringComparison.OrdinalIgnoreCase); }
    }

    [XmlIgnore]
    public bool MonitorMu
    {
        get { return string.Equals(Tur, Turler.Monitor, StringComparison.OrdinalIgnoreCase); }
    }

    /// <summary>Bilgisayar, notebook veya sunucu mu?</summary>
    [XmlIgnore]
    public bool BilgisayarMi
    {
        get { return !YaziciMi && !MonitorMu; }
    }

    /// <summary>
    /// Baska bir cihaza (bilgisayara) baglanabilir mi? Monitorler ve yazicilar
    /// bir bilgisayara bagli olabilir; "Bagli oldugu cihaz" alani bunlarda cikar.
    /// </summary>
    [XmlIgnore]
    public bool BagliCihazTutar
    {
        get { return MonitorMu || YaziciMi; }
    }

    /// <summary>Listede ve detayda gosterilen "Marka Model" birlesimi.</summary>
    [XmlIgnore]
    public string MarkaModel
    {
        get
        {
            string m = (Marka ?? "").Trim();
            string md = (Model ?? "").Trim();
            if (m.Length == 0) return md;
            if (md.Length == 0) return m;
            return m + " " + md;
        }
    }

    /// <summary>Baslikta gosterilecek ad; bos ise net adina duser.</summary>
    [XmlIgnore]
    public string GorunenAd
    {
        get
        {
            if (!string.IsNullOrEmpty(Ad) && Ad.Trim().Length > 0) return Ad.Trim();
            if (!string.IsNullOrEmpty(NetAdi) && NetAdi.Trim().Length > 0) return NetAdi.Trim();
            if (MarkaModel.Length > 0) return MarkaModel;
            return "(isimsiz cihaz)";
        }
    }

    /// <summary>
    /// Arama icin metni sadelestirir: Turkce harfler ASCII karsiligina cevrilir
    /// ve buyuk harfe alinir. Boylece "iplik", "İPLİK" ve "IPLIK" ayni sonucu verir.
    /// </summary>
    public static string Sadelestir(string metin)
    {
        if (string.IsNullOrEmpty(metin)) return "";
        char[] sonuc = new char[metin.Length];
        for (int i = 0; i < metin.Length; i++)
        {
            char h = metin[i];
            switch (h)
            {
                case 'ı': case 'İ': case 'i': case 'I': h = 'I'; break;
                case 'ş': case 'Ş': h = 'S'; break;
                case 'ğ': case 'Ğ': h = 'G'; break;
                case 'ü': case 'Ü': h = 'U'; break;
                case 'ö': case 'Ö': h = 'O'; break;
                case 'ç': case 'Ç': h = 'C'; break;
                default: h = char.ToUpperInvariant(h); break;
            }
            sonuc[i] = h;
        }
        return new string(sonuc);
    }

    /// <summary>
    /// Herhangi bicimdeki tarih metnini gunluk gosterim (gg.aa.yyyy) icin cevirir.
    /// Cozulemezse metni oldugu gibi dondurur.
    /// </summary>
    public static string TarihGoster(string tarih)
    {
        DateTime d;
        if (TarihCoz(tarih, out d)) return d.ToString("dd.MM.yyyy");
        return (tarih ?? "").Trim();
    }

    /// <summary>Tarih metnini HTML5 tarih girisi icin ISO bicime (yyyy-MM-dd) cevirir.</summary>
    public static string TarihIso(string tarih)
    {
        DateTime d;
        if (TarihCoz(tarih, out d)) return d.ToString("yyyy-MM-dd");
        return "";
    }

    public static bool TarihCoz(string tarih, out DateTime sonuc)
    {
        sonuc = DateTime.MinValue;
        if (string.IsNullOrEmpty(tarih)) return false;
        string t = tarih.Trim();
        string[] bicimler = { "yyyy-MM-dd", "dd.MM.yyyy", "d.M.yyyy", "dd/MM/yyyy", "yyyy-MM-ddTHH:mm:ss" };
        if (DateTime.TryParseExact(t, bicimler, System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out sonuc)) return true;
        return DateTime.TryParse(t, System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out sonuc);
    }

    /// <summary>Arama kutusunun tarayacagi metin.</summary>
    public bool Eslesiyor(string arama)
    {
        if (string.IsNullOrEmpty(arama)) return true;
        string aranan = Sadelestir(arama.Trim());
        if (aranan.Length == 0) return true;
        string[] alanlar = new string[] {
            Departman, Ad, NetAdi, Kullanici, Marka, Model, SeriNo,
            CihazTipi, Islemci, Ram, Hdd, IpAdresi, Inc,
            IsletimSistemi, LisansTuru, UrunNumarasi, Office,
            SiyahKartus, RenkliKartus, Toner,
            FaturaNo, AlisTarihi, Firma, Durum, Notlar
        };
        foreach (string a in alanlar)
        {
            if (!string.IsNullOrEmpty(a) &&
                Sadelestir(a).IndexOf(aranan, StringComparison.Ordinal) >= 0)
                return true;
        }
        if (Islemler != null)
        {
            foreach (IslemKaydi i in Islemler)
                if (!string.IsNullOrEmpty(i.Aciklama) &&
                    Sadelestir(i.Aciklama).IndexOf(aranan, StringComparison.Ordinal) >= 0)
                    return true;
        }
        return false;
    }

    /// <summary>Ozet ekranindaki gruplama alanini okur.</summary>
    public string AlanDegeri(string alan)
    {
        switch (alan)
        {
            case "Departman": return Departman;
            case "Tur": return Turler.Etiket(Tur);
            case "Marka": return Marka;
            case "Model": return Model;
            case "Islemci": return Islemci;
            case "Ram": return Ram;
            case "Hdd": return Hdd;
            case "IsletimSistemi": return IsletimSistemi;
            case "Office": return Office;
            case "CihazTipi": return CihazTipi;
            case "Inc": return Inc;
            case "SiyahKartus": return SiyahKartus;
            case "RenkliKartus": return RenkliKartus;
            case "Toner": return Toner;
            case "Firma": return Firma;
            case "Durum": return Durum;
            case "Kullanici": return Kullanici;
            default: return null;
        }
    }
}

public static class Turler
{
    public const string Bilgisayar = "Bilgisayar";
    public const string Notebook = "Notebook";
    public const string Sunucu = "Sunucu";
    public const string Yazici = "Yazici";
    public const string Monitor = "Monitor";

    public static string[] Hepsi
    {
        get { return new string[] { Bilgisayar, Notebook, Sunucu, Yazici, Monitor }; }
    }

    /// <summary>Turkce gorunen ad (kod tarafinda Turkce karakter tutmuyoruz).</summary>
    public static string Etiket(string tur)
    {
        if (string.Equals(tur, Yazici, StringComparison.OrdinalIgnoreCase)) return "Yazıcı";
        if (string.Equals(tur, Monitor, StringComparison.OrdinalIgnoreCase)) return "Monitör";
        return tur;
    }
}

public static class Durumlar
{
    public const string Aktif = "Aktif";
    public static string[] Hepsi
    {
        get { return new string[] { "Aktif", "Yedek", "Kullanım Dışı", "Arızalı", "Hurda" }; }
    }
}

/// <summary>Ozet ekraninda "neye gore sayalim" secenekleri.</summary>
public class OzetAlani
{
    public string Alan { get; set; }
    public string Etiket { get; set; }

    public OzetAlani(string alan, string etiket)
    {
        Alan = alan;
        Etiket = etiket;
    }

    /// <summary>Secili cihaz turune gore anlamli gruplama alanlari.</summary>
    public static List<OzetAlani> Secenekler(string tur)
    {
        List<OzetAlani> l = new List<OzetAlani>();
        l.Add(new OzetAlani("Departman", "Bölüm"));
        if (string.IsNullOrEmpty(tur)) l.Add(new OzetAlani("Tur", "Tür"));
        l.Add(new OzetAlani("CihazTipi", "Cihaz tipi"));
        l.Add(new OzetAlani("Marka", "Marka"));
        l.Add(new OzetAlani("Model", "Model"));
        l.Add(new OzetAlani("Durum", "Durum"));

        if (string.Equals(tur, Turler.Yazici, StringComparison.OrdinalIgnoreCase))
        {
            l.Add(new OzetAlani("SiyahKartus", "Siyah kartuş"));
            l.Add(new OzetAlani("RenkliKartus", "Renkli kartuş"));
            l.Add(new OzetAlani("Toner", "Toner"));
        }
        else if (string.Equals(tur, Turler.Monitor, StringComparison.OrdinalIgnoreCase))
        {
            l.Add(new OzetAlani("Inc", "İnç"));
        }
        else
        {
            l.Add(new OzetAlani("Islemci", "İşlemci"));
            l.Add(new OzetAlani("Ram", "RAM"));
            l.Add(new OzetAlani("Hdd", "Disk"));
            l.Add(new OzetAlani("IsletimSistemi", "İşletim sistemi"));
            l.Add(new OzetAlani("Office", "Office"));
            l.Add(new OzetAlani("Kullanici", "Kullanıcı"));
        }
        l.Add(new OzetAlani("Firma", "Alındığı firma"));
        return l;
    }

    public static string EtiketBul(string tur, string alan)
    {
        foreach (OzetAlani o in Secenekler(tur))
            if (o.Alan == alan) return o.Etiket;
        return alan;
    }
}

/// <summary>
/// Cihaza yapilan tek bir islem: tarih + ne yapildigi.
/// </summary>
public class IslemKaydi
{
    public int Id { get; set; }
    public string Tarih { get; set; }        // gg.aa.yyyy
    public string Aciklama { get; set; }
    public string KayitZamani { get; set; }  // sisteme girildigi an

    public IslemKaydi() { }
}

/// <summary>
/// Tek bir "alan = deger" suzgeci. Liste ekraninda birden fazlasi ayni anda
/// uygulanabilir (or. isletim sistemi = XP PRO VE ram = 2048 VE disk = 160).
/// Adres cubugunda "f=Alan:Deger" seklinde tasinir.
/// </summary>
public class Suzgec
{
    public string Alan { get; set; }
    public string Deger { get; set; }

    public Suzgec() { }

    public Suzgec(string alan, string deger)
    {
        Alan = alan;
        Deger = deger;
    }

    /// <summary>Adres cubugundaki "Alan:Deger" metnini okur.</summary>
    public static Suzgec Coz(string ham)
    {
        if (string.IsNullOrEmpty(ham)) return null;
        int i = ham.IndexOf(':');
        if (i <= 0 || i == ham.Length - 1) return null;
        string alan = ham.Substring(0, i).Trim();
        string deger = ham.Substring(i + 1).Trim();
        if (alan.Length == 0 || deger.Length == 0) return null;
        return new Suzgec(alan, deger);
    }

    public string Metin()
    {
        return Alan + ":" + Deger;
    }

    /// <summary>Birden fazla "f=" parametresini listeye cevirir.</summary>
    public static List<Suzgec> Hepsini(string[] ham)
    {
        List<Suzgec> l = new List<Suzgec>();
        if (ham == null) return l;
        foreach (string h in ham)
        {
            Suzgec s = Coz(h);
            if (s == null) continue;
            bool var = false;
            foreach (Suzgec x in l)
                if (x.Alan == s.Alan && string.Equals(x.Deger, s.Deger, StringComparison.OrdinalIgnoreCase))
                { var = true; break; }
            if (!var) l.Add(s);
        }
        return l;
    }

    /// <summary>Bu cihaz suzgece uyuyor mu?</summary>
    public bool Uyuyor(Cihaz c)
    {
        string v = (c.AlanDegeri(Alan) ?? "").Trim();
        if (Deger == Depo.BosDeger) return v.Length == 0;
        return string.Equals(v, Deger.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>Ozet tablosunun bir satiri: deger + adet.</summary>
public class OzetSatiri
{
    public string Deger { get; set; }
    public int Adet { get; set; }
    public bool Bos { get; set; }
}

/// <summary>Islemler ekraninda tek bir satir: hangi cihaza ne yapildi.</summary>
public class IslemSatiri
{
    public int CihazId { get; set; }
    public int IslemId { get; set; }
    public string CihazAdi { get; set; }
    public string NetAdi { get; set; }
    public string Kullanici { get; set; }
    public string Departman { get; set; }
    public string Tur { get; set; }
    public string CihazTipi { get; set; }
    public string Durum { get; set; }
    public string Tarih { get; set; }
    public string Aciklama { get; set; }
}

/// <summary>Islemler ekraninda bir tarih basligi ve o gunun islemleri.</summary>
public class TarihGrubu
{
    public string Tarih { get; set; }
    public List<IslemSatiri> Islemler { get; set; }

    public TarihGrubu() { Islemler = new List<IslemSatiri>(); }

    public int Adet { get { return Islemler.Count; } }
}

/// <summary>Liste ekraninda bir bolum basligi ve o bolumun cihazlari.</summary>
public class BolumGrubu
{
    public string Ad { get; set; }
    public List<Cihaz> Cihazlar { get; set; }

    public BolumGrubu()
    {
        Cihazlar = new List<Cihaz>();
    }

    public int Adet { get { return Cihazlar.Count; } }
}

/// <summary>XML dosyasinin kok elemani.</summary>
public class EnvanterVerisi
{
    public int SonId { get; set; }
    public List<Cihaz> Cihazlar { get; set; }

    public EnvanterVerisi()
    {
        Cihazlar = new List<Cihaz>();
    }
}
