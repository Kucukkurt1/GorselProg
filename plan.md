# Kütüphane otomasyonu — yapılacaklar

C# WinForms, .NET 8 (`net8.0-windows`), SQL Server Express (`localhost\SQLEXPRESS`), arayüz Türkçe.
Repo: https://github.com/Kucukkurt1/GorselProg
Visual Studio 2022 ile çalıştır. Tasarım özgün olsun. Uygulama yalnızca DataGridView tablolarından oluşmasın.

Mevcut iskelet: `GorselProg.sln`, `GorselProg/GorselProg.csproj` (`net8.0-windows`, `Microsoft.Data.SqlClient` 8.0.0), `Program.cs` şu an `Form1` açıyor. `Form1` yerine aşağıdaki formlar gelecek.

## Kilitli kararlar

- Kullanan: yalnızca kütüphane görevlisi. Ayrı yönetici rolü yok.
- Üye: öğrenci.
- İşlemler: ödünç, iade, gecikme cezası. Rezervasyon yok.
- Ceza: geciken her gün 5 TL. İade anında `Odunc.CezaTL` alanına yazılır.
- Rapor: bugün ödünç verilen kitap sayısı, bugün tahsil edilen ceza (TL), şu an geciken ödünç sayısı. Sayılar ve basit grafik.
- En az 5 anlamlı form. Her formun ayrı işi olsun. Bu planda 7 form var.

## Renk ve yazı

Renkler tek yerden okunacak (ör. `UI/Tema.cs`). Formların içine hex dağılmayacak.

| Rol | Renk |
| --- | --- |
| Zemin | `#1F3D32` |
| Kart / kâğıt | `#F6F1E7` |
| Vurgu | `#C4A46B` |
| Yazı | `#2C2416` |
| Hata | `#8C3A3A` |

- Başlıklar serif (Georgia), gövde Segoe UI.
- Butonlar yuvarlatılmış, aynı yükseklik, aynı boşluk.
- Kitaplar kapak kartı, öğrenciler kişi kartı.
- Izgara yalnızca ödünç listesi ve raporda.

## Sayfalar

Formlar arası geçiş tutarlı olsun. Aynı menü veya geri butonu her sayfada bulunsun. Giriş hariç sayfalar panoya dönebilsin.

1. `FrmGiris` — görevli girişi. Boş alan ve yanlış şifre için Türkçe uyarı. Doğruysa `FrmPano` açılır, giriş kapanır.
   - Kontroller: `txtKullanici`, `txtSifre`, `btnGiris`.
2. `FrmPano` — üç özet sayı ve hızlı butonlar: Ödünç ver, İade al, Kitap ekle, Öğrenciler, Rapor.
   - Sayılar 0 olsa da yerleşim dursun.
3. `FrmKitaplar` — arama, kart vitrini, ekle / düzenle / sil.
4. `FrmKitapDetay` — kapak bilgisi, raf, adet, bu kitabın ödünç geçmişi.
5. `FrmOgrenciler` — kart listesi, ekle / düzenle / sil. Aynı okul numarası ikinci kez kaydedilemez.
6. `FrmOdunc` — öğrenci seç, müsait kitap seç, son teslim tarihi ver. İade: gecikme varsa ceza yaz, kitap stoğunu geri al.
7. `FrmRapor` — üç sayı ve bugünün ödünçlerini gösteren basit grafik.

## Veritabanı `KutuphaneDb`

Bağlantı (Windows kimliği):

`Server=localhost\SQLEXPRESS;Database=KutuphaneDb;Trusted_Connection=True;TrustServerCertificate=True;`

Tablolar:

