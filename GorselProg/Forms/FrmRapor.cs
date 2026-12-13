using System.Globalization;
using GorselProg.Data;
using GorselProg.UI;

namespace GorselProg.Forms;

public class FrmRapor : Sayfa
{
    private static readonly CultureInfo Tr = new("tr-TR");
    private readonly DateTimePicker dtpBas = new();
    private readonly DateTimePicker dtpBit = new();
    private readonly ComboBox cmbTur = new();
    private readonly TextBox txtAra = new();
    private readonly Panel pnlGunler = new();
    private readonly Panel pnlKayitlar = new();
    private readonly Label lblKayitBaslik = new();
    private bool _icerden;
    private DateTime? _gun;

    public FrmRapor() : base("Rapor")
    {
        ClientSize = new Size(1180, 768);
        foreach (Control kontrol in Controls)
        {
            if (ReferenceEquals(kontrol, Kagit))
                kontrol.Size = new Size(1124, 660);
            else if (kontrol is Panel ust)
            {
                ust.Width = 1124;
                foreach (Control alt in ust.Controls)
                    if (alt is YuvarlakButon)
                        alt.Left = 1004;
            }
        }

        OzetleriEkle();
        Kagit.Controls.Add(Filtre());

        Kagit.Controls.Add(new Label
        {
            Text = "Gün gün",
            Font = Tema.GovdeKalın,
            ForeColor = Tema.Yazi,
            BackColor = Tema.Kagit,
            Location = new Point(28, 308),
            Size = new Size(330, 28)
        });

        pnlGunler.Location = new Point(28, 340);
        pnlGunler.Size = new Size(330, 292);
        pnlGunler.AutoScroll = true;
        pnlGunler.BackColor = Tema.Kagit;
        Kagit.Controls.Add(pnlGunler);

        lblKayitBaslik.Font = Tema.GovdeKalın;
        lblKayitBaslik.ForeColor = Tema.Yazi;
        lblKayitBaslik.BackColor = Tema.Kagit;
        lblKayitBaslik.Location = new Point(374, 308);
        lblKayitBaslik.Size = new Size(722, 28);
        Kagit.Controls.Add(lblKayitBaslik);

        pnlKayitlar.Location = new Point(374, 340);
        pnlKayitlar.Size = new Size(722, 292);
        pnlKayitlar.AutoScroll = true;
        pnlKayitlar.BackColor = Tema.Kagit;
        Kagit.Controls.Add(pnlKayitlar);

        Ciz();
    }

    private void OzetleriEkle()
    {
        Kagit.Controls.Add(new OzetKarti("Bugün ödünç verilen", Ikon.AcikKitap, Tema.Yazi, new Rectangle(28, 56, 168, 160))
        {
            Deger = OrnekDepo.BugunOduncSayisi.ToString(Tr)
        });
        Kagit.Controls.Add(new OzetKarti("Bugün tahsil edilen ceza", Ikon.Ceza, Tema.Yazi, new Rectangle(208, 56, 168, 160))
        {
            Deger = $"{OrnekDepo.BugunCeza:0} TL"
        });
        Kagit.Controls.Add(new OzetKarti("Şu an geciken ödünç", Ikon.Uyari, Tema.Hata, new Rectangle(388, 56, 168, 160))
        {
            Deger = OrnekDepo.GecikenSayisi.ToString(Tr)
        });
        var grafik = new HaftaGrafigi
        {
            Location = new Point(568, 56),
            Size = new Size(528, 160)
        };
        grafik.Goster(OrnekDepo.SonGunler(7));
        Kagit.Controls.Add(grafik);
    }

    private Panel Filtre()
    {
        var kart = new Panel
        {
            Location = new Point(28, 228),
            Size = new Size(1068, 72),
            BackColor = Color.White
        };
        kart.Controls.Add(Tarih("Başlangıç", dtpBas, 16, 8));
        kart.Controls.Add(Tarih("Bitiş", dtpBit, 230, 8));
        kart.Controls.Add(Liste("Kayıt", cmbTur, 444, 8));
        kart.Controls.Add(Arama(658, 8));

        dtpBas.Value = DateTime.Today.AddDays(-30);
        dtpBit.Value = DateTime.Today;
        cmbTur.SelectedIndex = 0;
        dtpBas.ValueChanged += (_, _) => TarihDegisti();
        dtpBit.ValueChanged += (_, _) => TarihDegisti();
        cmbTur.SelectedIndexChanged += (_, _) => Ciz();
        txtAra.TextChanged += (_, _) => Ciz();
        return kart;
    }

