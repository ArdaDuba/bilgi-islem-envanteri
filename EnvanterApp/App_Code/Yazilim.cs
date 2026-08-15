using System;
using System.Collections.Generic;
using System.Xml.Serialization;

/// <summary>
/// Bir yazilim lisansi kaydi. Cihazlardan bagimsiz, ayri bir dosyada tutulur
/// (App_Data/yazilimlar.xml). Yalnizca yoneticiler gorebilir/yonetebilir.
/// Tarihler ISO (yyyy-MM-dd) metin olarak saklanir.
/// </summary>
public class Yazilim
{
    public int Id { get; set; }
    public string Ad { get; set; }              // Yazilim adi
    public string Firma { get; set; }
    public string IlgiliKisi { get; set; }      // Ilgili kisi
    public string Telefon { get; set; }         // Firma telefonu
    public string BaslangicTarihi { get; set; } // Lisans baslangici (ISO)
    public string BitisTarihi { get; set; }     // Lisans bitisi (ISO)
    public string Durum { get; set; }           // Aktif / Pasif
    public string Notlar { get; set; }
    public string KayitZamani { get; set; }
    public string GuncellemeZamani { get; set; }

    public Yazilim()
    {
        Durum = "Aktif";
    }

    /// <summary>Pasif degilse aktif kabul edilir.</summary>
    [XmlIgnore]
    public bool AktifMi
    {
        get { return !string.Equals((Durum ?? "").Trim(), "Pasif", StringComparison.OrdinalIgnoreCase); }
    }

    /// <summary>
    /// Lisans bitisine kalan gun sayisi. Bitis tarihi yoksa/çozulemezse null.
    /// Negatif deger suresi gecmis demektir.
    /// </summary>
    [XmlIgnore]
    public int? KalanGun
    {
        get
        {
            DateTime bit;
            if (!Cihaz.TarihCoz(BitisTarihi, out bit)) return null;
            return (int)(bit.Date - DateTime.Now.Date).TotalDays;
        }
    }
}

/// <summary>yazilimlar.xml dosyasinin kok elemani.</summary>
public class YazilimVerisi
{
    public int SonId { get; set; }
    public List<Yazilim> Yazilimlar { get; set; }

    public YazilimVerisi()
    {
        Yazilimlar = new List<Yazilim>();
    }
}