- `Kullanici`: Id INT PK IDENTITY, KullaniciAdi NVARCHAR(50) UNIQUE NOT NULL, Sifre NVARCHAR(50) NOT NULL
- `Ogrenci`: Id INT PK IDENTITY, OkulNo NVARCHAR(20) UNIQUE NOT NULL, Ad NVARCHAR(50) NOT NULL, Soyad NVARCHAR(50) NOT NULL, Sinif NVARCHAR(20) NULL, Telefon NVARCHAR(20) NULL
- `Kitap`: Id INT PK IDENTITY, Ad NVARCHAR(150) NOT NULL, Yazar NVARCHAR(100) NOT NULL, ISBN NVARCHAR(20) NULL, Raf NVARCHAR(20) NULL, Adet INT NOT NULL
- `Odunc`: Id INT PK IDENTITY, OgrenciId INT NOT NULL FK → Ogrenci(Id), KitapId INT NOT NULL FK → Kitap(Id), VerilisTarihi DATE NOT NULL, SonTeslim DATE NOT NULL, IadeTarihi DATE NULL, CezaTL DECIMAL(10,2) NOT NULL DEFAULT 0

İlk görevli: kullanıcı `gorevli`, şifre `1234`. Birkaç örnek kitap ve öğrenci ekle.

İş kuralları:

- Ödünç verilince kitabın müsait adedi düşer. Adet 0 ise ödünç verilemez.
- İade edilince adet artar.
- İade tarihi boş olan kayıt açıktır.
- `SonTeslim` bugünden küçükse ve iade boşsa gecikmiştir.
- Ceza = geciken gün × 5. İade anında `Odunc.CezaTL` yazılır.

Doğrulama (işlem durur, MessageBox Türkçe yazar):

- Boş kutu
- Aynı okul no
- Stok yok
- Teslim tarihi bugünden önce
- Silmeden önce onay sor

## Kod düzeni

- SQL script: `Database/KutuphaneDb.sql` (CREATE DATABASE, tablolar, örnek veri).
- Bağlantı ve sorgular: `Data/Db.cs`. Formların içine uzun SQL yığma.
- Her form: `Forms/Frm....cs` (ve gerekirse Designer dosyası).
- Kontroller anlamlı adlı olsun: `txtKullanici`, `txtSifre`, `btnGiris`.
- Renkler: `UI/Tema.cs` (tek kaynak).

## Sıra

Her madde ayrı adım. Bir sonraki adıma ancak bir önceki bitince ve onay alınca geçilir.

1. SQL scriptini yaz ve `localhost\SQLEXPRESS` üzerinde çalıştır.
2. Proje iskeleti, bağlantı sınıfı, renklerin tek yerden okunması.
3. Giriş sayfası, veritabanındaki kullanıcıyla doğrulansın.
4. Pano (sayılar 0 olsa da yerleşim dursun).
5. Öğrenci CRUD.
6. Kitap CRUD ve detay.
7. Ödünç ve iade.
8. Rapor ve grafik.
9. Örnek veriyle dene: boş giriş, yanlış şifre, aynı okul no, stok 0, gecikmeli iade.

Durum: plan yazıldı. Adım 1 henüz başlamadı.

## Raporda hocaya yazılacaklar (uygulama bitince)

Uygulama bitince bu bölüm doldurulacak. Şimdilik başlıklar duruyor.

### Kapak

- Ders, proje adı, öğrenci, tarih: *(bitince)*

### Amaç

Kütüphane görevlisinin öğrenci, kitap, ödünç, iade ve gecikme cezasını tek uygulamadan yönetmesi. Rezervasyon ve ayrı yönetici rolü yok.

### Tablo listesi