    private void TarihDegisti()
    {
        if (_icerden)
            return;
        _gun = null;
        Ciz();
    }

    private void Ciz()
    {
        var aralik = Aralik();
        var aranan = txtAra.Text.Trim();
        var gunler = Gunler(aralik.Bas, aralik.Bit, aranan);
        CizGunler(gunler);
        CizKayitlar(Kayitlar(aralik.Bas, aralik.Bit, aranan));
    }

    private (DateTime Bas, DateTime Bit) Aralik()
    {
        var bas = dtpBas.Value.Date;
        var bit = dtpBit.Value.Date;
        return bas <= bit ? (bas, bit) : (bit, bas);
    }

    private List<(DateTime Gun, int Verilen, int Teslim)> Gunler(DateTime bas, DateTime bit, string aranan)
    {
        var kayitlar = OrnekDepo.Oduncler.Where(o => Uyuyor(o, aranan)).ToList();
        var tarihler = kayitlar
            .Select(o => o.Verilis.Date)
            .Concat(kayitlar.Where(o => o.Iade != null).Select(o => o.Iade!.Value.Date))
            .Where(t => t >= bas && t <= bit)
            .Distinct()
            .OrderByDescending(t => t);

        return tarihler.Select(gun => (
            gun,
            kayitlar.Count(o => o.Verilis.Date == gun),
            kayitlar.Count(o => o.Iade?.Date == gun)
        )).ToList();
    }

    private List<OduncKaydi> Kayitlar(DateTime bas, DateTime bit, string aranan)
    {
        var tur = cmbTur.SelectedItem as string ?? "Tümü";
        return OrnekDepo.Oduncler
            .Where(o => Uyuyor(o, aranan) && TarihUyuyor(o, tur, bas, bit))
            .OrderByDescending(o => tur == "Teslim edilenler" ? o.Iade ?? o.Verilis : o.Verilis)
            .ThenByDescending(o => o.Id)
            .ToList();
    }

    private bool TarihUyuyor(OduncKaydi kayit, string tur, DateTime bas, DateTime bit)
    {
        var gun = _gun;
        bool aralikta(DateTime tarih) => tarih.Date >= bas && tarih.Date <= bit && (gun == null || tarih.Date == gun);

        return tur switch
        {
            "Verilenler" => aralikta(kayit.Verilis),
            "Teslim edilenler" => kayit.Iade != null && aralikta(kayit.Iade.Value),
            _ => aralikta(kayit.Verilis) || (kayit.Iade != null && aralikta(kayit.Iade.Value))
        };
    }

    private static bool Uyuyor(OduncKaydi kayit, string aranan)
    {
        if (aranan.Length == 0)
            return true;
        var uye = OrnekDepo.Ogrenci(kayit.OgrenciId);
        var kitap = OrnekDepo.Kitap(kayit.KitapId);
        return uye.Ad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
            || uye.Soyad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
            || uye.AdSoyad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
            || kitap.Ad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
            || kitap.Yazar.Contains(aranan, StringComparison.CurrentCultureIgnoreCase);
    }

    private void CizGunler(List<(DateTime Gun, int Verilen, int Teslim)> gunler)
    {
        pnlGunler.Controls.Clear();
        pnlGunler.AutoScrollPosition = new Point(0, 0);
        if (gunler.Count == 0)
        {
            pnlGunler.Controls.Add(Bos("Bu aralıkta verilen veya teslim edilen kitap yok."));
            return;
        }

        int y = 0;
        foreach (var satir in gunler)
        {
            var secili = _gun == satir.Gun;
            var kart = new Panel
            {
                Location = new Point(0, y),
                Size = new Size(310, 78),
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Tag = satir.Gun
            };
            kart.Paint += (_, e) =>
            {
                using var kalem = new Pen(secili ? Tema.Vurgu : Tema.Kagit, secili ? 2 : 1);
                e.Graphics.DrawRectangle(kalem, 0, 0, kart.Width - 1, kart.Height - 1);
            };
            kart.Controls.Add(Yazi(satir.Gun.ToString("d MMMM yyyy", Tr), Tema.GovdeKalın, 14, 10, 280, 24, Color.White));
            kart.Controls.Add(Yazi($"{satir.Verilen} kitap verildi", Tema.GovdeKucuk, 14, 36, 280, 18, Color.White));
            kart.Controls.Add(Yazi($"{satir.Teslim} kitap teslim edildi", Tema.GovdeKucuk, 14, 54, 280, 18, Color.White));
            void sec(object? s, EventArgs e) => GunSec(satir.Gun);
            kart.Click += sec;
            foreach (Control alt in kart.Controls)
            {
                alt.Click += sec;
                alt.Cursor = Cursors.Hand;
            }
            pnlGunler.Controls.Add(kart);
            y += 88;
        }
    }

