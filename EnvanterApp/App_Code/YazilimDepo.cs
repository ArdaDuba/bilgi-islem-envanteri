using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Web;
using System.Xml.Serialization;

/// <summary>
/// Yazilim lisanslari App_Data/yazilimlar.xml dosyasinda tutulur.
/// Cihaz verisinden (envanter.xml) tamamen ayridir; boylece cihaz
/// deploylari veriyi etkilemez.
/// </summary>
public static class YazilimDepo
{
    private static readonly ReaderWriterLockSlim Kilit = new ReaderWriterLockSlim();
    private static readonly object BaslatmaKilidi = new object();
    private static readonly XmlSerializer Serilestirici = new XmlSerializer(typeof(YazilimVerisi));
    private static YazilimVerisi _veri;

    private static string DosyaYolu
    {
        get { return HttpContext.Current.Server.MapPath("~/App_Data/yazilimlar.xml"); }
    }

    private static void Hazirla()
    {
        if (_veri != null) return;
        lock (BaslatmaKilidi)
        {
            if (_veri != null) return;
            string yol = DosyaYolu;
            if (File.Exists(yol))
            {
                using (FileStream fs = new FileStream(yol, FileMode.Open, FileAccess.Read, FileShare.Read))
                    _veri = (YazilimVerisi)Serilestirici.Deserialize(fs);
            }
            else
            {
                _veri = new YazilimVerisi();
            }
            if (_veri.Yazilimlar == null) _veri.Yazilimlar = new List<Yazilim>();
        }
    }

    private static void Kaydet()
    {
        string yol = DosyaYolu;
        string gecici = yol + ".tmp";
        using (FileStream fs = new FileStream(gecici, FileMode.Create, FileAccess.Write, FileShare.None))
            Serilestirici.Serialize(fs, _veri);
        if (File.Exists(yol))
        {
            File.Copy(yol, yol + ".bak", true);
            File.Delete(yol);
        }
        File.Move(gecici, yol);
    }

    /// <summary>Tum yazilimlar, ada gore sirali.</summary>
    public static List<Yazilim> Hepsi()
    {
        Hazirla();
        Kilit.EnterReadLock();
        try
        {
            List<Yazilim> l = new List<Yazilim>(_veri.Yazilimlar);
            l.Sort(delegate(Yazilim a, Yazilim b)
            {
                return string.Compare(Cihaz.Sadelestir(a.Ad), Cihaz.Sadelestir(b.Ad), StringComparison.Ordinal);
            });
            return l;
        }
        finally { Kilit.ExitReadLock(); }
    }

    public static Yazilim Getir(int id)
    {
        if (id <= 0) return null;
        Hazirla();
        Kilit.EnterReadLock();
        try
        {
            foreach (Yazilim y in _veri.Yazilimlar)
                if (y.Id == id) return y;
            return null;
        }
        finally { Kilit.ExitReadLock(); }
    }

    public static int Ekle(Yazilim y)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            _veri.SonId++;
            y.Id = _veri.SonId;
            y.KayitZamani = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            y.GuncellemeZamani = y.KayitZamani;
            _veri.Yazilimlar.Add(y);
            Kaydet();
            return y.Id;
        }
        finally { Kilit.ExitWriteLock(); }
    }

    public static void Guncelle(Yazilim y)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            for (int i = 0; i < _veri.Yazilimlar.Count; i++)
                if (_veri.Yazilimlar[i].Id == y.Id)
                {
                    y.KayitZamani = _veri.Yazilimlar[i].KayitZamani;
                    y.GuncellemeZamani = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
                    _veri.Yazilimlar[i] = y;
                    Kaydet();
                    return;
                }
        }
        finally { Kilit.ExitWriteLock(); }
    }

    public static void Sil(int id)
    {
        Hazirla();
        Kilit.EnterWriteLock();
        try
        {
            for (int i = 0; i < _veri.Yazilimlar.Count; i++)
                if (_veri.Yazilimlar[i].Id == id)
                {
                    _veri.Yazilimlar.RemoveAt(i);
                    Kaydet();
                    return;
                }
        }
        finally { Kilit.ExitWriteLock(); }
    }
}
