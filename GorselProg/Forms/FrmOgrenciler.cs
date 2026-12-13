using GorselProg.Data;
using GorselProg.UI;

namespace GorselProg.Forms;

public class FrmOgrenciler : Sayfa
{
    private readonly TextBox txtAra = new();
    private readonly TextBox txtNo = new();
    private readonly TextBox txtAd = new();
    private readonly TextBox txtSoyad = new();
    private readonly TextBox txtTelefon = new();
    private readonly TextBox txtMail = new();
    private readonly YuvarlakButon btnKaydet = new();
    private readonly Panel pnlKartlar = new();
    private int _seciliId;

    public FrmOgrenciler() : base("Üyeler")
    {
        Kagit.Controls.Add(Arama());

        pnlKartlar.Location = new Point(28, 132);
        pnlKartlar.Size = new Size(620, 452);
        pnlKartlar.AutoScroll = true;
        pnlKartlar.BackColor = Tema.Kagit;
        Kagit.Controls.Add(pnlKartlar);

        int y = 64;
        Kagit.Controls.Add(Kutu("Id", txtNo, 668, y, saltOkunur: true));
        Kagit.Controls.Add(Kutu("Ad", txtAd, 668, y += 70));
        Kagit.Controls.Add(Kutu("Soyad", txtSoyad, 668, y += 70));
        Kagit.Controls.Add(Kutu("Telefon", txtTelefon, 668, y += 70));
        Kagit.Controls.Add(Kutu("E-posta", txtMail, 668, y += 70));
        txtNo.PlaceholderText = "Kayıtta verilir";
        txtAd.TextChanged += (_, _) => KaydiIzle();
        txtSoyad.TextChanged += (_, _) => KaydiIzle();

        btnKaydet.Name = "btnKaydet";
        btnKaydet.Text = "Kaydet";
        btnKaydet.Ikon = Ikon.Kaydet;
        btnKaydet.Location = new Point(668, 430);
        btnKaydet.Size = new Size(320, Tema.ButonYuksekligi);
        btnKaydet.Click += btnKaydet_Click;
        var btnSil = new YuvarlakButon
        {
            Name = "btnSil",
            Text = "Sil",
            Ikon = Ikon.Sil,
            Dolu = false,
            Location = new Point(668, 490),
            Size = new Size(152, Tema.ButonYuksekligi)
        };
        btnSil.Click += btnSil_Click;
        var btnTemizle = new YuvarlakButon
        {
            Name = "btnTemizle",
            Text = "Yeni kayıt",
            Ikon = Ikon.Yeni,
            Dolu = false,
            Location = new Point(836, 490),
            Size = new Size(152, Tema.ButonYuksekligi)
        };
        btnTemizle.Click += (_, _) => Temizle();
        Kagit.Controls.Add(btnKaydet);
        Kagit.Controls.Add(btnSil);
        Kagit.Controls.Add(btnTemizle);
        KaydiIzle();
        Ciz();
    }

