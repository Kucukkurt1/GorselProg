# Kütüphane otomasyonu — yapılacaklar

C# WinForms, .NET 8 (`net8.0-windows`), SQL Server Express (`localhost\SQLEXPRESS`), arayüz Türkçe.
Repo: https://github.com/Kucukkurt1/GorselProg
Visual Studio 2022 ile çalıştır. Tasarım özgün olsun. Uygulama yalnızca DataGridView tablolarından oluşmasın.

Mevcut iskelet: `GorselProg.sln`, `GorselProg/GorselProg.csproj` (`net8.0-windows`, `Microsoft.Data.SqlClient` 6.1.1). `Program.cs` açılışta veritabanını hazırlar ve `FrmGiris` formunu açar.

## Kilitli kararlar

- Kullanan: yalnızca kütüphane görevlisi. Ayrı yönetici rolü yok.
- Üye: kütüphaneye kayıtlı kişi. Ad, soyad, telefon ve e-posta tutulur. Okul numarası ve sınıf tutulmaz, üyeler `Id` ile ayırt edilir.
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
- Butonlar yuvarlatılmış, aynı yükseklik, aynı boşluk. Her butonda ikon var (`UI/Ikon.cs`, Windows'un "Segoe MDL2 Assets" yazı tipi).
- Uygulama simgesi: `uygulama.ico` (giriş ekranındaki kitap sırtları).
- Grafik renkleri: verilen `#1F7A54`, iade edilen `#C08A1E`.
- Kitaplar kitap kartı, üyeler kişi kartı.
- Izgara (`DataGridView`) kullanılmıyor. Ödünç listesi ve rapor da kart satırlarıyla gösteriliyor.

## Sayfalar

Formlar arası geçiş tutarlı olsun. Aynı menü veya geri butonu her sayfada bulunsun. Giriş hariç sayfalar panoya dönebilsin.

1. `FrmGiris` — görevli girişi. Boş alan ve yanlış şifre için Türkçe uyarı. Doğruysa `FrmPano` açılır, giriş gizlenir. Pano kapanınca giriş geri gelir.
   - Kontroller: `txtKullanici`, `txtSifre`, `btnGiris`.
2. `FrmPano` — üç özet sayı ve hızlı butonlar: Ödünç ver, İade al, Kitaplar, Üyeler, Rapor. Açık ödünçler de listelenir.
   - Sayılar 0 olsa da yerleşim dursun.
3. `FrmKitaplar` — kitap adı, yazar, tür ve rafa göre filtre, kart vitrini, ekle / düzenle / sil.
4. `FrmKitapDetay` — kapak bilgisi, yazar, tür, sayfa, raf, adet, ISBN, bu kitabın ödünç geçmişi. `FrmKitaplar` ekranındaki Detay butonuyla açılır.
5. `FrmOgrenciler` — ekrandaki adı "Üyeler". Arama, kart listesi, ekle / düzenle / sil. E-posta biçimi kontrol edilir.
6. `FrmOdunc` — üye seç, müsait kitap seç, son teslim tarihi ver. İade: gecikme varsa ceza yaz, kitap stoğunu geri al.
7. `FrmRapor` — tarih aralığı, kayıt türü ve aramaya göre geçmiş kayıtlar, gün gün özet. Üstte üç sayı ve son 7 günde (bugün dahil) verilen ve iade edilen kitapların sütun grafiği.

## Veritabanı `KutuphaneDb`

Bağlantı (Windows kimliği):

`Server=localhost\SQLEXPRESS;Database=KutuphaneDb;Trusted_Connection=True;TrustServerCertificate=True;`

Tablolar:

- `Kullanici`: Id INT PK IDENTITY, KullaniciAdi NVARCHAR(50) UNIQUE NOT NULL, Sifre NVARCHAR(50) NOT NULL
- `Uye`: Id INT PK IDENTITY, Ad NVARCHAR(50) NOT NULL, Soyad NVARCHAR(50) NOT NULL, Telefon NVARCHAR(20) NULL, Mail NVARCHAR(100) NULL
- `Kitap`: Id INT PK IDENTITY, Ad NVARCHAR(150) NOT NULL, Yazar NVARCHAR(100) NOT NULL, Tur NVARCHAR(40) NOT NULL, Sayfa INT NOT NULL, Raf NVARCHAR(20) NOT NULL, Adet INT NOT NULL, Isbn NVARCHAR(20) NULL
- `Odunc`: Id INT PK IDENTITY, UyeId INT NOT NULL FK → Uye(Id), KitapId INT NOT NULL FK → Kitap(Id), VerilisTarihi DATE NOT NULL, SonTeslim DATE NOT NULL, IadeTarihi DATE NULL, CezaTL DECIMAL(10,2) NOT NULL DEFAULT 0

İlk görevli: kullanıcı `gorevli`, şifre `1234`. Örnek veri: 14 üye, 31 kitap, 40 ödünç. Veritabanı boşsa program tabloları ve örnek veriyi ilk açılışta kendisi oluşturur.

İş kuralları:

- Ödünç verilince kitabın müsait adedi düşer. Adet 0 ise ödünç verilemez.
- İade edilince adet artar.
- İade tarihi boş olan kayıt açıktır.
- `SonTeslim` bugünden küçükse ve iade boşsa gecikmiştir.
- Ceza = geciken gün × 5. İade anında `Odunc.CezaTL` yazılır.
- Ödünç kaydı olan kitap veya üye silinemez (kayıt iade edilmiş olsa bile).

Doğrulama (işlem durur, MessageBox Türkçe yazar):

- Boş kutu (kitap ve üye formunda zorunlu alanlar dolmadan Kaydet butonu açılmaz)
- Yanlış kullanıcı adı veya şifre
- Geçersiz e-posta
- Aynı telefon numarası (boşluk, baştaki 0 ve +90 dikkate alınmadan karşılaştırılır)
- Stok yok
- Teslim tarihi bugünden önce
- Silmeden önce onay sor

Bilgilendirme: ekleme, güncelleme, silme, ödünç ve iade başarılı olunca Türkçe mesaj çıkar. İade mesajında ceza tutarı yazar.

## Kod düzeni

- SQL script: `Database/KutuphaneDb.sql` (CREATE DATABASE, tablolar, örnek veri).
- Bağlantı ve sorgular: `Data/Db.cs`. Formların içine uzun SQL yığma.
- Kayıt sınıfları ve formların kullandığı listeler: `Data/OrnekDepo.cs`.
- Her form: `Forms/Frm....cs` (ve gerekirse Designer dosyası).
- Kontroller anlamlı adlı olsun: `txtKullanici`, `txtSifre`, `btnGiris`.
- Renkler: `UI/Tema.cs` (tek kaynak).

## Sıra

Her madde ayrı adım. Bir sonraki adıma ancak bir önceki bitince ve onay alınca geçilir.

1. SQL scriptini yaz ve `localhost\SQLEXPRESS` üzerinde çalıştır. — **Bitti**
2. Proje iskeleti, bağlantı sınıfı, renklerin tek yerden okunması. — **Bitti**
3. Giriş sayfası, veritabanındaki kullanıcıyla doğrulansın. — **Bitti, denendi**
4. Pano (sayılar 0 olsa da yerleşim dursun). — **Yazıldı**
5. Üye CRUD. — **Bitti. Ekleme ve silme denendi**
6. Kitap CRUD ve detay. — **Bitti. Düzenleme ve detay denendi**
7. Ödünç ve iade. — **Bitti, denendi**
8. Rapor ve grafik. — **Bitti, denendi**
9. Örnek veriyle dene: boş giriş, yanlış şifre, geçersiz e-posta, stok 0, gecikmeli iade. — **Bitti**

Kalan işler:

- Sunum hazırlığı. Hoca yazılı rapor da istiyorsa aşağıdaki bölümü doldurmak.

## Raporda hocaya yazılacaklar (uygulama bitince)

Uygulama bitince bu bölüm doldurulacak. Şimdilik başlıklar duruyor.

### Kapak

- Ders, proje adı, öğrenci, tarih: *(bitince)*

### Amaç

Kütüphane görevlisinin üye, kitap, ödünç, iade ve gecikme cezasını tek uygulamadan yönetmesi. Rezervasyon ve ayrı yönetici rolü yok.

### Tablo listesi

| Tablo | Sütun | Tür | PK / FK / kısıt |
| --- | --- | --- | --- |
| Kullanici | Id | INT IDENTITY | PK |
| Kullanici | KullaniciAdi | NVARCHAR(50) | UNIQUE NOT NULL |
| Kullanici | Sifre | NVARCHAR(50) | NOT NULL |
| Uye | Id | INT IDENTITY | PK |
| Uye | Ad | NVARCHAR(50) | NOT NULL |
| Uye | Soyad | NVARCHAR(50) | NOT NULL |
| Uye | Telefon | NVARCHAR(20) | NULL |
| Uye | Mail | NVARCHAR(100) | NULL |
| Kitap | Id | INT IDENTITY | PK |
| Kitap | Ad | NVARCHAR(150) | NOT NULL |
| Kitap | Yazar | NVARCHAR(100) | NOT NULL |
| Kitap | Tur | NVARCHAR(40) | NOT NULL |
| Kitap | Sayfa | INT | NOT NULL |
| Kitap | Raf | NVARCHAR(20) | NOT NULL |
| Kitap | Adet | INT | NOT NULL |
| Kitap | Isbn | NVARCHAR(20) | NULL |
| Odunc | Id | INT IDENTITY | PK |
| Odunc | UyeId | INT | FK → Uye(Id), NOT NULL |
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
| FrmKitaplar | Arama, kart vitrini, ekle / düzenle / sil | Kitap kartı, arama kutuları, tür ve raf listesi. Izgara yok |
| FrmKitapDetay | Kapak, raf, adet, ödünç geçmişi | Bilgi kartı, geçmiş listesi |
| FrmOgrenciler | Kart listesi, ekle / düzenle / sil | Kişi kartı, arama kutusu. E-posta kontrolü |
| FrmOdunc | Ödünç ver ve iade al | Üye ve kitap arama, tarih seçici, açık ödünç kartları |
| FrmRapor | Geçmiş kayıtlar, üç sayı ve son 7 günün grafiği | Sayı kartları (`OzetKarti`), sütun grafik (`HaftaGrafigi`), tarih seçici, kayıt türü listesi, kayıt kartları |

### SQL örnekleri

Kısa SELECT / arama / INSERT / UPDATE / DELETE ve açıklaması. Sorgular `Data/Db.cs` içinde duracak. Bitince gerçek sorgular buraya yazılacak.

- SELECT: görevli doğrulama, kitap, üye ve ödünç listeleri. Pano sayıları ve açık ödünçler bu listelerden C# tarafında hesaplanır.
- Arama: kitap adı, yazar, tür, raf; üye adı, telefon, e-posta. Kitaplar ve Üyeler ekranında SQL `LIKE` sorgusuyla yapılır (`Db.KitapAra`, `Db.UyeAra`). Ödünç ve rapor ekranındaki arama belleğe alınan listede yapılır.
- INSERT: üye, kitap, ödünç (adet düşer).
- UPDATE: üye, kitap, iade (ceza yazılır, adet artar).
- DELETE: üye, kitap. Silmeden önce onay. Ödünç kaydı olan kayıt silinmez.

### Test senaryoları

| Ne yaptım | Ne bekledim | Ne oldu |
| --- | --- | --- |
| Boş kullanıcı veya şifre ile giriş | Türkçe uyarı, pano açılmaz | "Kullanıcı adı ve şifre boş bırakılamaz." / "Şifre boş bırakılamaz." uyarısı çıktı, pano açılmadı |
| Yanlış şifre | Türkçe uyarı, pano açılmaz | "Kullanıcı adı veya şifre hatalı." uyarısı çıktı, pano açılmadı |
| `gorevli` / `1234` | Pano açılır, giriş gizlenir | Pano açıldı |
| Geçersiz e-posta ile üye kaydı | Kayıt olmaz, Türkçe uyarı | "E-posta adresini kontrol edin." uyarısı çıktı, üye eklenmedi |
| Aynı telefonla ikinci üye | Kayıt olmaz, Türkçe uyarı | "Bu telefon numarası başka bir üyede kayıtlı: Elif Yılmaz." uyarısı çıktı, üye eklenmedi |
| "KIZIL" yazarak kitap arama | Büyük/küçük harf fark etmez | "Kızıl Dosya" bulundu |
| Adet 0 kitap ödünç | İşlem durur, Türkçe uyarı | "Bu kitabın stokta kopyası yok." uyarısı çıktı |
| Son teslim bugünden önce | İşlem durur, Türkçe uyarı | "Son teslim tarihi bugünden önce olamaz." uyarısı çıktı |
| Gecikmeli iade | Ceza = gün × 5, `CezaTL` yazılır, adet artar | 4 gün gecikme için 20 TL yazıldı, adet 0'dan 1'e çıktı |
| Silme | Önce onay sorulur | Onay soruldu. Hayır denince üye kaldı, Evet denince silindi |
| Veritabanı bağlantısı yokken kaydetme, silme, ödünç, iade | Program kapanmaz, Türkçe uyarı, liste değişmez | "Veritabanı işlemi tamamlanamadı." uyarısı çıktı, liste değişmedi |

### Sonuç ve eksikler

*(Uygulama ve testler bitince yazılacak.)*