    private void GunSec(DateTime gun)
    {
        _icerden = true;
        _gun = _gun == gun ? null : gun;
        if (_gun != null)
        {
            dtpBas.Value = gun;
            dtpBit.Value = gun;
        }
        else
        {
            dtpBas.Value = DateTime.Today.AddDays(-30);
            dtpBit.Value = DateTime.Today;
        }
        _icerden = false;
        Ciz();
    }

    private void CizKayitlar(List<OduncKaydi> kayitlar)
    {
        var tur = cmbTur.SelectedItem as string ?? "Tümü";
        lblKayitBaslik.Text = tur == "Tümü"
            ? $"{kayitlar.Count} kayıt"
            : $"{tur}  ·  {kayitlar.Count} kayıt";

        pnlKayitlar.Controls.Clear();
        pnlKayitlar.AutoScrollPosition = new Point(0, 0);
        if (kayitlar.Count == 0)
        {
            pnlKayitlar.Controls.Add(Bos("Bu filtreye uygun kayıt yok."));
            return;
        }

        int y = 0;
        foreach (var kayit in kayitlar)
        {
            var uye = OrnekDepo.Ogrenci(kayit.OgrenciId);
            var kitap = OrnekDepo.Kitap(kayit.KitapId);
            var kart = new Panel
            {
                Location = new Point(0, y),
                Size = new Size(700, 84),
                BackColor = Color.White
            };
            kart.Controls.Add(Yazi(uye.Ad, Tema.GovdeKalın, 14, 12, 150, 22, Color.White));
            kart.Controls.Add(Yazi(uye.Soyad, Tema.Govde, 168, 12, 150, 22, Color.White));
            kart.Controls.Add(Yazi($"Id {uye.Id}", Tema.GovdeKucuk, 14, 38, 200, 18, Color.White));
            kart.Controls.Add(Yazi(kitap.Ad, Tema.GovdeKalın, 330, 12, 350, 22, Color.White));
            kart.Controls.Add(Yazi(kitap.Yazar, Tema.GovdeKucuk, 330, 36, 350, 18, Color.White));
            kart.Controls.Add(Yazi($"Veriliş  {kayit.Verilis.ToString("d MMMM yyyy", Tr)}", Tema.GovdeKucuk, 14, 58, 300, 18, Color.White));
            kart.Controls.Add(Durum(kayit, 330, 58));
            pnlKayitlar.Controls.Add(kart);
            y += 94;
        }
    }

    private static Label Durum(OduncKaydi kayit, int x, int y)
    {
        string metin;
        Color renk = Tema.Yazi;
        if (kayit.Iade == null)
        {
            metin = kayit.GecenGun > 0
                ? $"Teslim edilmedi  ·  {kayit.GecenGun} gün gecikti"
                : $"Teslim edilmedi  ·  son gün {kayit.SonTeslim.ToString("d MMMM", Tr)}";
            if (kayit.GecenGun > 0)
                renk = Tema.Hata;
        }
        else if (kayit.CezaTL > 0)
        {
            metin = $"Teslim {kayit.Iade.Value.ToString("d MMMM yyyy", Tr)}  ·  {kayit.CezaTL:0} TL ceza";
            renk = Tema.Hata;
        }
        else
        {
            metin = $"Teslim {kayit.Iade.Value.ToString("d MMMM yyyy", Tr)}";
        }

        return Yazi(metin, Tema.GovdeKucuk, x, y, 350, 18, Color.White, renk);
    }

    private static Label Bos(string metin)
    {
        return new Label
        {
            Text = metin,
            Font = Tema.Govde,
            ForeColor = Tema.Yazi,
            BackColor = Tema.Kagit,
            Location = new Point(0, 8),
            Size = new Size(420, 28)
        };
    }


