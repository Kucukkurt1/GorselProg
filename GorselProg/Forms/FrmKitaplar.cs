using GorselProg.Data;
using GorselProg.UI;

namespace GorselProg.Forms;

public class FrmKitaplar : Sayfa
{
    private readonly TextBox txtKitapAra = new();
    private readonly TextBox txtYazarAra = new();
    private readonly TextBox txtAd = new();
    private readonly TextBox txtYazar = new();
    private readonly ComboBox cmbTur = new();
    private readonly TextBox txtSayfa = new();
    private readonly ComboBox cmbRaf = new();
    private readonly TextBox txtAdet = new();
    private readonly TextBox txtIsbn = new();
    private readonly Panel pnlKartlar = new();
    private readonly YuvarlakButon btnKaydet = new();
    private readonly ComboBox cmbFiltreTur = new();
    private readonly ComboBox cmbFiltreRaf = new();
    private readonly Label lblSayfa = new();
    private readonly YuvarlakButon btnOnceki = new();
    private readonly YuvarlakButon btnSonraki = new();
    private int _seciliId;
    private int _sayfa;
    private const int SayfaBoyu = 6;

    public FrmKitaplar() : base("Kitaplar")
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

        var filtre = new Panel
        {
            Location = new Point(28, 56),
            Size = new Size(700, 156),
            BackColor = Color.White
        };
        filtre.Controls.Add(new Label
        {
            Text = "Filtre",
            Font = Tema.GovdeKalın,
            ForeColor = Tema.Yazi,
            BackColor = Color.White,
            Location = new Point(16, 10),
            Size = new Size(200, 22)
        });
        filtre.Controls.Add(Alan("Kitap adı", txtKitapAra, 16, 36, 328, Color.White));
        filtre.Controls.Add(Alan("Yazar", txtYazarAra, 356, 36, 328, Color.White));
        filtre.Controls.Add(Liste("Tür", cmbFiltreTur, "cmbFiltreTur", FiltreTurler, 16, 96, 328, Color.White, inceCerceve: true));
        filtre.Controls.Add(Liste("Raf", cmbFiltreRaf, "cmbFiltreRaf", FiltreRaflar, 356, 96, 328, Color.White, inceCerceve: true));
        Kagit.Controls.Add(filtre);
        txtKitapAra.PlaceholderText = "Kitap adı";
        txtYazarAra.PlaceholderText = "Yazar adı";
        txtKitapAra.TextChanged += (_, _) => FiltreDegisti();
        txtYazarAra.TextChanged += (_, _) => FiltreDegisti();
        cmbFiltreTur.SelectedIndex = 0;
        cmbFiltreRaf.SelectedIndex = 0;
        cmbFiltreTur.SelectedIndexChanged += (_, _) => FiltreDegisti();
        cmbFiltreRaf.SelectedIndexChanged += (_, _) => FiltreDegisti();

        pnlKartlar.Location = new Point(28, 224);
        pnlKartlar.Size = new Size(700, 336);
        pnlKartlar.BackColor = Tema.Kagit;
        Kagit.Controls.Add(pnlKartlar);

        btnOnceki.Name = "btnOnceki";
        btnOnceki.Text = "Önceki";
        btnOnceki.Ikon = Ikon.Onceki;
        btnOnceki.Dolu = false;
        btnOnceki.Location = new Point(28, 572);
        btnOnceki.Size = new Size(120, Tema.ButonYuksekligi);
        btnOnceki.Click += (_, _) => SayfaGit(_sayfa - 1);
        btnSonraki.Name = "btnSonraki";
        btnSonraki.Text = "Sonraki";
        btnSonraki.Ikon = Ikon.Sonraki;
        btnSonraki.Dolu = false;
        btnSonraki.Location = new Point(608, 572);
        btnSonraki.Size = new Size(120, Tema.ButonYuksekligi);
        btnSonraki.Click += (_, _) => SayfaGit(_sayfa + 1);
        lblSayfa.Font = Tema.GovdeKucuk;
        lblSayfa.ForeColor = Tema.Yazi;
        lblSayfa.BackColor = Tema.Kagit;
        lblSayfa.TextAlign = ContentAlignment.MiddleCenter;
        lblSayfa.AutoSize = false;
        lblSayfa.Location = new Point(156, 572);
        lblSayfa.Size = new Size(444, Tema.ButonYuksekligi);
        Kagit.Controls.Add(btnOnceki);
        Kagit.Controls.Add(lblSayfa);
        Kagit.Controls.Add(btnSonraki);

