using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Serialization;

/// <summary>
/// Uygulamaya giris yapan kullanici. Parola asla duz metin tutulmaz;
/// her kullaniciya ozel tuz ile PBKDF2-HMAC-SHA256 ozeti saklanir.
/// </summary>
public class Kullanici
{
    public string KullaniciAdi { get; set; }
    public string AdSoyad { get; set; }
    public string ParolaOzeti { get; set; }     // Base64
    public string Tuz { get; set; }             // Base64
    public int Dongu { get; set; }              // PBKDF2 tekrar sayisi
    public string Rol { get; set; }             // Yonetici / Kullanici
    public bool Aktif { get; set; }
    public bool ParolaDegistirmeli { get; set; }
    public string SonGiris { get; set; }
    public int BasarisizDeneme { get; set; }
    public string KilitBitis { get; set; }      // ISO biçimi: yyyy-MM-dd HH:mm:ss

    /// <summary>Kilit zamani kulturden bagimsiz bicimde saklanir.</summary>
    public const string ZamanBicimi = "yyyy-MM-dd HH:mm:ss";

    public Kullanici()
    {
        Aktif = true;
        Rol = Roller.Kullanici;
        Dongu = Guvenlik.VarsayilanDongu;
    }

    [XmlIgnore]
    public bool YoneticiMi
    {
        get { return string.Equals(Rol, Roller.Yonetici, StringComparison.OrdinalIgnoreCase); }
    }

    /// <summary>Hesap su an kilitli mi?</summary>
    [XmlIgnore]
    public bool Kilitli
    {
        get
        {
            if (string.IsNullOrEmpty(KilitBitis)) return false;
            DateTime bitis;
            if (!DateTime.TryParseExact(KilitBitis, ZamanBicimi, CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out bitis))
                return false;   // bozuk deger kilit sayilmaz, ama asagida yenisi yazilir
            return bitis > DateTime.Now;
        }
    }
}

public static class Roller
{
    public const string Yonetici = "Yonetici";
    public const string Kullanici = "Kullanici";

    public static string[] Hepsi { get { return new string[] { Yonetici, Kullanici }; } }

    public static string Etiket(string rol)
    {
        return string.Equals(rol, Yonetici, StringComparison.OrdinalIgnoreCase) ? "Yönetici" : "Kullanıcı";
    }
}

/// <summary>Kullanici dosyasinin kok elemani.</summary>
public class KullaniciVerisi
{
    public List<Kullanici> Kullanicilar { get; set; }
    public KullaniciVerisi() { Kullanicilar = new List<Kullanici>(); }
}

/// <summary>
/// Parola ozetleme ve dogrulama. PBKDF2-HMAC-SHA256 elle uygulanir;
/// .NET 4.5'teki Rfc2898DeriveBytes yalnizca SHA-1 destekler.
/// </summary>
public static class Guvenlik
{
    public const int VarsayilanDongu = 100000;
    private const int TuzUzunlugu = 16;
    private const int OzetUzunlugu = 32;

    /// <summary>Kriptografik rastgele tuz uretir.</summary>
    public static string TuzUret()
    {
        byte[] tuz = new byte[TuzUzunlugu];
        using (RNGCryptoServiceProvider r = new RNGCryptoServiceProvider())
            r.GetBytes(tuz);
        return Convert.ToBase64String(tuz);
    }

    /// <summary>Rastgele, okunabilir gecici parola (ilk kurulum ve sifirlama icin).</summary>
    public static string ParolaUret(int uzunluk)
    {
        const string harfler = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
        byte[] ham = new byte[uzunluk];
        using (RNGCryptoServiceProvider r = new RNGCryptoServiceProvider())
            r.GetBytes(ham);
        StringBuilder sb = new StringBuilder(uzunluk);
        foreach (byte b in ham) sb.Append(harfler[b % harfler.Length]);
        return sb.ToString();
    }

    public static string Ozetle(string parola, string tuzBase64, int dongu)
    {
        byte[] tuz = Convert.FromBase64String(tuzBase64);
        return Convert.ToBase64String(Pbkdf2(parola, tuz, dongu, OzetUzunlugu));
    }

    /// <summary>Zamanlama saldirisina karsi sabit sureli karsilastirma.</summary>
    public static bool Dogrula(string parola, Kullanici k)
    {
        if (k == null || string.IsNullOrEmpty(k.ParolaOzeti) || string.IsNullOrEmpty(k.Tuz))
            return false;

        string hesaplanan = Ozetle(parola ?? "", k.Tuz, k.Dongu <= 0 ? VarsayilanDongu : k.Dongu);
        return SabitSureliEsit(hesaplanan, k.ParolaOzeti);
    }

    private static bool SabitSureliEsit(string a, string b)
    {
        if (a == null || b == null) return false;
        byte[] x = Encoding.UTF8.GetBytes(a);
        byte[] y = Encoding.UTF8.GetBytes(b);
        int fark = x.Length ^ y.Length;
        for (int i = 0; i < x.Length && i < y.Length; i++)
            fark |= x[i] ^ y[i];
        return fark == 0;
    }

    /// <summary>PBKDF2 (RFC 2898), HMAC-SHA256 ile.</summary>
    private static byte[] Pbkdf2(string parola, byte[] tuz, int dongu, int uzunluk)
    {
        using (HMACSHA256 hmac = new HMACSHA256(Encoding.UTF8.GetBytes(parola)))
        {
            int ozetBoyu = 32;
            int blokSayisi = (int)Math.Ceiling((double)uzunluk / ozetBoyu);
            byte[] sonuc = new byte[blokSayisi * ozetBoyu];

            for (int blok = 1; blok <= blokSayisi; blok++)
            {
                byte[] girdi = new byte[tuz.Length + 4];
                Buffer.BlockCopy(tuz, 0, girdi, 0, tuz.Length);
                girdi[tuz.Length + 0] = (byte)(blok >> 24);
                girdi[tuz.Length + 1] = (byte)(blok >> 16);
                girdi[tuz.Length + 2] = (byte)(blok >> 8);
                girdi[tuz.Length + 3] = (byte)(blok);

                byte[] u = hmac.ComputeHash(girdi);
                byte[] birikim = (byte[])u.Clone();
                for (int i = 1; i < dongu; i++)
                {
                    u = hmac.ComputeHash(u);
                    for (int j = 0; j < ozetBoyu; j++) birikim[j] ^= u[j];
                }
                Buffer.BlockCopy(birikim, 0, sonuc, (blok - 1) * ozetBoyu, ozetBoyu);
            }

            byte[] kesilmis = new byte[uzunluk];
            Buffer.BlockCopy(sonuc, 0, kesilmis, 0, uzunluk);
            return kesilmis;
        }
    }

    /// <summary>Parola kurallari. Yeterince guclu degilse sebebini dondurur.</summary>
    public static string ParolaKontrol(string parola)
    {
        if (string.IsNullOrEmpty(parola) || parola.Length < 8)
            return "Parola en az 8 karakter olmalı.";

        bool buyuk = false, kucuk = false, rakam = false;
        foreach (char c in parola)
        {
            if (char.IsUpper(c)) buyuk = true;
            else if (char.IsLower(c)) kucuk = true;
            else if (char.IsDigit(c)) rakam = true;
        }
        if (!buyuk || !kucuk || !rakam)
            return "Parola en az bir büyük harf, bir küçük harf ve bir rakam içermeli.";

        return null;
    }
}
