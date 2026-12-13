namespace GorselProg.Data;

public class KitapKaydi
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Yazar { get; set; } = "";
    public string Tur { get; set; } = "";
    public int Sayfa { get; set; }
    public string Raf { get; set; } = "";
    public int Adet { get; set; }
    public string Isbn { get; set; } = "";
}

public class OgrenciKaydi
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Soyad { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string Mail { get; set; } = "";
    public string AdSoyad => $"{Ad} {Soyad}";
}

public class OduncKaydi
{
    public int Id { get; set; }
    public int OgrenciId { get; set; }
    public int KitapId { get; set; }
    public DateTime Verilis { get; set; }
    public DateTime SonTeslim { get; set; }
    public DateTime? Iade { get; set; }
    public decimal CezaTL { get; set; }
    public bool Acik => Iade == null;
    public int GecenGun => Acik && SonTeslim.Date < DateTime.Today
        ? (DateTime.Today - SonTeslim.Date).Days
        : 0;
}

public static class OrnekDepo
{
    public static List<KitapKaydi> Kitaplar { get; } = new();
    public static List<OgrenciKaydi> Ogrenciler { get; } = new();
    public static List<OduncKaydi> Oduncler { get; } = new();

    public static void Yukle()
    {
        Kitaplar.Clear();
        Ogrenciler.Clear();
        Oduncler.Clear();
        Db.Oku(Kitaplar, Ogrenciler, Oduncler);
    }

    public static int BugunOduncSayisi => Oduncler.Count(o => o.Verilis.Date == DateTime.Today);
    public static decimal BugunCeza => Oduncler.Where(o => o.Iade?.Date == DateTime.Today).Sum(o => o.CezaTL);
    public static int GecikenSayisi => Oduncler.Count(o => o.GecenGun > 0);

    /// <summary>Bugün dahil son günlerde verilen ve iade edilen kitap sayıları, eskiden yeniye.</summary>
    public static List<(DateTime Gun, int Verilen, int Iade)> SonGunler(int gunSayisi) =>
        Enumerable.Range(0, gunSayisi)
            .Select(i => DateTime.Today.AddDays(i - gunSayisi + 1))
            .Select(gun => (gun, Oduncler.Count(o => o.Verilis.Date == gun), Oduncler.Count(o => o.Iade?.Date == gun)))
            .ToList();

    public static IEnumerable<OduncKaydi> AcikOduncler() => Oduncler.Where(o => o.Acik).OrderBy(o => o.SonTeslim).ThenBy(o => o.Id);
    public static IEnumerable<OduncKaydi> BugununOduncleri() => Oduncler.Where(o => o.Verilis.Date == DateTime.Today);

    public static OgrenciKaydi Ogrenci(int id) => Ogrenciler.First(o => o.Id == id);
    public static KitapKaydi Kitap(int id) => Kitaplar.First(k => k.Id == id);

    public static void EkleKitap(KitapKaydi kitap)
    {
        kitap.Id = Db.KitapEkle(kitap);
        Kitaplar.Add(kitap);
    }

    public static void GuncelleKitap(KitapKaydi kitap)
    {
        // Liste, veritabanı kaydı başarılı olduktan sonra değişir.
        Db.KitapGuncelle(kitap);
        Kitaplar[Kitaplar.FindIndex(k => k.Id == kitap.Id)] = kitap;
    }

    public static string? SilKitap(int id)
    {
        if (Oduncler.Any(o => o.KitapId == id))
            return "Bu kitabın ödünç kaydı var. Silinemez.";
        Db.KitapSil(id);
        Kitaplar.RemoveAll(k => k.Id == id);
        return null;
    }

    /// <summary>Aynı telefonu kullanan başka bir üye varsa onu döndürür.</summary>
    public static OgrenciKaydi? TelefonuKullanan(string telefon, int haricId)
    {
        var aranan = TelefonSade(telefon);
        return aranan.Length == 0
            ? null
            : Ogrenciler.FirstOrDefault(o => o.Id != haricId && TelefonSade(o.Telefon) == aranan);
    }

    // "0532 000 10 42", "+90 532 000 10 42" ve "5320001042" aynı numara sayılır.
    private static string TelefonSade(string telefon)
    {
        var rakamlar = string.Concat(telefon.Where(char.IsAsciiDigit));
        return rakamlar.Length > 10 ? rakamlar[^10..] : rakamlar;
    }

    public static void EkleOgrenci(OgrenciKaydi ogrenci)
    {
        ogrenci.Id = Db.UyeEkle(ogrenci);
        Ogrenciler.Add(ogrenci);
    }

    public static void GuncelleOgrenci(OgrenciKaydi ogrenci)
    {
        Db.UyeGuncelle(ogrenci);
        Ogrenciler[Ogrenciler.FindIndex(o => o.Id == ogrenci.Id)] = ogrenci;
    }

    public static string? SilOgrenci(int id)
    {
        if (Oduncler.Any(o => o.OgrenciId == id))
            return "Bu üyenin ödünç kaydı var. Silinemez.";
        Db.UyeSil(id);
        Ogrenciler.RemoveAll(o => o.Id == id);
        return null;
    }

    public static string? OduncVer(int ogrenciId, int kitapId, DateTime sonTeslim)
    {
        if (sonTeslim.Date < DateTime.Today)
            return "Son teslim tarihi bugünden önce olamaz.";
        var kitap = Kitap(kitapId);
        if (kitap.Adet <= 0)
            return "Bu kitabın stokta kopyası yok.";

        var kayit = new OduncKaydi
        {
            OgrenciId = ogrenciId,
            KitapId = kitapId,
            Verilis = DateTime.Today,
            SonTeslim = sonTeslim.Date
        };
        kayit.Id = Db.OduncVer(kayit);
        kitap.Adet--;
        Oduncler.Add(kayit);
        return null;
    }

    public static string? IadeAl(int oduncId)
    {
        var odunc = Oduncler.First(o => o.Id == oduncId);
        if (!odunc.Acik)
            return "Bu ödünç zaten iade edilmiş.";
        var gun = odunc.SonTeslim.Date < DateTime.Today ? (DateTime.Today - odunc.SonTeslim.Date).Days : 0;
        var ceza = gun * 5m;
        Db.IadeAl(oduncId, odunc.KitapId, ceza);
        odunc.CezaTL = ceza;
        odunc.Iade = DateTime.Today;
        Kitap(odunc.KitapId).Adet++;
        return null;
    }
}
