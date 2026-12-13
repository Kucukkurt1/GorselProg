using System.Data;
using Microsoft.Data.SqlClient;

namespace GorselProg.Data;

public static class Db
{
    public const string BaglantiCumlesi =
        "Server=localhost\\SQLEXPRESS;Database=KutuphaneDb;Trusted_Connection=True;TrustServerCertificate=True;";

    private const string MasterCumlesi =
        "Server=localhost\\SQLEXPRESS;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";

    public static void Hazirla()
    {
        using (var master = new SqlConnection(MasterCumlesi))
        {
            master.Open();
            using var olustur = new SqlCommand(
                "IF DB_ID(N'KutuphaneDb') IS NULL CREATE DATABASE KutuphaneDb;",
                master);
            olustur.ExecuteNonQuery();
        }

        using var db = Ac();
        TablolariKur(db);
        if (Say(db, "Kullanici") == 0)
            OrnekleriYaz(db);
    }

    public static bool GirisDogru(string kullaniciAdi, string sifre)
    {
        using var db = Ac();
        using var cmd = new SqlCommand(
            "SELECT Sifre FROM Kullanici WHERE KullaniciAdi = @KullaniciAdi", db);
        cmd.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
        // Şifre burada karşılaştırılır; SQL karşılaştırması büyük/küçük harfi ayırmaz.
        return cmd.ExecuteScalar() is string kayitli && kayitli == sifre;
    }

    public static void Oku(List<KitapKaydi> kitaplar, List<OgrenciKaydi> uyeler, List<OduncKaydi> oduncler)
    {
        using var db = Ac();
        using (var cmd = new SqlCommand(
            "SELECT Id, Ad, Yazar, Tur, Sayfa, Raf, Adet, Isbn FROM Kitap ORDER BY Id", db))
        using (var oku = cmd.ExecuteReader())
        {
            while (oku.Read())
            {
                kitaplar.Add(KitapSatiri(oku));
            }
        }

        using (var cmd = new SqlCommand(
            "SELECT Id, Ad, Soyad, Telefon, Mail FROM Uye ORDER BY Id", db))
        using (var oku = cmd.ExecuteReader())
        {
            while (oku.Read())
            {
                uyeler.Add(UyeSatiri(oku));
            }
        }

        using (var cmd = new SqlCommand(
            "SELECT Id, UyeId, KitapId, VerilisTarihi, SonTeslim, IadeTarihi, CezaTL FROM Odunc ORDER BY Id", db))
        using (var oku = cmd.ExecuteReader())
        {
            while (oku.Read())
            {
                oduncler.Add(new OduncKaydi
                {
                    Id = oku.GetInt32(0),
                    OgrenciId = oku.GetInt32(1),
                    KitapId = oku.GetInt32(2),
                    Verilis = oku.GetDateTime(3),
                    SonTeslim = oku.GetDateTime(4),
                    Iade = oku.IsDBNull(5) ? null : oku.GetDateTime(5),
                    CezaTL = oku.GetDecimal(6)
                });
            }
        }
    }

    /// <summary>Kitapları ada, yazara, türe ve rafa göre arar. Boş bırakılan ölçüt dikkate alınmaz.</summary>
    public static List<KitapKaydi> KitapAra(string ad, string yazar, string tur, string raf)
    {
        using var db = Ac();
        // Turkish_CI_AS: büyük/küçük harf ayırmaz, İ/i ve I/ı harflerini Türkçeye göre eşler.
        using var cmd = new SqlCommand(
            """
            SELECT Id, Ad, Yazar, Tur, Sayfa, Raf, Adet, Isbn
            FROM Kitap
            WHERE (@Ad = N'' OR Ad COLLATE Turkish_CI_AS LIKE N'%' + @Ad + N'%')
              AND (@Yazar = N'' OR Yazar COLLATE Turkish_CI_AS LIKE N'%' + @Yazar + N'%')
              AND (@Tur = N'' OR Tur = @Tur)
              AND (@Raf = N'' OR Raf = @Raf)
            ORDER BY Yazar COLLATE Turkish_CI_AS, Ad COLLATE Turkish_CI_AS
            """,
            db);
        cmd.Parameters.AddWithValue("@Ad", LikeMetni(ad));
        cmd.Parameters.AddWithValue("@Yazar", LikeMetni(yazar));
        cmd.Parameters.AddWithValue("@Tur", tur);
        cmd.Parameters.AddWithValue("@Raf", raf);
        using var oku = cmd.ExecuteReader();
        var sonuc = new List<KitapKaydi>();
        while (oku.Read())
            sonuc.Add(KitapSatiri(oku));
        return sonuc;
    }