    private Panel Arama()
    {
        var kart = new Panel
        {
            Location = new Point(28, 56),
            Size = new Size(620, 64),
            BackColor = Color.White
        };
        kart.Controls.Add(new Label
        {
            Text = "Üye ara",
            Font = Tema.GovdeKucuk,
            ForeColor = Tema.Yazi,
            BackColor = Color.White,
            Location = new Point(16, 8),
            Size = new Size(200, 18)
        });
        var cerceve = new Panel
        {
            Location = new Point(16, 26),
            Size = new Size(588, 28),
            BackColor = Tema.Vurgu,
            Padding = new Padding(1)
        };
        var ic = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8, 4, 8, 0) };
        txtAra.BorderStyle = BorderStyle.None;
        txtAra.Dock = DockStyle.Fill;
        txtAra.Font = Tema.Govde;
        txtAra.BackColor = Color.White;
        txtAra.ForeColor = Tema.Yazi;
        txtAra.PlaceholderText = "Ad, soyad, telefon veya e-posta";
        txtAra.TextChanged += (_, _) => Ciz();
        ic.Controls.Add(txtAra);
        cerceve.Controls.Add(ic);
        kart.Controls.Add(cerceve);
        return kart;
    }

    private void Ciz()
    {
        pnlKartlar.Controls.Clear();
        var liste = Uyeler().ToList();
        if (liste.Count == 0)
        {
            pnlKartlar.Controls.Add(new Label
            {
                Text = "Bu aramaya uygun üye yok.",
                Font = Tema.Govde,
                ForeColor = Tema.Yazi,
                BackColor = Tema.Kagit,
                Location = new Point(0, 8),
                Size = new Size(400, 24)
            });
            return;
        }

        int y = 0;
        foreach (var uye in liste)
        {
            var kart = new Panel
            {
                Location = new Point(0, y),
                Size = new Size(590, 84),
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };
            var secili = uye.Id == _seciliId;
            kart.Paint += (_, e) =>
            {
                using var kalem = new Pen(secili ? Tema.Vurgu : Tema.Kagit, secili ? 2 : 1);
                e.Graphics.DrawRectangle(kalem, 0, 0, kart.Width - 1, kart.Height - 1);
            };
            kart.Controls.Add(Metin(uye.Ad, Tema.GovdeKalın, 18, 14, 220, 26));
            kart.Controls.Add(Metin(uye.Soyad, Tema.Govde, 240, 14, 320, 26));
            kart.Controls.Add(Metin($"Id {uye.Id}   ·   {Bos(uye.Telefon)}   ·   {Bos(uye.Mail)}", Tema.GovdeKucuk, 18, 44, 540, 22));
            void sec(object? s, EventArgs e) => Sec(uye);
            kart.Click += sec;
            foreach (Control alt in kart.Controls)
            {
                alt.Click += sec;
                alt.Cursor = Cursors.Hand;
            }
            pnlKartlar.Controls.Add(kart);
            y += 96;
        }
    }

    private static string Bos(string deger) => string.IsNullOrWhiteSpace(deger) ? "—" : deger;

    private IEnumerable<OgrenciKaydi> Uyeler()
    {
        var aranan = txtAra.Text.Trim();
        return OrnekDepo.Ogrenciler
            .Where(o => aranan.Length == 0 || Uyuyor(o, aranan))
            .OrderBy(o => o.Ad)
            .ThenBy(o => o.Soyad);
    }

    private static bool Uyuyor(OgrenciKaydi uye, string aranan)
    {
        return uye.Ad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
            || uye.Soyad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
            || uye.AdSoyad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
            || uye.Telefon.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
            || uye.Mail.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
            || uye.Id.ToString() == aranan;
    }

    private static Label Metin(string yazi, Font font, int x, int y, int w, int h)
    {
        return new Label
        {
            Text = yazi,
            Font = font,
            ForeColor = Tema.Yazi,
            BackColor = Color.White,
            AutoSize = false,
            Location = new Point(x, y),
            Size = new Size(w, h)
        };
    }

    private void Sec(OgrenciKaydi uye)
    {
        _seciliId = uye.Id;
        txtNo.Text = uye.Id.ToString();
        txtAd.Text = uye.Ad;
        txtSoyad.Text = uye.Soyad;
        txtTelefon.Text = uye.Telefon;
        txtMail.Text = uye.Mail;
        Ciz();
    }

    private void Temizle()
    {
        _seciliId = 0;
        txtNo.Clear();
        txtAd.Clear();
        txtSoyad.Clear();
        txtTelefon.Clear();
        txtMail.Clear();
        Ciz();
    }

    private void KaydiIzle()
    {
        btnKaydet.Enabled = txtAd.Text.Trim().Length > 0 && txtSoyad.Text.Trim().Length > 0;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (!btnKaydet.Enabled)
            return;

        var ad = txtAd.Text.Trim();
        var soyad = txtSoyad.Text.Trim();
        var mail = txtMail.Text.Trim();
        if (!MailGecerli(mail))
        {
            Uyar("E-posta adresini kontrol edin.");
            return;
        }

        var uye = new OgrenciKaydi
        {
            Id = _seciliId,
            Ad = ad,
            Soyad = soyad,
            Telefon = txtTelefon.Text.Trim(),
            Mail = mail
        };
        var kaydedildi = Dene(() =>
        {
            if (_seciliId == 0)
                OrnekDepo.EkleOgrenci(uye);
            else
                OrnekDepo.GuncelleOgrenci(uye);
        });
        if (!kaydedildi)
            return;
        var yeni = _seciliId == 0;
        Temizle();
        Bilgi(yeni ? $"{uye.AdSoyad} üye olarak eklendi." : $"{uye.AdSoyad} güncellendi.");
    }

    private static bool MailGecerli(string mail)
    {
        if (mail.Length == 0)
            return true;
        var at = mail.IndexOf('@');
        var nokta = mail.LastIndexOf('.');
        return at > 0 && nokta > at + 1 && nokta < mail.Length - 1 && !mail.Contains(' ');
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (_seciliId == 0)
        {
            Uyar("Silmek için bir üye seçin.");
            return;
        }
        if (!Onay("Bu üyeyi silmek istiyor musunuz?"))
            return;
        string? hata = null;
        if (!Dene(() => hata = OrnekDepo.SilOgrenci(_seciliId)))
            return;
        if (hata != null)
        {
            Uyar(hata);
            return;
        }
        Temizle();
        Bilgi("Üye silindi.");
    }

    private static Panel Kutu(string etiket, TextBox kutu, int x, int y, bool saltOkunur = false)
    {
        var panel = new Panel { Location = new Point(x, y), Size = new Size(320, 58), BackColor = Tema.Kagit };
        panel.Controls.Add(new Label
        {
            Text = etiket,
            Font = Tema.GovdeKucuk,
            ForeColor = Tema.Yazi,
            BackColor = Tema.Kagit,
            Location = new Point(0, 0),
            Size = new Size(320, 18)
        });
        var cerceve = new Panel { Location = new Point(0, 18), Size = new Size(320, 36), BackColor = Tema.Vurgu, Padding = new Padding(1) };
        var ic = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8, 8, 8, 0) };
        kutu.BorderStyle = BorderStyle.None;
        kutu.Dock = DockStyle.Fill;
        kutu.Font = Tema.Govde;
        kutu.BackColor = Color.White;
        kutu.ForeColor = Tema.Yazi;
        kutu.ReadOnly = saltOkunur;
        ic.Controls.Add(kutu);
        cerceve.Controls.Add(ic);
        panel.Controls.Add(cerceve);
        return panel;
    }
}