| Tablo | Sütun | Tür | PK / FK / kısıt |
| --- | --- | --- | --- |
| Kullanici | Id | INT IDENTITY | PK |
| Kullanici | KullaniciAdi | NVARCHAR(50) | UNIQUE NOT NULL |
| Kullanici | Sifre | NVARCHAR(50) | NOT NULL |
| Ogrenci | Id | INT IDENTITY | PK |
| Ogrenci | OkulNo | NVARCHAR(20) | UNIQUE NOT NULL |
| Ogrenci | Ad | NVARCHAR(50) | NOT NULL |
| Ogrenci | Soyad | NVARCHAR(50) | NOT NULL |
| Ogrenci | Sinif | NVARCHAR(20) | NULL |
| Ogrenci | Telefon | NVARCHAR(20) | NULL |
| Kitap | Id | INT IDENTITY | PK |
| Kitap | Ad | NVARCHAR(150) | NOT NULL |
| Kitap | Yazar | NVARCHAR(100) | NOT NULL |
| Kitap | ISBN | NVARCHAR(20) | NULL |
| Kitap | Raf | NVARCHAR(20) | NULL |
| Kitap | Adet | INT | NOT NULL |
| Odunc | Id | INT IDENTITY | PK |
| Odunc | OgrenciId | INT | FK → Ogrenci(Id), NOT NULL |
| Odunc | KitapId | INT | FK → Kitap(Id), NOT NULL |
| Odunc | VerilisTarihi | DATE | NOT NULL |
| Odunc | SonTeslim | DATE | NOT NULL |
| Odunc | IadeTarihi | DATE | NULL |
| Odunc | CezaTL | DECIMAL(10,2) | NOT NULL DEFAULT 0 |

### Formlar

Her form için: ekran görüntüsü, kullanılan kontrol ve neden seçildiği. Uygulama bitince doldurulacak.

| Form | İş | Kontrol seçimi (bitince netleşir) |
| --- | --- | --- |
| FrmGiris | Görevli girişi | `txtKullanici`, `txtSifre` (UseSystemPasswordChar), `btnGiris` |
| FrmPano | Üç özet sayı ve hızlı geçiş | Sayı kartları, yuvarlatılmış butonlar |
| FrmKitaplar | Arama, kart vitrini, ekle / düzenle / sil | Kapak kartı, arama kutusu. Izgara yok |
| FrmKitapDetay | Kapak, raf, adet, ödünç geçmişi | Bilgi kartı, geçmiş listesi |
| FrmOgrenciler | Kart listesi, ekle / düzenle / sil | Kişi kartı. Aynı okul no engeli |
| FrmOdunc | Ödünç ver ve iade al | Öğrenci seçimi, müsait kitap, tarih, açık ödünç ızgarası |
| FrmRapor | Üç sayı ve bugünün ödünç grafiği | Sayı kartları, basit grafik |

### SQL örnekleri

Kısa SELECT / arama / INSERT / UPDATE / DELETE ve açıklaması. Sorgular `Data/Db.cs` içinde duracak. Bitince gerçek sorgular buraya yazılacak.

- SELECT: görevli doğrulama, pano sayıları, kitap ve öğrenci listesi, açık ödünçler.
- Arama: kitap adı veya yazar, öğrenci okul no / ad.
- INSERT: öğrenci, kitap, ödünç (adet düşer).
- UPDATE: öğrenci, kitap, iade (ceza yazılır, adet artar).
- DELETE: öğrenci, kitap. Silmeden önce onay. Açık ödüncü olan kayıt silinmez.

### Test senaryoları

| Ne yaptım | Ne bekledim | Ne oldu |
| --- | --- | --- |
| Boş kullanıcı veya şifre ile giriş | Türkçe uyarı, pano açılmaz | *(denenecek)* |
| Yanlış şifre | Türkçe uyarı, pano açılmaz | *(denenecek)* |
| `gorevli` / `1234` | Pano açılır, giriş kapanır | *(denenecek)* |
| Aynı okul numarası ikinci kez | Kayıt olmaz, Türkçe uyarı | *(denenecek)* |
| Adet 0 kitap ödünç | İşlem durur, Türkçe uyarı | *(denenecek)* |
| Son teslim bugünden önce | İşlem durur, Türkçe uyarı | *(denenecek)* |
| Gecikmeli iade | Ceza = gün × 5, `CezaTL` yazılır, adet artar | *(denenecek)* |
| Silme | Önce onay sorulur | *(denenecek)* |

### Sonuç ve eksikler

*(Uygulama ve testler bitince yazılacak.)*
