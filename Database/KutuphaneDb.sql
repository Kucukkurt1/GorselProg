IF DB_ID(N'KutuphaneDb') IS NULL
    CREATE DATABASE KutuphaneDb;
GO

USE KutuphaneDb;
GO

IF OBJECT_ID(N'Odunc', N'U') IS NOT NULL DROP TABLE Odunc;
IF OBJECT_ID(N'Kitap', N'U') IS NOT NULL DROP TABLE Kitap;
IF OBJECT_ID(N'Uye', N'U') IS NOT NULL DROP TABLE Uye;
IF OBJECT_ID(N'Kullanici', N'U') IS NOT NULL DROP TABLE Kullanici;
GO

CREATE TABLE Kullanici (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciAdi NVARCHAR(50) NOT NULL UNIQUE,
    Sifre NVARCHAR(50) NOT NULL
);

CREATE TABLE Uye (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    Telefon NVARCHAR(20) NULL,
    Mail NVARCHAR(100) NULL
);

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

CREATE TABLE Odunc (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UyeId INT NOT NULL REFERENCES Uye(Id),
    KitapId INT NOT NULL REFERENCES Kitap(Id),
    VerilisTarihi DATE NOT NULL,
    SonTeslim DATE NOT NULL,
    IadeTarihi DATE NULL,
    CezaTL DECIMAL(10,2) NOT NULL CONSTRAINT DF_Odunc_Ceza DEFAULT 0
);
GO

INSERT INTO Kullanici (KullaniciAdi, Sifre) VALUES (N'gorevli', N'1234');

INSERT INTO Uye (Ad, Soyad, Telefon, Mail) VALUES
    (N'Elif', N'Yılmaz', N'532 000 10 42', N'elif.yilmaz@posta.com'),
    (N'Kerem', N'Aydın', N'532 000 09 87', N'kerem.aydin@posta.com'),
    (N'Zeynep', N'Demir', N'532 000 11 04', N'zeynep.demir@posta.com'),
    (N'Mert', N'Kaya', N'532 000 12 08', N'mert.kaya@posta.com'),
    (N'Ayşe', N'Koç', N'533 214 44 10', N'ayse.koc@posta.com'),
    (N'Deniz', N'Şahin', N'535 778 19 20', N'deniz.sahin@posta.com'),
    (N'Ali', N'Çelik', N'536 000 14 21', N'ali.celik@posta.com'),
    (N'Fatma', N'Arslan', N'537 000 15 32', N'fatma.arslan@posta.com'),
    (N'Burak', N'Doğan', N'538 000 16 43', N'burak.dogan@posta.com'),
    (N'Selin', N'Yıldız', N'539 000 17 54', N'selin.yildiz@posta.com'),
    (N'Emre', N'Öztürk', N'541 000 18 65', N'emre.ozturk@posta.com'),
    (N'Merve', N'Aksoy', N'542 000 19 76', N'merve.aksoy@posta.com'),
    (N'Can', N'Polat', N'543 000 20 87', N'can.polat@posta.com'),
    (N'İrem', N'Güneş', N'544 000 21 98', N'irem.gunes@posta.com');

