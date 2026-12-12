using System.Globalization;
using GorselProg.Data;
using GorselProg.UI;

namespace GorselProg.Forms;

public class FrmPano : Form
{
    private readonly Label lblBugunOdunc = new();
    private readonly Label lblBugunCeza = new();
    private readonly Label lblGeciken = new();
    private readonly Label lblSaat = new();
    private readonly Label lblTarih = new();
    private readonly Panel pnlOdunc = new();
    private readonly System.Windows.Forms.Timer _saat = new() { Interval = 1000 };
    private readonly CultureInfo _tr = new("tr-TR");

    public FrmPano()
    {
        Text = "Kütüphane — Pano";
        Font = Tema.Govde;
        BackColor = Tema.Zemin;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1120, 680);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96f, 96f);

        Controls.Add(UstSerit());
        Controls.Add(Kagit());
        SaatiYaz();
        _saat.Tick += (_, _) => SaatiYaz();
        _saat.Start();
        OlcutleriYaz();
        OduncleriCiz();
    }

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        OlcutleriYaz();
        OduncleriCiz();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _saat.Dispose();
        base.Dispose(disposing);
    }

    private Panel UstSerit()
    {
        var ust = new Panel
        {
            Location = new Point(36, 16),
            Size = new Size(1048, 52),
            BackColor = Tema.Zemin
        };
        ust.Controls.Add(new Label
        {
            Text = "Kütüphane",
            Font = Tema.Baslik,
            ForeColor = Tema.Kagit,
            BackColor = Tema.Zemin,
            AutoSize = false,
            Location = new Point(0, 0),
            Size = new Size(880, 52),
            TextAlign = ContentAlignment.MiddleLeft
        });
        var btnCikis = new YuvarlakButon
        {
            Name = "btnCikis",
            Text = "Çıkış",
            Size = new Size(120, Tema.ButonYuksekligi),
            Location = new Point(928, 4)
        };
        btnCikis.Click += (_, _) => Close();
        ust.Controls.Add(btnCikis);
        return ust;
    }

    private Panel Kagit()
    {
        var kagit = new Panel
        {
            Location = new Point(36, 80),
            Size = new Size(1048, 568),
            BackColor = Tema.Kagit
        };

        kagit.Controls.Add(new Label
        {
            Text = "Günün özeti",
            Font = Tema.BaslikKucuk,
            ForeColor = Tema.Yazi,
            BackColor = Tema.Kagit,
            AutoSize = false,
            Location = new Point(28, 18),
            Size = new Size(280, 28)
        });

        lblSaat.Font = Tema.Saat;
        lblSaat.ForeColor = Tema.Yazi;
        lblSaat.BackColor = Tema.Kagit;
        lblSaat.TextAlign = ContentAlignment.MiddleRight;
        lblSaat.AutoSize = false;
        lblSaat.Location = new Point(700, 8);
        lblSaat.Size = new Size(320, 28);
        lblTarih.Font = Tema.GovdeKucuk;
        lblTarih.ForeColor = Tema.Yazi;
        lblTarih.BackColor = Tema.Kagit;
        lblTarih.TextAlign = ContentAlignment.TopRight;
        lblTarih.AutoSize = false;
        lblTarih.Location = new Point(700, 36);
        lblTarih.Size = new Size(320, 18);
        kagit.Controls.Add(lblSaat);
        kagit.Controls.Add(lblTarih);

        kagit.Controls.Add(OlcutKarti(lblBugunOdunc, "Bugün ödünç verilen kitap", Tema.Yazi, 28));
        kagit.Controls.Add(OlcutKarti(lblBugunCeza, "Bugün tahsil edilen ceza", Tema.Yazi, 364));
        kagit.Controls.Add(OlcutKarti(lblGeciken, "Şu an geciken ödünç", Tema.Hata, 700));
        kagit.Controls.Add(OduncAlani());
        kagit.Controls.Add(Islemler());
        return kagit;
    }

    private void SaatiYaz()
    {
        var simdi = DateTime.Now;
        lblSaat.Text = simdi.ToString("HH:mm:ss");
        lblTarih.Text = simdi.ToString("d MMMM yyyy", _tr);
    }

    private void OlcutleriYaz()
    {
        lblBugunOdunc.Text = OrnekDepo.BugunOduncSayisi.ToString();
        lblBugunCeza.Text = $"{OrnekDepo.BugunCeza:0} TL";
        lblGeciken.Text = OrnekDepo.GecikenSayisi.ToString();
    }

    private static Panel OlcutKarti(Label sayi, string aciklama, Color renk, int x)
    {
        var kart = new Panel
        {
            Location = new Point(x, 64),
            Size = new Size(320, 108),
            BackColor = Color.White
        };
        kart.Controls.Add(new Label
        {
            Text = aciklama,
            Font = Tema.GovdeKucuk,
            ForeColor = Tema.Yazi,
            BackColor = Color.White,
            AutoSize = false,
            Location = new Point(20, 16),
            Size = new Size(280, 32)
        });
        sayi.Font = Tema.Sayi;
        sayi.ForeColor = renk;
        sayi.BackColor = Color.White;
        sayi.AutoSize = false;
        sayi.Location = new Point(18, 48);
        sayi.Size = new Size(280, 46);
        kart.Controls.Add(sayi);
        return kart;
    }

    private Panel OduncAlani()
    {
        var kolon = new Panel
        {
            Location = new Point(28, 188),
            Size = new Size(636, 328),
            BackColor = Tema.Kagit
        };
        kolon.Controls.Add(Baslik("Açık ödünçler", 0));
        pnlOdunc.Location = new Point(0, 40);
        pnlOdunc.Size = new Size(636, 280);
        pnlOdunc.AutoScroll = true;
        pnlOdunc.BackColor = Tema.Kagit;
        kolon.Controls.Add(pnlOdunc);
        return kolon;
    }

    private void OduncleriCiz()
    {
        pnlOdunc.Controls.Clear();
        int y = 0;
        foreach (var odunc in OrnekDepo.AcikOduncler())
        {
            var ogrenci = OrnekDepo.Ogrenci(odunc.OgrenciId);
            var kitap = OrnekDepo.Kitap(odunc.KitapId);
            var gecikti = odunc.GecenGun > 0;
            var durum = gecikti
                ? $"{odunc.GecenGun} gün gecikti"
                : odunc.SonTeslim.ToString("d MMMM", _tr);
            pnlOdunc.Controls.Add(Satir(Harf(ogrenci.AdSoyad), ogrenci.AdSoyad, kitap.Ad, durum, gecikti ? Tema.Hata : Tema.Yazi, y));
            y += 84;
        }
    }

    private Panel Islemler()
    {
        var kolon = new Panel
        {
            Location = new Point(684, 188),
            Size = new Size(336, 328),
            BackColor = Tema.Kagit
        };
        kolon.Controls.Add(Baslik("Hızlı işlemler", 0));

        var islemler = new (string Ad, string Yazi, bool Dolu, Func<Form> Ac)[]
        {
            ("btnOduncVer", "Ödünç ver", true, () => new FrmOdunc(false)),
            ("btnIadeAl", "İade al", false, () => new FrmOdunc(true)),
            ("btnKitaplar", "Kitaplar", false, () => new FrmKitaplar()),
            ("btnOgrenciler", "Üyeler", false, () => new FrmOgrenciler()),
            ("btnRapor", "Rapor", false, () => new FrmRapor())
        };
        for (int i = 0; i < islemler.Length; i++)
        {
            var islem = islemler[i];
            var btn = new YuvarlakButon
            {
                Name = islem.Ad,
                Text = islem.Yazi,
                Dolu = islem.Dolu,
                Location = new Point(0, 40 + i * (Tema.ButonYuksekligi + Tema.Bosluk)),
                Size = new Size(336, Tema.ButonYuksekligi)
            };
            btn.Click += (_, _) =>
            {
                using var form = islem.Ac();
                form.ShowDialog(this);
            };
            kolon.Controls.Add(btn);
        }

        return kolon;
    }

    private static string Harf(string adSoyad)
    {
        var parca = adSoyad.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parca.Length == 0)
            return "";
        if (parca.Length == 1)
            return parca[0][..1].ToUpper(_trSabit);
        return string.Concat(parca[0][..1], parca[^1][..1]).ToUpper(_trSabit);
    }

    private static readonly CultureInfo _trSabit = new("tr-TR");

    private static Label Baslik(string yazi, int y)
    {
        return new Label
        {
            Text = yazi,
            Font = Tema.GovdeKalın,
            ForeColor = Tema.Yazi,
            BackColor = Tema.Kagit,
            AutoSize = false,
            Location = new Point(0, y),
            Size = new Size(360, 28)
        };
    }

    private static Panel Satir(string harf, string ogrenci, string kitap, string durum, Color durumRenk, int y)
    {
        var satir = new Panel
        {
            Location = new Point(0, y),
            Size = new Size(636, 68),
            BackColor = Color.White
        };
        var daire = new Panel
        {
            Location = new Point(14, 14),
            Size = new Size(40, 40),
            BackColor = Color.White
        };
        daire.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var firca = new SolidBrush(Tema.Vurgu);
            e.Graphics.FillEllipse(firca, 0, 0, 39, 39);
            TextRenderer.DrawText(
                e.Graphics,
                harf,
                Tema.GovdeKalın,
                new Rectangle(0, 0, 40, 40),
                Tema.Yazi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        satir.Controls.Add(daire);
        satir.Controls.Add(new Label
        {
            Text = ogrenci,
            Font = Tema.GovdeKalın,
            ForeColor = Tema.Yazi,
            BackColor = Color.White,
            AutoSize = false,
            Location = new Point(68, 12),
            Size = new Size(380, 24)
        });
        satir.Controls.Add(new Label
        {
            Text = kitap,
            Font = Tema.GovdeKucuk,
            ForeColor = Tema.Yazi,
            BackColor = Color.White,
            AutoSize = false,
            Location = new Point(68, 36),
            Size = new Size(380, 20)
        });
        satir.Controls.Add(new Label
        {
            Text = durum,
            Font = Tema.GovdeKalın,
            ForeColor = durumRenk,
            BackColor = Color.White,
            TextAlign = ContentAlignment.MiddleRight,
            AutoSize = false,
            Location = new Point(440, 0),
            Size = new Size(180, 68)
        });
        return satir;
    }
}