    private static Panel Tarih(string etiket, DateTimePicker kutu, int x, int y)
    {
        var panel = new Panel { Location = new Point(x, y), Size = new Size(198, 56), BackColor = Color.White };
        panel.Controls.Add(new Label
        {
            Text = etiket,
            Font = Tema.GovdeKucuk,
            ForeColor = Tema.Yazi,
            BackColor = Color.White,
            Location = new Point(0, 0),
            Size = new Size(198, 18)
        });
        kutu.Format = DateTimePickerFormat.Short;
        kutu.Font = Tema.Govde;
        kutu.Margin = Padding.Empty;
        var yukseklik = Math.Max(24, kutu.PreferredSize.Height);
        var cerceve = new Panel
        {
            Location = new Point(0, 18),
            Size = new Size(198, yukseklik + 2),
            BackColor = Tema.Vurgu
        };
        kutu.Location = new Point(1, 1);
        kutu.Size = new Size(196, yukseklik);
        cerceve.Controls.Add(kutu);
        panel.Controls.Add(cerceve);
        return panel;
    }

    private static Panel Liste(string etiket, ComboBox kutu, int x, int y)
    {
        var panel = new Panel { Location = new Point(x, y), Size = new Size(198, 56), BackColor = Color.White };
        panel.Controls.Add(new Label
        {
            Text = etiket,
            Font = Tema.GovdeKucuk,
            ForeColor = Tema.Yazi,
            BackColor = Color.White,
            Location = new Point(0, 0),
            Size = new Size(198, 18)
        });
        var cerceve = new Panel
        {
            Location = new Point(0, 18),
            Size = new Size(198, 36),
            BackColor = Tema.Vurgu,
            Padding = new Padding(1)
        };
        var ic = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8, 4, 4, 2) };
        kutu.DropDownStyle = ComboBoxStyle.DropDownList;
        kutu.FlatStyle = FlatStyle.Flat;
        kutu.Font = Tema.Govde;
        kutu.BackColor = Color.White;
        kutu.ForeColor = Tema.Yazi;
        kutu.Dock = DockStyle.Fill;
        kutu.DrawMode = DrawMode.OwnerDrawFixed;
        kutu.ItemHeight = 22;
        kutu.DrawItem += ListeOgesiCiz;
        kutu.Items.AddRange(new object[] { "Tümü", "Verilenler", "Teslim edilenler" });
        ic.Controls.Add(kutu);
        cerceve.Controls.Add(ic);
        panel.Controls.Add(cerceve);
        return panel;
    }

    private static void ListeOgesiCiz(object? sender, DrawItemEventArgs e)
    {
        if (sender is not ComboBox kutu || e.Index < 0)
            return;

        var kapali = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
        var uzerinde = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        using var firca = new SolidBrush(!kapali && uzerinde ? Tema.Kagit : Color.White);
        e.Graphics.FillRectangle(firca, e.Bounds);
        var alan = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height);
        TextRenderer.DrawText(
            e.Graphics,
            kutu.Items[e.Index]?.ToString() ?? "",
            e.Font ?? Tema.Govde,
            alan,
            Tema.Yazi,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
    }

    private Panel Arama(int x, int y)
    {
        var panel = new Panel { Location = new Point(x, y), Size = new Size(390, 56), BackColor = Color.White };
        panel.Controls.Add(new Label
        {
            Text = "Ara",
            Font = Tema.GovdeKucuk,
            ForeColor = Tema.Yazi,
            BackColor = Color.White,
            Location = new Point(0, 0),
            Size = new Size(390, 18)
        });
        var cerceve = new Panel
        {
            Location = new Point(0, 18),
            Size = new Size(390, 36),
            BackColor = Tema.Vurgu,
            Padding = new Padding(1)
        };
        var ic = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8, 8, 8, 0) };
        txtAra.BorderStyle = BorderStyle.None;
        txtAra.Dock = DockStyle.Fill;
        txtAra.Font = Tema.Govde;
        txtAra.BackColor = Color.White;
        txtAra.ForeColor = Tema.Yazi;
        txtAra.PlaceholderText = "Üye adı, soyadı veya kitap";
        ic.Controls.Add(txtAra);
        cerceve.Controls.Add(ic);
        panel.Controls.Add(cerceve);
        return panel;
    }

    private static Label Yazi(string metin, Font font, int x, int y, int w, int h, Color zemin, Color? renk = null)
    {
        return new Label
        {
            Text = metin,
            Font = font,
            ForeColor = renk ?? Tema.Yazi,
            BackColor = zemin,
            AutoSize = false,
            AutoEllipsis = true,
            Location = new Point(x, y),
            Size = new Size(w, h)
        };
    }
}