INSERT INTO Kitap (Ad, Yazar, Tur, Sayfa, Raf, Adet, Isbn) VALUES
    (N'Suç ve Ceza', N'Fyodor Dostoyevski', N'Roman', 687, N'A-12', 2, N'9789750719387'),
    (N'Tutunamayanlar', N'Oğuz Atay', N'Roman', 724, N'A-04', 2, N'9789754700114'),
    (N'Tehlikeli Oyunlar', N'Oğuz Atay', N'Roman', 512, N'A-05', 1, N'9789754703627'),
    (N'Saatleri Ayarlama Enstitüsü', N'Ahmet Hamdi Tanpınar', N'Roman', 389, N'B-02', 2, N'9789750802955'),
    (N'İnce Memed', N'Yaşar Kemal', N'Roman', 436, N'B-11', 1, N'9789750803532'),
    (N'Kürk Mantolu Madonna', N'Sabahattin Ali', N'Roman', 160, N'C-03', 1, N'9789753638029'),
    (N'Simyacı', N'Paulo Coelho', N'Roman', 188, N'C-08', 0, N'9789750726439'),
    (N'Semaver', N'Sait Faik Abasıyanık', N'Öykü', 176, N'A-01', 2, N'9789753630405'),
    (N'Memleket Hikâyeleri', N'Refik Halit Karay', N'Öykü', 224, N'A-02', 1, N'9789750802412'),
    (N'Üvercinka', N'Cemal Süreya', N'Şiir', 96, N'A-02', 2, N'9789750806120'),
    (N'Safahat', N'Mehmet Akif Ersoy', N'Şiir', 528, N'D-06', 1, N'9789754378021'),
    (N'Günlerin Getirdiği', N'Nurullah Ataç', N'Deneme', 208, N'B-08', 1, N'9789750807714'),
    (N'Nutuk', N'Mustafa Kemal Atatürk', N'Tarih', 640, N'D-01', 1, N'9789751602211'),
    (N'Devlet', N'Platon', N'Felsefe', 416, N'D-06', 2, N'9789750802948'),
    (N'Zamanın Kısa Tarihi', N'Stephen Hawking', N'Bilim', 248, N'B-08', 2, N'9789754030123'),
    (N'Küçük Prens', N'Antoine de Saint-Exupéry', N'Çocuk', 96, N'C-03', 3, N'9789750738609'),
    (N'Steve Jobs', N'Walter Isaacson', N'Biyografi', 592, N'D-01', 1, N'9789750819786'),
    (N'Doğu Ekspresinde Cinayet', N'Agatha Christie', N'Polisiye', 274, N'B-11', 2, N'9789752101234'),
    (N'Ve Sonra Hiç Kalmadı', N'Agatha Christie', N'Polisiye', 256, N'A-12', 1, N'9789752102988'),
    (N'Çalıkuşu', N'Reşat Nuri Güntekin', N'Roman', 544, N'A-04', 1, NULL),
    (N'Aşk-ı Memnu', N'Halit Ziya Uşaklıgil', N'Roman', 520, N'A-05', 2, NULL),
    (N'Kuyucaklı Yusuf', N'Sabahattin Ali', N'Roman', 220, N'C-03', 1, NULL),
    (N'1984', N'George Orwell', N'Roman', 352, N'C-08', 2, NULL),
    (N'Hayvan Çiftliği', N'George Orwell', N'Roman', 152, N'C-08', 3, NULL),
    (N'Sefiller', N'Victor Hugo', N'Roman', 1200, N'D-06', 0, NULL),
    (N'Dönüşüm', N'Franz Kafka', N'Öykü', 104, N'B-02', 2, NULL),
    (N'Şeker Portakalı', N'José Mauro de Vasconcelos', N'Çocuk', 184, N'C-03', 1, NULL),
    (N'Otuz Beş Yaş', N'Cahit Sıtkı Tarancı', N'Şiir', 240, N'A-02', 2, NULL),
    (N'Denemeler', N'Montaigne', N'Deneme', 304, N'B-08', 1, NULL),
    (N'Kızıl Dosya', N'Arthur Conan Doyle', N'Polisiye', 176, N'B-11', 1, NULL),
    (N'Kozmos', N'Carl Sagan', N'Bilim', 384, N'B-08', 1, NULL);
GO

INSERT INTO Odunc (UyeId, KitapId, VerilisTarihi, SonTeslim, IadeTarihi, CezaTL)
SELECT u.Id, k.Id, DATEADD(DAY, v.Verilis, CAST(GETDATE() AS date)), DATEADD(DAY, v.Son, CAST(GETDATE() AS date)),
       CASE WHEN v.Iade IS NULL THEN NULL ELSE DATEADD(DAY, v.Iade, CAST(GETDATE() AS date)) END, v.Ceza