    /// <summary>Üyeleri ad, soyad, telefon veya e-postaya göre arar. Sayı yazılırsa Id ile de eşler.</summary>
    public static List<OgrenciKaydi> UyeAra(string aranan)
    {
        using var db = Ac();
        using var cmd = new SqlCommand(
            """
            SELECT Id, Ad, Soyad, Telefon, Mail
            FROM Uye
            WHERE @Aranan = N''
               OR (Ad + N' ' + Soyad) COLLATE Turkish_CI_AS LIKE N'%' + @Aranan + N'%'
               OR Telefon LIKE N'%' + @Aranan + N'%'
               OR Mail COLLATE Turkish_CI_AS LIKE N'%' + @Aranan + N'%'
               OR Id = TRY_CONVERT(INT, @Aranan)
            ORDER BY Ad COLLATE Turkish_CI_AS, Soyad COLLATE Turkish_CI_AS
            """,
            db);
        cmd.Parameters.AddWithValue("@Aranan", LikeMetni(aranan));
        using var oku = cmd.ExecuteReader();
        var sonuc = new List<OgrenciKaydi>();
        while (oku.Read())
            sonuc.Add(UyeSatiri(oku));
        return sonuc;
    }

    public static int KitapEkle(KitapKaydi kitap)
    {
        using var db = Ac();
        using var cmd = new SqlCommand(
            """
            INSERT INTO Kitap (Ad, Yazar, Tur, Sayfa, Raf, Adet, Isbn)
            VALUES (@Ad, @Yazar, @Tur, @Sayfa, @Raf, @Adet, @Isbn);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """,
            db);
        KitapParam(cmd, kitap);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static void KitapGuncelle(KitapKaydi kitap)
    {
        using var db = Ac();
        using var cmd = new SqlCommand(
            """
            UPDATE Kitap
            SET Ad = @Ad, Yazar = @Yazar, Tur = @Tur, Sayfa = @Sayfa, Raf = @Raf, Adet = @Adet, Isbn = @Isbn
            WHERE Id = @Id
            """,
            db);
        cmd.Parameters.AddWithValue("@Id", kitap.Id);
        KitapParam(cmd, kitap);
        cmd.ExecuteNonQuery();
    }

    public static void KitapSil(int id)
    {
        using var db = Ac();
        using var cmd = new SqlCommand("DELETE FROM Kitap WHERE Id = @Id", db);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    public static int UyeEkle(OgrenciKaydi uye)
    {
        using var db = Ac();
        using var cmd = new SqlCommand(
            """
            INSERT INTO Uye (Ad, Soyad, Telefon, Mail)
            VALUES (@Ad, @Soyad, @Telefon, @Mail);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """,
            db);
        UyeParam(cmd, uye);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static void UyeGuncelle(OgrenciKaydi uye)
    {
        using var db = Ac();
        using var cmd = new SqlCommand(
            "UPDATE Uye SET Ad = @Ad, Soyad = @Soyad, Telefon = @Telefon, Mail = @Mail WHERE Id = @Id",
            db);
        cmd.Parameters.AddWithValue("@Id", uye.Id);
        UyeParam(cmd, uye);
        cmd.ExecuteNonQuery();
    }

    public static void UyeSil(int id)
    {
        using var db = Ac();
        using var cmd = new SqlCommand("DELETE FROM Uye WHERE Id = @Id", db);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    public static int OduncVer(OduncKaydi kayit)
    {
        using var db = Ac();
        using var tr = db.BeginTransaction();
        using (var stok = new SqlCommand(
            "UPDATE Kitap SET Adet = Adet - 1 WHERE Id = @Id AND Adet > 0", db, tr))
        {
            stok.Parameters.AddWithValue("@Id", kayit.KitapId);
            if (stok.ExecuteNonQuery() == 0)
            {
                tr.Rollback();
                throw new InvalidOperationException("Bu kitabın stokta kopyası yok.");
            }
        }

        using var cmd = new SqlCommand(
            """
            INSERT INTO Odunc (UyeId, KitapId, VerilisTarihi, SonTeslim, CezaTL)
            VALUES (@UyeId, @KitapId, @Verilis, @SonTeslim, 0);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """,
            db, tr);
        cmd.Parameters.AddWithValue("@UyeId", kayit.OgrenciId);
        cmd.Parameters.AddWithValue("@KitapId", kayit.KitapId);
        cmd.Parameters.AddWithValue("@Verilis", kayit.Verilis.Date);
        cmd.Parameters.AddWithValue("@SonTeslim", kayit.SonTeslim.Date);
        var id = Convert.ToInt32(cmd.ExecuteScalar());
        tr.Commit();
        return id;
    }

    public static void IadeAl(int oduncId, int kitapId, decimal ceza)
    {
        using var db = Ac();
        using var tr = db.BeginTransaction();
        using (var iade = new SqlCommand(
            """
            UPDATE Odunc
            SET IadeTarihi = CAST(GETDATE() AS date), CezaTL = @Ceza
            WHERE Id = @Id AND IadeTarihi IS NULL
            """,
            db, tr))
        {
            iade.Parameters.AddWithValue("@Id", oduncId);
            iade.Parameters.AddWithValue("@Ceza", ceza);
            if (iade.ExecuteNonQuery() == 0)
            {
                tr.Rollback();
                throw new InvalidOperationException("Bu ödünç zaten iade edilmiş.");
            }
        }

        using (var stok = new SqlCommand("UPDATE Kitap SET Adet = Adet + 1 WHERE Id = @Id", db, tr))
        {
            stok.Parameters.AddWithValue("@Id", kitapId);
            stok.ExecuteNonQuery();
        }

        tr.Commit();
    }

    // LIKE içinde özel anlamı olan karakterler düz yazı olarak aranır.
    private static string LikeMetni(string metin) =>
        metin.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");

    private static KitapKaydi KitapSatiri(SqlDataReader oku) => new()
    {
        Id = oku.GetInt32(0),
        Ad = oku.GetString(1),
        Yazar = oku.GetString(2),
        Tur = oku.GetString(3),
        Sayfa = oku.GetInt32(4),
        Raf = oku.GetString(5),
        Adet = oku.GetInt32(6),
        Isbn = oku.IsDBNull(7) ? "" : oku.GetString(7)
    };

    private static OgrenciKaydi UyeSatiri(SqlDataReader oku) => new()
    {
        Id = oku.GetInt32(0),
        Ad = oku.GetString(1),
        Soyad = oku.GetString(2),
        Telefon = oku.IsDBNull(3) ? "" : oku.GetString(3),
        Mail = oku.IsDBNull(4) ? "" : oku.GetString(4)
    };

    private static SqlConnection Ac()
    {
        var db = new SqlConnection(BaglantiCumlesi);
        db.Open();
        return db;
    }

    private static int Say(SqlConnection db, string tablo)
    {
        using var cmd = new SqlCommand($"SELECT COUNT(1) FROM {tablo}", db);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private static void TablolariKur(SqlConnection db)
    {
        const string sql = """
            IF OBJECT_ID(N'Kullanici', N'U') IS NULL
            CREATE TABLE Kullanici (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                KullaniciAdi NVARCHAR(50) NOT NULL UNIQUE,
                Sifre NVARCHAR(50) NOT NULL
            );
            IF OBJECT_ID(N'Uye', N'U') IS NULL
            CREATE TABLE Uye (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Ad NVARCHAR(50) NOT NULL,
                Soyad NVARCHAR(50) NOT NULL,
                Telefon NVARCHAR(20) NULL,
                Mail NVARCHAR(100) NULL
            );
            IF OBJECT_ID(N'Kitap', N'U') IS NULL
            CREATE TABLE Kitap (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Ad NVARCHAR(150) NOT NULL,
                Yazar NVARCHAR(100) NOT NULL,
                Tur NVARCHAR(40) NOT NULL,
                Sayfa INT NOT NULL,
                Raf NVARCHAR(20) NOT NULL,
                Adet INT NOT NULL,
                Isbn NVARCHAR(20) NULL
            );
            IF OBJECT_ID(N'Odunc', N'U') IS NULL
            CREATE TABLE Odunc (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                UyeId INT NOT NULL REFERENCES Uye(Id),
                KitapId INT NOT NULL REFERENCES Kitap(Id),
                VerilisTarihi DATE NOT NULL,
                SonTeslim DATE NOT NULL,
                IadeTarihi DATE NULL,
                CezaTL DECIMAL(10,2) NOT NULL CONSTRAINT DF_Odunc_Ceza DEFAULT 0
            );
            """;
        using var cmd = new SqlCommand(sql, db);
        cmd.ExecuteNonQuery();
    }

    private static void OrnekleriYaz(SqlConnection db)
    {
        using var tr = db.BeginTransaction();
        Calistir(db, tr, "INSERT INTO Kullanici (KullaniciAdi, Sifre) VALUES (N'gorevli', N'1234')");

        Uye(db, tr, "Elif", "Yılmaz", "532 000 10 42", "elif.yilmaz@posta.com");
        Uye(db, tr, "Kerem", "Aydın", "532 000 09 87", "kerem.aydin@posta.com");
        Uye(db, tr, "Zeynep", "Demir", "532 000 11 04", "zeynep.demir@posta.com");
        Uye(db, tr, "Mert", "Kaya", "532 000 12 08", "mert.kaya@posta.com");
        Uye(db, tr, "Ayşe", "Koç", "533 214 44 10", "ayse.koc@posta.com");
        Uye(db, tr, "Deniz", "Şahin", "535 778 19 20", "deniz.sahin@posta.com");
        Uye(db, tr, "Ali", "Çelik", "536 000 14 21", "ali.celik@posta.com");
        Uye(db, tr, "Fatma", "Arslan", "537 000 15 32", "fatma.arslan@posta.com");
        Uye(db, tr, "Burak", "Doğan", "538 000 16 43", "burak.dogan@posta.com");
        Uye(db, tr, "Selin", "Yıldız", "539 000 17 54", "selin.yildiz@posta.com");
        Uye(db, tr, "Emre", "Öztürk", "541 000 18 65", "emre.ozturk@posta.com");
        Uye(db, tr, "Merve", "Aksoy", "542 000 19 76", "merve.aksoy@posta.com");
        Uye(db, tr, "Can", "Polat", "543 000 20 87", "can.polat@posta.com");
        Uye(db, tr, "İrem", "Güneş", "544 000 21 98", "irem.gunes@posta.com");

        Kitap(db, tr, "Suç ve Ceza", "Fyodor Dostoyevski", "Roman", 687, "A-12", 2, "9789750719387");
        Kitap(db, tr, "Tutunamayanlar", "Oğuz Atay", "Roman", 724, "A-04", 2, "9789754700114");
        Kitap(db, tr, "Tehlikeli Oyunlar", "Oğuz Atay", "Roman", 512, "A-05", 1, "9789754703627");
        Kitap(db, tr, "Saatleri Ayarlama Enstitüsü", "Ahmet Hamdi Tanpınar", "Roman", 389, "B-02", 2, "9789750802955");
        Kitap(db, tr, "İnce Memed", "Yaşar Kemal", "Roman", 436, "B-11", 1, "9789750803532");
        Kitap(db, tr, "Kürk Mantolu Madonna", "Sabahattin Ali", "Roman", 160, "C-03", 1, "9789753638029");
        Kitap(db, tr, "Simyacı", "Paulo Coelho", "Roman", 188, "C-08", 0, "9789750726439");
        Kitap(db, tr, "Semaver", "Sait Faik Abasıyanık", "Öykü", 176, "A-01", 2, "9789753630405");
        Kitap(db, tr, "Memleket Hikâyeleri", "Refik Halit Karay", "Öykü", 224, "A-02", 1, "9789750802412");
        Kitap(db, tr, "Üvercinka", "Cemal Süreya", "Şiir", 96, "A-02", 2, "9789750806120");
        Kitap(db, tr, "Safahat", "Mehmet Akif Ersoy", "Şiir", 528, "D-06", 1, "9789754378021");
        Kitap(db, tr, "Günlerin Getirdiği", "Nurullah Ataç", "Deneme", 208, "B-08", 1, "9789750807714");
        Kitap(db, tr, "Nutuk", "Mustafa Kemal Atatürk", "Tarih", 640, "D-01", 1, "9789751602211");
        Kitap(db, tr, "Devlet", "Platon", "Felsefe", 416, "D-06", 2, "9789750802948");
        Kitap(db, tr, "Zamanın Kısa Tarihi", "Stephen Hawking", "Bilim", 248, "B-08", 2, "9789754030123");
        Kitap(db, tr, "Küçük Prens", "Antoine de Saint-Exupéry", "Çocuk", 96, "C-03", 3, "9789750738609");
        Kitap(db, tr, "Steve Jobs", "Walter Isaacson", "Biyografi", 592, "D-01", 1, "9789750819786");
        Kitap(db, tr, "Doğu Ekspresinde Cinayet", "Agatha Christie", "Polisiye", 274, "B-11", 2, "9789752101234");
        Kitap(db, tr, "Ve Sonra Hiç Kalmadı", "Agatha Christie", "Polisiye", 256, "A-12", 1, "9789752102988");
        Kitap(db, tr, "Çalıkuşu", "Reşat Nuri Güntekin", "Roman", 544, "A-04", 1, null);
        Kitap(db, tr, "Aşk-ı Memnu", "Halit Ziya Uşaklıgil", "Roman", 520, "A-05", 2, null);
        Kitap(db, tr, "Kuyucaklı Yusuf", "Sabahattin Ali", "Roman", 220, "C-03", 1, null);
        Kitap(db, tr, "1984", "George Orwell", "Roman", 352, "C-08", 2, null);
        Kitap(db, tr, "Hayvan Çiftliği", "George Orwell", "Roman", 152, "C-08", 3, null);
        Kitap(db, tr, "Sefiller", "Victor Hugo", "Roman", 1200, "D-06", 0, null);
        Kitap(db, tr, "Dönüşüm", "Franz Kafka", "Öykü", 104, "B-02", 2, null);
        Kitap(db, tr, "Şeker Portakalı", "José Mauro de Vasconcelos", "Çocuk", 184, "C-03", 1, null);
        Kitap(db, tr, "Otuz Beş Yaş", "Cahit Sıtkı Tarancı", "Şiir", 240, "A-02", 2, null);
        Kitap(db, tr, "Denemeler", "Montaigne", "Deneme", 304, "B-08", 1, null);
        Kitap(db, tr, "Kızıl Dosya", "Arthur Conan Doyle", "Polisiye", 176, "B-11", 1, null);
        Kitap(db, tr, "Kozmos", "Carl Sagan", "Bilim", 384, "B-08", 1, null);

        Odunc(db, tr, "Elif", "Yılmaz", "Suç ve Ceza", 0, 8, null, 0);
        Odunc(db, tr, "Kerem", "Aydın", "Simyacı", -10, -4, null, 0);
        Odunc(db, tr, "Zeynep", "Demir", "Kürk Mantolu Madonna", -2, 6, null, 0);
        Odunc(db, tr, "Mert", "Kaya", "İnce Memed", -8, -2, 0, 10);
        Odunc(db, tr, "Ayşe", "Koç", "Tutunamayanlar", -21, -14, -16, 0);
        Odunc(db, tr, "Deniz", "Şahin", "Üvercinka", -21, -15, -17, 0);
        Odunc(db, tr, "Elif", "Yılmaz", "Semaver", -16, -9, -11, 0);
        Odunc(db, tr, "Mert", "Kaya", "Safahat", -16, -10, -6, 20);
        Odunc(db, tr, "Kerem", "Aydın", "Doğu Ekspresinde Cinayet", -11, -4, -5, 0);
        Odunc(db, tr, "Zeynep", "Demir", "Küçük Prens", -11, -6, -3, 15);
        Odunc(db, tr, "Ayşe", "Koç", "Nutuk", -9, -2, -1, 5);
        Odunc(db, tr, "Deniz", "Şahin", "Devlet", -5, 1, -1, 0);
        Odunc(db, tr, "Ali", "Çelik", "Suç ve Ceza", -28, -21, -20, 5);
        Odunc(db, tr, "Selin", "Yıldız", "Kürk Mantolu Madonna", -26, -19, -19, 0);
        Odunc(db, tr, "Burak", "Doğan", "İnce Memed", -25, -18, -20, 0);
        Odunc(db, tr, "Can", "Polat", "Simyacı", -24, -17, -15, 10);
        Odunc(db, tr, "İrem", "Güneş", "Üvercinka", -22, -15, -16, 0);
        Odunc(db, tr, "Merve", "Aksoy", "Ve Sonra Hiç Kalmadı", -20, -13, -14, 0);
        Odunc(db, tr, "Emre", "Öztürk", "Saatleri Ayarlama Enstitüsü", -15, -8, -6, 10);
        Odunc(db, tr, "Burak", "Doğan", "Sefiller", -14, -7, null, 0);
        Odunc(db, tr, "Fatma", "Arslan", "Zamanın Kısa Tarihi", -13, -6, -5, 5);
        Odunc(db, tr, "Ali", "Çelik", "Denemeler", -12, -5, 0, 25);
        Odunc(db, tr, "Fatma", "Arslan", "Tehlikeli Oyunlar", -12, -5, null, 0);
        Odunc(db, tr, "Merve", "Aksoy", "Günlerin Getirdiği", -11, -4, -4, 0);
        Odunc(db, tr, "Selin", "Yıldız", "Otuz Beş Yaş", -10, -3, 0, 15);
        Odunc(db, tr, "Can", "Polat", "Steve Jobs", -9, 1, 0, 0);
        Odunc(db, tr, "İrem", "Güneş", "Kızıl Dosya", -9, -2, null, 0);
        Odunc(db, tr, "Merve", "Aksoy", "Semaver", -6, 1, -3, 0);
        Odunc(db, tr, "Can", "Polat", "Tutunamayanlar", -6, 1, null, 0);
        Odunc(db, tr, "Emre", "Öztürk", "Nutuk", -5, 2, -2, 0);
        Odunc(db, tr, "Selin", "Yıldız", "Hayvan Çiftliği", -4, 3, -1, 0);
        Odunc(db, tr, "İrem", "Güneş", "Küçük Prens", -3, 4, null, 0);
        Odunc(db, tr, "Can", "Polat", "Dönüşüm", -3, 4, null, 0);
        Odunc(db, tr, "Ali", "Çelik", "Safahat", -3, 4, -1, 0);
        Odunc(db, tr, "Merve", "Aksoy", "Kuyucaklı Yusuf", -2, 5, null, 0);
        Odunc(db, tr, "Fatma", "Arslan", "Çalıkuşu", -1, 6, null, 0);
        Odunc(db, tr, "Burak", "Doğan", "Devlet", -1, 6, null, 0);
        Odunc(db, tr, "Ali", "Çelik", "1984", 0, 7, null, 0);
        Odunc(db, tr, "Selin", "Yıldız", "Şeker Portakalı", 0, 10, null, 0);
        Odunc(db, tr, "Emre", "Öztürk", "Kozmos", 0, 7, null, 0);
        tr.Commit();
    }

    private static void Uye(SqlConnection db, SqlTransaction tr, string ad, string soyad, string telefon, string mail)
    {
        using var cmd = new SqlCommand(
            "INSERT INTO Uye (Ad, Soyad, Telefon, Mail) VALUES (@Ad, @Soyad, @Telefon, @Mail)", db, tr);
        cmd.Parameters.AddWithValue("@Ad", ad);
        cmd.Parameters.AddWithValue("@Soyad", soyad);
        cmd.Parameters.AddWithValue("@Telefon", telefon);
        cmd.Parameters.AddWithValue("@Mail", mail);
        cmd.ExecuteNonQuery();
    }

    private static void Kitap(SqlConnection db, SqlTransaction tr, string ad, string yazar, string tur, int sayfa, string raf, int adet, string? isbn)
    {
        using var cmd = new SqlCommand(
            "INSERT INTO Kitap (Ad, Yazar, Tur, Sayfa, Raf, Adet, Isbn) VALUES (@Ad, @Yazar, @Tur, @Sayfa, @Raf, @Adet, @Isbn)",
            db, tr);
        cmd.Parameters.AddWithValue("@Ad", ad);
        cmd.Parameters.AddWithValue("@Yazar", yazar);
        cmd.Parameters.AddWithValue("@Tur", tur);
        cmd.Parameters.AddWithValue("@Sayfa", sayfa);
        cmd.Parameters.AddWithValue("@Raf", raf);
        cmd.Parameters.AddWithValue("@Adet", adet);
        cmd.Parameters.AddWithValue("@Isbn", (object?)isbn ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    private static void Odunc(SqlConnection db, SqlTransaction tr, string ad, string soyad, string kitap, int verilisGun, int sonTeslimGun, int? iadeGun, decimal ceza)
    {
        using var cmd = new SqlCommand(
            """
            INSERT INTO Odunc (UyeId, KitapId, VerilisTarihi, SonTeslim, IadeTarihi, CezaTL)
            SELECT u.Id, k.Id,
                   DATEADD(DAY, @Verilis, CAST(GETDATE() AS date)),
                   DATEADD(DAY, @Son, CAST(GETDATE() AS date)),
                   CASE WHEN @Iade IS NULL THEN NULL ELSE DATEADD(DAY, @Iade, CAST(GETDATE() AS date)) END,
                   @Ceza
            FROM Uye u
            INNER JOIN Kitap k ON k.Ad = @Kitap
            WHERE u.Ad = @Ad AND u.Soyad = @Soyad
            """,
            db, tr);
        cmd.Parameters.AddWithValue("@Ad", ad);
        cmd.Parameters.AddWithValue("@Soyad", soyad);
        cmd.Parameters.AddWithValue("@Kitap", kitap);
        cmd.Parameters.AddWithValue("@Verilis", verilisGun);
        cmd.Parameters.AddWithValue("@Son", sonTeslimGun);
        // Tür açıkça verilmezse NULL değer nvarchar gider ve DATEADD hata verir.
        cmd.Parameters.Add("@Iade", SqlDbType.Int).Value = (object?)iadeGun ?? DBNull.Value;
        cmd.Parameters.AddWithValue("@Ceza", ceza);
        cmd.ExecuteNonQuery();
    }

    private static void Calistir(SqlConnection db, SqlTransaction tr, string sql)
    {
        using var cmd = new SqlCommand(sql, db, tr);
        cmd.ExecuteNonQuery();
    }

    private static void KitapParam(SqlCommand cmd, KitapKaydi kitap)
    {
        cmd.Parameters.AddWithValue("@Ad", kitap.Ad);
        cmd.Parameters.AddWithValue("@Yazar", kitap.Yazar);
        cmd.Parameters.AddWithValue("@Tur", kitap.Tur);
        cmd.Parameters.AddWithValue("@Sayfa", kitap.Sayfa);
        cmd.Parameters.AddWithValue("@Raf", kitap.Raf);
        cmd.Parameters.AddWithValue("@Adet", kitap.Adet);
        cmd.Parameters.AddWithValue("@Isbn", string.IsNullOrWhiteSpace(kitap.Isbn) ? DBNull.Value : kitap.Isbn);
    }

    private static void UyeParam(SqlCommand cmd, OgrenciKaydi uye)
    {
        cmd.Parameters.AddWithValue("@Ad", uye.Ad);
        cmd.Parameters.AddWithValue("@Soyad", uye.Soyad);
        cmd.Parameters.AddWithValue("@Telefon", string.IsNullOrWhiteSpace(uye.Telefon) ? DBNull.Value : uye.Telefon);
        cmd.Parameters.AddWithValue("@Mail", string.IsNullOrWhiteSpace(uye.Mail) ? DBNull.Value : uye.Mail);
    }
}