        int y = 56;
        Kagit.Controls.Add(Alan("Kitap adı", txtAd, 752, y, 340));
        Kagit.Controls.Add(Alan("Yazar", txtYazar, 752, y += 62, 340));
        Kagit.Controls.Add(Liste("Tür", cmbTur, "cmbTur", Turler, 752, y += 62, 340, inceCerceve: true));
        Kagit.Controls.Add(Alan("Sayfa", txtSayfa, 752, y += 62, 340));
        Kagit.Controls.Add(Liste("Raf", cmbRaf, "cmbRaf", Raflar, 752, y += 62, 340, inceCerceve: true));
        Kagit.Controls.Add(Alan("Adet", txtAdet, 752, y += 62, 340));
        Kagit.Controls.Add(Alan("ISBN", txtIsbn, 752, y += 62, 340));

        btnKaydet.Name = "btnKaydet";
        btnKaydet.Text = "Kaydet";
        btnKaydet.Ikon = Ikon.Kaydet;
        btnKaydet.Location = new Point(752, 500);
        btnKaydet.Size = new Size(164, Tema.ButonYuksekligi);
        btnKaydet.Enabled = false;
        btnKaydet.Click += btnKaydet_Click;
        txtAd.TextChanged += (_, _) => KaydiIzle();
        txtYazar.TextChanged += (_, _) => KaydiIzle();
        txtSayfa.TextChanged += (_, _) => KaydiIzle();
        txtAdet.TextChanged += (_, _) => KaydiIzle();
        cmbTur.SelectedIndexChanged += (_, _) => KaydiIzle();
        cmbRaf.SelectedIndexChanged += (_, _) => KaydiIzle();
        var btnSil = new YuvarlakButon
        {
            Name = "btnSil",
            Text = "Sil",
            Ikon = Ikon.Sil,
            Dolu = false,
            Location = new Point(928, 500),
            Size = new Size(164, Tema.ButonYuksekligi)
        };
        btnSil.Click += btnSil_Click;
        var btnTemizle = new YuvarlakButon
        {
            Name = "btnTemizle",
            Text = "Yeni kayıt",
            Ikon = Ikon.Yeni,
            Dolu = false,
            Location = new Point(752, 556),
            Size = new Size(164, Tema.ButonYuksekligi)
        };
        btnTemizle.Click += (_, _) => Temizle();
        var btnDetay = new YuvarlakButon
        {
            Name = "btnDetay",
            Text = "Detay",
            Ikon = Ikon.Detay,
            Dolu = false,
            Location = new Point(928, 556),
            Size = new Size(164, Tema.ButonYuksekligi)
        };
        btnDetay.Click += btnDetay_Click;
        Kagit.Controls.Add(btnKaydet);
        Kagit.Controls.Add(btnSil);
        Kagit.Controls.Add(btnTemizle);
        Kagit.Controls.Add(btnDetay);
        Ciz();
    }

    private void FiltreDegisti()
    {
        _sayfa = 0;
        Ciz();
    }

    private void SayfaGit(int sayfa)
    {
        _sayfa = sayfa;
        Ciz();
    }

    private List<KitapKaydi> Filtreli()
    {
        var ad = txtKitapAra.Text.Trim();
        var yazar = txtYazarAra.Text.Trim();
        var tur = cmbFiltreTur.SelectedItem as string;
        var raf = cmbFiltreRaf.SelectedItem as string;
        return OrnekDepo.Kitaplar
            .Where(k =>
                (ad.Length == 0 || k.Ad.Contains(ad, StringComparison.CurrentCultureIgnoreCase))
                && (yazar.Length == 0 || k.Yazar.Contains(yazar, StringComparison.CurrentCultureIgnoreCase))
                && (string.IsNullOrEmpty(tur) || tur == "Tümü" || k.Tur == tur)
                && (string.IsNullOrEmpty(raf) || raf == "Tümü" || k.Raf == raf))
            .OrderBy(k => k.Yazar)
            .ThenBy(k => k.Ad)
            .ToList();
    }

    private void Ciz()
    {
        pnlKartlar.Controls.Clear();
        var liste = Filtreli();
        var sayfaSayisi = Math.Max(1, (int)Math.Ceiling(liste.Count / (double)SayfaBoyu));
        if (_sayfa >= sayfaSayisi)
            _sayfa = sayfaSayisi - 1;
        if (_sayfa < 0)
            _sayfa = 0;

        lblSayfa.Text = liste.Count == 0
            ? "0 kitap"
            : $"{liste.Count} kitap  ·  sayfa {_sayfa + 1} / {sayfaSayisi}";
        btnOnceki.Enabled = _sayfa > 0;
        btnSonraki.Enabled = _sayfa < sayfaSayisi - 1;

        if (liste.Count == 0)
        {
            pnlKartlar.Controls.Add(new Label
            {
                Text = "Bu filtreye uygun kitap yok.",
                Font = Tema.Govde,
                ForeColor = Tema.Yazi,
                BackColor = Tema.Kagit,
                AutoSize = false,
                Location = new Point(0, 8),
                Size = new Size(660, 28)
            });
            return;
        }

        var dilim = liste.Skip(_sayfa * SayfaBoyu).Take(SayfaBoyu).ToList();
        for (int i = 0; i < dilim.Count; i++)
        {
            int sutun = i % 2;
            int satir = i / 2;
            pnlKartlar.Controls.Add(Kart(dilim[i], sutun * 356, satir * 112));
        }
    }

    private Panel Kart(KitapKaydi kitap, int x, int y)
    {
        var secili = kitap.Id == _seciliId;
        var kart = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(344, 100),
            BackColor = Color.White,
            Cursor = Cursors.Hand,
            Tag = kitap.Id
        };
        kart.Paint += (_, e) =>
        {
            using var kalem = new Pen(secili ? Tema.Vurgu : Tema.Kagit, secili ? 2 : 1);
            e.Graphics.DrawRectangle(kalem, 0, 0, kart.Width - 1, kart.Height - 1);
        };
        kart.Controls.Add(new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(8, 100),
            BackColor = Tema.Vurgu
        });
        kart.Controls.Add(Yazi(kitap.Ad, Tema.GovdeKalın, 20, 12, 308, 24));
        kart.Controls.Add(Yazi(kitap.Yazar, Tema.Govde, 20, 38, 308, 22));
        kart.Controls.Add(Yazi($"{kitap.Tur}  ·  {kitap.Sayfa} sayfa  ·  Raf {kitap.Raf}  ·  {kitap.Adet} adet", Tema.GovdeKucuk, 20, 64, 308, 24));
        void sec(object? s, EventArgs e) => Sec(kitap);
        Bagla(kart, sec);
        return kart;
    }

    private static Label Yazi(string metin, Font font, int x, int y, int w, int h)
    {
        return new Label
        {
            Text = metin,
            Font = font,
            ForeColor = Tema.Yazi,
            BackColor = Color.White,
            AutoSize = false,
            Location = new Point(x, y),
            Size = new Size(w, h)
        };
    }

    private static void Bagla(Control kontrol, EventHandler tik)
    {
        kontrol.Click += tik;
        kontrol.Cursor = Cursors.Hand;
        foreach (Control alt in kontrol.Controls)
            Bagla(alt, tik);
    }

    private void Sec(KitapKaydi kitap)
    {
        _seciliId = kitap.Id;
        txtAd.Text = kitap.Ad;
        txtYazar.Text = kitap.Yazar;
        DegerSec(cmbTur, kitap.Tur);
        txtSayfa.Text = kitap.Sayfa.ToString();
        DegerSec(cmbRaf, kitap.Raf);
        txtAdet.Text = kitap.Adet.ToString();
        txtIsbn.Text = kitap.Isbn;
        Ciz();
    }

    private void Temizle()
    {
        _seciliId = 0;
        txtAd.Clear();
        txtYazar.Clear();
        cmbTur.SelectedIndex = -1;
        txtSayfa.Clear();
        cmbRaf.SelectedIndex = -1;
        txtAdet.Clear();
        txtIsbn.Clear();
        Ciz();
        KaydiIzle();
    }

    private bool FormDolu()
    {
        return txtAd.Text.Trim().Length > 0
            && txtYazar.Text.Trim().Length > 0
            && cmbTur.SelectedIndex >= 0
            && cmbRaf.SelectedIndex >= 0
            && int.TryParse(txtSayfa.Text.Trim(), out var sayfa) && sayfa > 0
            && int.TryParse(txtAdet.Text.Trim(), out var adet) && adet >= 0;
    }

    private void KaydiIzle()
    {
        btnKaydet.Enabled = FormDolu();
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (!FormDolu())
            return;

        var ad = txtAd.Text.Trim();
        var yazar = txtYazar.Text.Trim();
        var tur = cmbTur.SelectedItem as string;
        var raf = cmbRaf.SelectedItem as string;
        if (ad.Length == 0 || yazar.Length == 0)
        {
            Uyar("Kitap adı ve yazar boş bırakılamaz.");
            return;
        }
        if (tur == null || raf == null)
        {
            Uyar("Tür ve raf seçilmelidir.");
            return;
        }
        if (!int.TryParse(txtSayfa.Text.Trim(), out var sayfa) || sayfa <= 0
            || !int.TryParse(txtAdet.Text.Trim(), out var adet) || adet < 0)
        {
            Uyar("Sayfa sayısı sıfırdan büyük, adet sıfır veya daha büyük bir sayı olmalıdır.");
            return;
        }

        var kitap = new KitapKaydi
        {
            Id = _seciliId,
            Ad = ad,
            Yazar = yazar,
            Tur = tur,
            Sayfa = sayfa,
            Raf = raf,
            Adet = adet,
            Isbn = txtIsbn.Text.Trim()
        };
        var kaydedildi = Dene(() =>
        {
            if (_seciliId == 0)
                OrnekDepo.EkleKitap(kitap);
            else
                OrnekDepo.GuncelleKitap(kitap);
        });
        if (!kaydedildi)
            return;
        var yeni = _seciliId == 0;
        Temizle();
        Bilgi(yeni ? $"\"{kitap.Ad}\" eklendi." : $"\"{kitap.Ad}\" güncellendi.");
    }

    private void btnDetay_Click(object? sender, EventArgs e)
    {
        if (_seciliId == 0)
        {
            Uyar("Detayını görmek için bir kitap seçin.");
            return;
        }
        using var detay = new FrmKitapDetay(_seciliId);
        detay.ShowDialog(this);
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (_seciliId == 0)
        {
            Uyar("Silmek için bir kitap seçin.");
            return;
        }
        if (!Onay("Bu kitabı silmek istiyor musunuz?"))
            return;
        string? hata = null;
        if (!Dene(() => hata = OrnekDepo.SilKitap(_seciliId)))
            return;
        if (hata != null)
        {
            Uyar(hata);
            return;
        }
        Temizle();
        Bilgi("Kitap silindi.");
    }

    private static readonly string[] Turler =
    {
        "Roman", "Öykü", "Şiir", "Deneme", "Tarih", "Felsefe", "Bilim", "Çocuk", "Biyografi", "Polisiye"
    };

    private static readonly string[] Raflar =
    {
        "A-01", "A-02", "A-04", "A-05", "A-12", "B-02", "B-08", "B-11", "C-03", "C-08", "D-01", "D-06"
    };

    private static readonly string[] FiltreTurler = BasinaTumu(Turler);
    private static readonly string[] FiltreRaflar = BasinaTumu(Raflar);

    private static string[] BasinaTumu(string[] liste)
    {
        var sonuc = new string[liste.Length + 1];
        sonuc[0] = "Tümü";
        liste.CopyTo(sonuc, 1);
        return sonuc;
    }

    private static void DegerSec(ComboBox kutu, string deger)
    {
        var sira = kutu.Items.IndexOf(deger);
        kutu.SelectedIndex = sira;
    }

    private static void ListeOgesiCiz(object? sender, DrawItemEventArgs e)
    {
        if (sender is not ComboBox kutu || e.Index < 0)
            return;

        var kapaliKutu = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
        var uzerinde = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        var zemin = !kapaliKutu && uzerinde ? Tema.Kagit : Color.White;
        using var firca = new SolidBrush(zemin);
        e.Graphics.FillRectangle(firca, e.Bounds);
        var metin = kutu.Items[e.Index]?.ToString() ?? "";
        var alan = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height);
        TextRenderer.DrawText(
            e.Graphics,
            metin,
            e.Font ?? Tema.Govde,
            alan,
            Tema.Yazi,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
    }

    private static Panel Liste(string etiket, ComboBox kutu, string ad, string[] secenekler, int x, int y, int genislik, Color? zemin = null, bool inceCerceve = false)
    {
        var renk = zemin ?? Tema.Kagit;
        var kapsayici = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(genislik, 54),
            BackColor = renk
        };
        kapsayici.Controls.Add(new Label
        {
            Text = etiket,
            Font = Tema.GovdeKucuk,
            ForeColor = Tema.Yazi,
            BackColor = renk,
            AutoSize = false,
            Location = new Point(0, 0),
            Size = new Size(genislik, 18)
        });
        var cerceve = new Panel
        {
            Location = new Point(0, 18),
            Size = new Size(genislik, 36),
            BackColor = inceCerceve ? Tema.Vurgu : Color.White,
            Padding = inceCerceve ? new Padding(1) : Padding.Empty
        };
        var ic = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(8, 6, 4, 4)
        };
        kutu.Name = ad;
        kutu.DropDownStyle = ComboBoxStyle.DropDownList;
        kutu.FlatStyle = FlatStyle.Flat;
        kutu.Font = Tema.Govde;
        kutu.BackColor = Color.White;
        kutu.ForeColor = Tema.Yazi;
        kutu.Dock = DockStyle.Fill;
        kutu.DrawMode = DrawMode.OwnerDrawFixed;
        kutu.ItemHeight = 24;
        kutu.DrawItem += ListeOgesiCiz;
        kutu.Items.AddRange(secenekler);
        ic.Controls.Add(kutu);
        cerceve.Controls.Add(ic);
        kapsayici.Controls.Add(cerceve);
        return kapsayici;
    }

    private static Panel Alan(string etiket, TextBox kutu, int x, int y, int genislik, Color? zemin = null)
    {
        var renk = zemin ?? Tema.Kagit;
        var kapsayici = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(genislik, 54),
            BackColor = renk
        };
        kapsayici.Controls.Add(new Label
        {
            Text = etiket,
            Font = Tema.GovdeKucuk,
            ForeColor = Tema.Yazi,
            BackColor = renk,
            AutoSize = false,
            Location = new Point(0, 0),
            Size = new Size(genislik, 18)
        });
        var cerceve = new Panel
        {
            Location = new Point(0, 18),
            Size = new Size(genislik, 36),
            BackColor = Tema.Vurgu,
            Padding = new Padding(1)
        };
        var ic = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8, 8, 8, 0) };
        kutu.BorderStyle = BorderStyle.None;
        kutu.Dock = DockStyle.Fill;
        kutu.Font = Tema.Govde;
        kutu.BackColor = Color.White;
        kutu.ForeColor = Tema.Yazi;
        ic.Controls.Add(kutu);
        cerceve.Controls.Add(ic);
        kapsayici.Controls.Add(cerceve);
        return kapsayici;
    }
}