FROM (VALUES
    (N'Elif', N'Yılmaz', N'Suç ve Ceza', 0, 8, CAST(NULL AS INT), CAST(0 AS DECIMAL(10,2))),
    (N'Kerem', N'Aydın', N'Simyacı', -10, -4, NULL, 0),
    (N'Zeynep', N'Demir', N'Kürk Mantolu Madonna', -2, 6, NULL, 0),
    (N'Mert', N'Kaya', N'İnce Memed', -8, -2, 0, 10),
    (N'Ayşe', N'Koç', N'Tutunamayanlar', -21, -14, -16, 0),
    (N'Deniz', N'Şahin', N'Üvercinka', -21, -15, -17, 0),
    (N'Elif', N'Yılmaz', N'Semaver', -16, -9, -11, 0),
    (N'Mert', N'Kaya', N'Safahat', -16, -10, -6, 20),
    (N'Kerem', N'Aydın', N'Doğu Ekspresinde Cinayet', -11, -4, -5, 0),
    (N'Zeynep', N'Demir', N'Küçük Prens', -11, -6, -3, 15),
    (N'Ayşe', N'Koç', N'Nutuk', -9, -2, -1, 5),
    (N'Deniz', N'Şahin', N'Devlet', -5, 1, -1, 0),
    (N'Ali', N'Çelik', N'Suç ve Ceza', -28, -21, -20, 5),
    (N'Selin', N'Yıldız', N'Kürk Mantolu Madonna', -26, -19, -19, 0),
    (N'Burak', N'Doğan', N'İnce Memed', -25, -18, -20, 0),
    (N'Can', N'Polat', N'Simyacı', -24, -17, -15, 10),
    (N'İrem', N'Güneş', N'Üvercinka', -22, -15, -16, 0),
    (N'Merve', N'Aksoy', N'Ve Sonra Hiç Kalmadı', -20, -13, -14, 0),
    (N'Emre', N'Öztürk', N'Saatleri Ayarlama Enstitüsü', -15, -8, -6, 10),
    (N'Burak', N'Doğan', N'Sefiller', -14, -7, NULL, 0),
    (N'Fatma', N'Arslan', N'Zamanın Kısa Tarihi', -13, -6, -5, 5),
    (N'Ali', N'Çelik', N'Denemeler', -12, -5, 0, 25),
    (N'Fatma', N'Arslan', N'Tehlikeli Oyunlar', -12, -5, NULL, 0),
    (N'Merve', N'Aksoy', N'Günlerin Getirdiği', -11, -4, -4, 0),
    (N'Selin', N'Yıldız', N'Otuz Beş Yaş', -10, -3, 0, 15),
    (N'Can', N'Polat', N'Steve Jobs', -9, 1, 0, 0),
    (N'İrem', N'Güneş', N'Kızıl Dosya', -9, -2, NULL, 0),
    (N'Merve', N'Aksoy', N'Semaver', -6, 1, -3, 0),
    (N'Can', N'Polat', N'Tutunamayanlar', -6, 1, NULL, 0),
    (N'Emre', N'Öztürk', N'Nutuk', -5, 2, -2, 0),
    (N'Selin', N'Yıldız', N'Hayvan Çiftliği', -4, 3, -1, 0),
    (N'İrem', N'Güneş', N'Küçük Prens', -3, 4, NULL, 0),
    (N'Can', N'Polat', N'Dönüşüm', -3, 4, NULL, 0),
    (N'Ali', N'Çelik', N'Safahat', -3, 4, -1, 0),
    (N'Merve', N'Aksoy', N'Kuyucaklı Yusuf', -2, 5, NULL, 0),
    (N'Fatma', N'Arslan', N'Çalıkuşu', -1, 6, NULL, 0),
    (N'Burak', N'Doğan', N'Devlet', -1, 6, NULL, 0),
    (N'Ali', N'Çelik', N'1984', 0, 7, NULL, 0),
    (N'Selin', N'Yıldız', N'Şeker Portakalı', 0, 10, NULL, 0),
    (N'Emre', N'Öztürk', N'Kozmos', 0, 7, NULL, 0)
) AS v(Ad, Soyad, Kitap, Verilis, Son, Iade, Ceza)
INNER JOIN Uye u ON u.Ad = v.Ad AND u.Soyad = v.Soyad
INNER JOIN Kitap k ON k.Ad = v.Kitap;
GO
