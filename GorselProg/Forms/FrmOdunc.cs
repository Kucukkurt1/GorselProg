using System.Globalization;
using GorselProg.Data;
using GorselProg.UI;

namespace GorselProg.Forms;

public class FrmOdunc : Sayfa
{
    private readonly TextBox txtUyeAra = new();
    private readonly TextBox txtUyeAd = new();
    private readonly TextBox txtUyeSoyad = new();
    private readonly TextBox txtUyeNo = new();
    private readonly TextBox txtKitapAra = new();
    private readonly TextBox txtKitapAd = new();
    private readonly TextBox txtYazar = new();
    private readonly DateTimePicker dtpSonTeslim = new();
    private readonly Panel pnlUyeSonuc = new();
    private readonly Panel pnlKitapSonuc = new();
    private readonly Label lblOzet = new();
    private readonly TextBox txtIadeAra = new();
    private readonly TextBox txtIadeUyeAd = new();
    private readonly TextBox txtIadeUyeSoyad = new();
    private readonly TextBox txtIadeUyeNo = new();
    private readonly TextBox txtIadeKitap = new();
    private readonly TextBox txtIadeYazar = new();
    private readonly Panel pnlIadeSonuc = new();
    private readonly Label lblCezaGun = new();
    private readonly Label lblCezaTutar = new();
    private int _uyeId;
    private int _kitapId;
    private int _seciliOdunc;

    public FrmOdunc(bool iade) : base(iade ? "İade al" : "Ödünç ver")
    {
        if (iade)
            HazirlaIade();
        else
            HazirlaVer();
    }

    private void HazirlaVer()
    {
        Kagit.Controls.Add(KartUye());
        Kagit.Controls.Add(KartKitap());

        Kagit.Controls.Add(Etiket("Son teslim", 28, 470));
        dtpSonTeslim.Name = "dtpSonTeslim";
        dtpSonTeslim.Format = DateTimePickerFormat.Short;
        dtpSonTeslim.Font = Tema.Govde;
        dtpSonTeslim.Location = new Point(28, 494);
        dtpSonTeslim.Size = new Size(200, 32);
        dtpSonTeslim.Value = DateTime.Today.AddDays(7);
        dtpSonTeslim.ValueChanged += (_, _) => OzetYaz();
        Kagit.Controls.Add(dtpSonTeslim);

        lblOzet.Font = Tema.Govde;
        lblOzet.ForeColor = Tema.Yazi;
        lblOzet.BackColor = Tema.Kagit;
        lblOzet.AutoSize = false;
        lblOzet.Location = new Point(250, 496);
        lblOzet.Size = new Size(500, 28);
        lblOzet.Text = "Üye ve kitap seçilince özet burada görünür.";
        Kagit.Controls.Add(lblOzet);

        var btnOduncVer = new YuvarlakButon
        {
            Name = "btnOduncVer",
            Text = "Ödünç ver",
            Ikon = Ikon.OduncVer,
            Location = new Point(772, 488),
            Size = new Size(220, Tema.ButonYuksekligi)
        };
        btnOduncVer.Click += btnOduncVer_Click;
        Kagit.Controls.Add(btnOduncVer);
        UyeSonuclari();
        KitapSonuclari();
    }

    private Panel KartUye()
    {
        var kart = new Panel
        {
            Location = new Point(28, 60),
            Size = new Size(474, 390),
            BackColor = Color.White
        };
        kart.Controls.Add(KartBaslik("Üye"));
        kart.Controls.Add(Arama(txtUyeAra, "txtUyeAra", "Üye adı yazın", 20, 48, 434));
        txtUyeAra.TextChanged += (_, _) => UyeSonuclari();
        pnlUyeSonuc.Location = new Point(20, 100);
        pnlUyeSonuc.Size = new Size(434, 150);
        pnlUyeSonuc.BackColor = Color.White;
        kart.Controls.Add(pnlUyeSonuc);
        kart.Controls.Add(KilitliAlan("Ad", txtUyeAd, "txtUyeAd", 20, 264, 136));
        kart.Controls.Add(KilitliAlan("Soyad", txtUyeSoyad, "txtUyeSoyad", 164, 264, 150));
        kart.Controls.Add(KilitliAlan("Id", txtUyeNo, "txtUyeNo", 322, 264, 132));
        return kart;
    }

    private Panel KartKitap()
    {
        var kart = new Panel
        {
            Location = new Point(518, 60),
            Size = new Size(474, 390),
            BackColor = Color.White
        };
        kart.Controls.Add(KartBaslik("Kitap"));
        kart.Controls.Add(Arama(txtKitapAra, "txtKitapAra", "Kitap adı yazın", 20, 48, 434));
        txtKitapAra.TextChanged += (_, _) => KitapSonuclari();
        pnlKitapSonuc.Location = new Point(20, 100);
        pnlKitapSonuc.Size = new Size(434, 150);
        pnlKitapSonuc.BackColor = Color.White;
        kart.Controls.Add(pnlKitapSonuc);
        kart.Controls.Add(KilitliAlan("Kitap adı", txtKitapAd, "txtKitapAd", 20, 264, 250));
        kart.Controls.Add(KilitliAlan("Yazar", txtYazar, "txtYazar", 286, 264, 168));
        return kart;
    }

    private void UyeSonuclari()
    {
        pnlUyeSonuc.Controls.Clear();
        var aranan = txtUyeAra.Text.Trim();
        if (aranan.Length == 0)
        {
            pnlUyeSonuc.Controls.Add(Ipucu("Üye adını yazın, listeden seçin."));
            return;
        }

        var liste = OrnekDepo.Ogrenciler
            .Where(o => o.AdSoyad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase))
            .Take(4)
            .ToList();
        if (liste.Count == 0)
        {
            pnlUyeSonuc.Controls.Add(Ipucu("Bu ada uygun üye yok."));
            return;
        }

        int y = 0;
        foreach (var uye in liste)
        {
            var satir = SonucSatiri(uye.AdSoyad, uye.Id.ToString(), y);
            void sec(object? s, EventArgs e)
            {
                _uyeId = uye.Id;
                txtUyeAd.Text = uye.Ad;
                txtUyeSoyad.Text = uye.Soyad;
                txtUyeNo.Text = uye.Id.ToString();
                OzetYaz();
            }
            satir.Click += sec;
            foreach (Control alt in satir.Controls)
            {
                alt.Click += sec;
                alt.Cursor = Cursors.Hand;
            }
            pnlUyeSonuc.Controls.Add(satir);
            y += 36;
        }
    }

    private void KitapSonuclari()
    {
        pnlKitapSonuc.Controls.Clear();
        var aranan = txtKitapAra.Text.Trim();
        if (aranan.Length == 0)
        {
            pnlKitapSonuc.Controls.Add(Ipucu("Kitap adını yazın, listeden seçin."));
            return;
        }

        var liste = OrnekDepo.Kitaplar
            .Where(k => k.Ad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase))
            .Take(4)
            .ToList();
        if (liste.Count == 0)
        {
            pnlKitapSonuc.Controls.Add(Ipucu("Bu ada uygun kitap yok."));
            return;
        }

        int y = 0;
        foreach (var kitap in liste)
        {
            var stok = kitap.Adet > 0 ? $"{kitap.Adet} adet" : "Stok yok";
            var satir = SonucSatiri(kitap.Ad, stok, y, kitap.Adet == 0);
            void sec(object? s, EventArgs e)
            {
                if (kitap.Adet <= 0)
                {
                    Uyar("Bu kitabın stokta kopyası yok.");
                    return;
                }
                _kitapId = kitap.Id;
                txtKitapAd.Text = kitap.Ad;
                txtYazar.Text = kitap.Yazar;
                OzetYaz();
            }
            satir.Click += sec;
            foreach (Control alt in satir.Controls)
            {
                alt.Click += sec;
                alt.Cursor = Cursors.Hand;
            }
            pnlKitapSonuc.Controls.Add(satir);
            y += 36;
        }
    }

    private void OzetYaz()
    {
        if (_uyeId == 0 || _kitapId == 0)
        {
            lblOzet.Text = "Üye ve kitap seçilince özet burada görünür.";
            return;
        }
        lblOzet.Text = $"{txtUyeAd.Text} {txtUyeSoyad.Text}  ·  {txtKitapAd.Text}  ·  {dtpSonTeslim.Value:d MMMM}";
    }

    private static Label Ipucu(string yazi)
    {
        return new Label
        {
            Text = yazi,
            Font = Tema.GovdeKucuk,
            ForeColor = Tema.Yazi,
            BackColor = Color.White,
            Location = new Point(0, 8),
            Size = new Size(420, 24)
        };
    }

    private static Panel SonucSatiri(string sol, string sag, int y, bool stokYok = false)
    {
        var satir = new Panel
        {
            Location = new Point(0, y),
            Size = new Size(434, 34),
            BackColor = Tema.Kagit,
            Cursor = Cursors.Hand
        };
        satir.Controls.Add(new Label
        {
            Text = sol,
            Font = Tema.Govde,
            ForeColor = Tema.Yazi,
            BackColor = Tema.Kagit,
            Location = new Point(10, 6),
            Size = new Size(280, 22)
        });
        satir.Controls.Add(new Label
        {
            Text = sag,
            Font = Tema.GovdeKucuk,
            ForeColor = stokYok ? Tema.Hata : Tema.Yazi,
            BackColor = Tema.Kagit,
            TextAlign = ContentAlignment.MiddleRight,
            Location = new Point(290, 6),
            Size = new Size(130, 22)
        });
        return satir;
    }

    private static Label KartBaslik(string yazi)
    {
        return new Label
        {
            Text = yazi,
            Font = Tema.BaslikKucuk,
            ForeColor = Tema.Yazi,
            BackColor = Color.White,
            Location = new Point(20, 12),
            Size = new Size(200, 28)
        };
    }

    private static Panel Arama(TextBox kutu, string ad, string yerTutucu, int x, int y, int genislik)
    {
        var cerceve = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(genislik, 36),
            BackColor = Tema.Vurgu,
            Padding = new Padding(1)
        };
        var ic = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8, 8, 8, 0) };
        kutu.Name = ad;
        kutu.BorderStyle = BorderStyle.None;
        kutu.Dock = DockStyle.Fill;
        kutu.Font = Tema.Govde;
        kutu.BackColor = Color.White;
        kutu.ForeColor = Tema.Yazi;
        kutu.PlaceholderText = yerTutucu;
        ic.Controls.Add(kutu);
        cerceve.Controls.Add(ic);
        return cerceve;
    }

    private static Panel KilitliAlan(string etiket, TextBox kutu, string ad, int x, int y, int genislik)
    {
        var panel = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(genislik, 58),
            BackColor = Color.White
        };
        panel.Controls.Add(new Label
        {
            Text = etiket,
            Font = Tema.GovdeKucuk,
            ForeColor = Tema.Yazi,
            BackColor = Color.White,
            Location = new Point(0, 0),
            Size = new Size(genislik, 18)
        });
        var cerceve = new Panel
        {
            Location = new Point(0, 18),
            Size = new Size(genislik, 36),
            BackColor = Tema.Kagit,
            Padding = new Padding(1)
        };
        var ic = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Kagit, Padding = new Padding(8, 8, 8, 0) };
        kutu.Name = ad;
        kutu.BorderStyle = BorderStyle.None;
        kutu.Dock = DockStyle.Fill;
        kutu.Font = Tema.GovdeKalın;
        kutu.BackColor = Tema.Kagit;
        kutu.ForeColor = Tema.Yazi;
        kutu.ReadOnly = true;
        ic.Controls.Add(kutu);
        cerceve.Controls.Add(ic);
        panel.Controls.Add(cerceve);
        return panel;
    }

    private void HazirlaIade()
    {
        Kagit.Controls.Add(KartIadeListe());
        Kagit.Controls.Add(KartIadeDetay());

        var btnIadeAl = new YuvarlakButon
        {
            Name = "btnIadeAl",
            Text = "İade al",
            Ikon = Ikon.IadeAl,
            Location = new Point(772, 488),
            Size = new Size(220, Tema.ButonYuksekligi)
        };
        btnIadeAl.Click += btnIadeAl_Click;
        Kagit.Controls.Add(btnIadeAl);
        IadeSonuclari();
    }

    private Panel KartIadeListe()
    {
        var kart = new Panel
        {
            Location = new Point(28, 60),
            Size = new Size(474, 390),
            BackColor = Color.White
        };
        kart.Controls.Add(KartBaslik("Açık kayıtlar"));
        kart.Controls.Add(Arama(txtIadeAra, "txtIadeAra", "Üye veya kitap adı", 20, 48, 434));
        txtIadeAra.TextChanged += (_, _) => IadeSonuclari();
        pnlIadeSonuc.Location = new Point(20, 100);
        pnlIadeSonuc.Size = new Size(434, 270);
        pnlIadeSonuc.AutoScroll = true;
        pnlIadeSonuc.BackColor = Color.White;
        kart.Controls.Add(pnlIadeSonuc);
        return kart;
    }

    private Panel KartIadeDetay()
    {
        var kart = new Panel
        {
            Location = new Point(518, 60),
            Size = new Size(474, 390),
            BackColor = Color.White
        };
        kart.Controls.Add(KartBaslik("Seçilen iade"));
        kart.Controls.Add(KilitliAlan("Ad", txtIadeUyeAd, "txtIadeUyeAd", 20, 64, 136));
        kart.Controls.Add(KilitliAlan("Soyad", txtIadeUyeSoyad, "txtIadeUyeSoyad", 164, 64, 150));
        kart.Controls.Add(KilitliAlan("Id", txtIadeUyeNo, "txtIadeUyeNo", 322, 64, 132));
        kart.Controls.Add(KilitliAlan("Kitap adı", txtIadeKitap, "txtIadeKitap", 20, 148, 250));
        kart.Controls.Add(KilitliAlan("Yazar", txtIadeYazar, "txtIadeYazar", 286, 148, 168));

        var ceza = new Panel
        {
            Location = new Point(20, 230),
            Size = new Size(434, 130),
            BackColor = Tema.Kagit
        };
        lblCezaGun.Font = Tema.Govde;
        lblCezaGun.ForeColor = Tema.Yazi;
        lblCezaGun.BackColor = Tema.Kagit;
        lblCezaGun.AutoSize = false;
        lblCezaGun.Location = new Point(18, 18);
        lblCezaGun.Size = new Size(398, 24);
        lblCezaGun.Text = "Henüz kayıt seçilmedi";
        lblCezaTutar.Font = Tema.Sayi;
        lblCezaTutar.ForeColor = Tema.Yazi;
        lblCezaTutar.BackColor = Tema.Kagit;
        lblCezaTutar.AutoSize = false;
        lblCezaTutar.Location = new Point(16, 52);
        lblCezaTutar.Size = new Size(398, 48);
        lblCezaTutar.Text = "—";
        ceza.Controls.Add(lblCezaGun);
        ceza.Controls.Add(lblCezaTutar);
        kart.Controls.Add(ceza);
        return kart;
    }

    private void IadeSonuclari()
    {
        pnlIadeSonuc.Controls.Clear();
        pnlIadeSonuc.AutoScrollPosition = Point.Empty;
        var aranan = txtIadeAra.Text.Trim();
        var liste = OrnekDepo.AcikOduncler().Where(odunc =>
        {
            if (aranan.Length == 0)
                return true;
            var uye = OrnekDepo.Ogrenci(odunc.OgrenciId);
            var kitap = OrnekDepo.Kitap(odunc.KitapId);
            return uye.AdSoyad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
                || kitap.Ad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase);
        }).ToList();

        if (liste.Count == 0)
        {
            pnlIadeSonuc.Controls.Add(Ipucu(aranan.Length == 0 ? "Açık ödünç yok." : "Bu aramaya uygun kayıt yok."));
            return;
        }

        int y = 0;
        foreach (var odunc in liste)
        {
            var uye = OrnekDepo.Ogrenci(odunc.OgrenciId);
            var kitap = OrnekDepo.Kitap(odunc.KitapId);
            var satir = IadeSatiri(uye.AdSoyad, kitap.Ad, odunc, y);
            void sec(object? s, EventArgs e) => IadeSec(odunc);
            satir.Click += sec;
            foreach (Control alt in satir.Controls)
            {
                alt.Click += sec;
                alt.Cursor = Cursors.Hand;
            }
            pnlIadeSonuc.Controls.Add(satir);
            y += 72;
        }
    }

    private Panel IadeSatiri(string uye, string kitap, OduncKaydi odunc, int y)
    {
        var secili = odunc.Id == _seciliOdunc;
        var satir = new Panel
        {
            Location = new Point(0, y),
            Size = new Size(408, 64),
            BackColor = secili ? Tema.Kagit : Color.White,
            Cursor = Cursors.Hand
        };
        var daire = new Panel
        {
            Location = new Point(8, 12),
            Size = new Size(40, 40),
            BackColor = satir.BackColor
        };
        daire.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var firca = new SolidBrush(Tema.Vurgu);
            e.Graphics.FillEllipse(firca, 0, 0, 39, 39);
            TextRenderer.DrawText(e.Graphics, Harf(uye), Tema.GovdeKalın, new Rectangle(0, 0, 40, 40), Tema.Yazi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        satir.Controls.Add(daire);
        satir.Controls.Add(new Label
        {
            Text = uye,
            Font = Tema.GovdeKalın,
            ForeColor = Tema.Yazi,
            BackColor = satir.BackColor,
            Location = new Point(58, 8),
            Size = new Size(220, 22)
        });
        satir.Controls.Add(new Label
        {
            Text = kitap,
            Font = Tema.GovdeKucuk,
            ForeColor = Tema.Yazi,
            BackColor = satir.BackColor,
            Location = new Point(58, 32),
            Size = new Size(220, 20)
        });
        var durum = odunc.GecenGun > 0
            ? $"{odunc.GecenGun} gün"
            : odunc.SonTeslim.ToString("d MMMM", new CultureInfo("tr-TR"));
        satir.Controls.Add(new Label
        {
            Text = durum,
            Font = Tema.GovdeKalın,
            ForeColor = odunc.GecenGun > 0 ? Tema.Hata : Tema.Yazi,
            BackColor = satir.BackColor,
            TextAlign = ContentAlignment.MiddleRight,
            Location = new Point(280, 0),
            Size = new Size(120, 64)
        });
        return satir;
    }

    private void IadeSec(OduncKaydi odunc)
    {
        _seciliOdunc = odunc.Id;
        var uye = OrnekDepo.Ogrenci(odunc.OgrenciId);
        var kitap = OrnekDepo.Kitap(odunc.KitapId);
        txtIadeUyeAd.Text = uye.Ad;
        txtIadeUyeSoyad.Text = uye.Soyad;
        txtIadeUyeNo.Text = uye.Id.ToString();
        txtIadeKitap.Text = kitap.Ad;
        txtIadeYazar.Text = kitap.Yazar;
        if (odunc.GecenGun > 0)
        {
            lblCezaGun.ForeColor = Tema.Hata;
            lblCezaGun.Text = $"{odunc.GecenGun} gün gecikti";
            lblCezaTutar.ForeColor = Tema.Hata;
            lblCezaTutar.Text = $"{odunc.GecenGun * 5} TL";
        }
        else
        {
            lblCezaGun.ForeColor = Tema.Yazi;
            lblCezaGun.Text = "Gecikme yok";
            lblCezaTutar.ForeColor = Tema.Yazi;
            lblCezaTutar.Text = "0 TL";
        }
        // Liste yeniden çizilirken kaydırma yeri korunur.
        var kaydirma = -pnlIadeSonuc.AutoScrollPosition.Y;
        IadeSonuclari();
        pnlIadeSonuc.AutoScrollPosition = new Point(0, kaydirma);
    }

    private static string Harf(string adSoyad)
    {
        var tr = new CultureInfo("tr-TR");
        var parca = adSoyad.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parca.Length == 0)
            return "";
        if (parca.Length == 1)
            return parca[0][..1].ToUpper(tr);
        return string.Concat(parca[0][..1], parca[^1][..1]).ToUpper(tr);
    }

    private void btnOduncVer_Click(object? sender, EventArgs e)
    {
        if (_uyeId == 0 || _kitapId == 0)
        {
            Uyar("Üye ve kitap seçilmelidir.");
            return;
        }
        string? hata = null;
        if (!Dene(() => hata = OrnekDepo.OduncVer(_uyeId, _kitapId, dtpSonTeslim.Value)))
            return;
        if (hata != null)
        {
            Uyar(hata);
            return;
        }
        var sonTeslim = dtpSonTeslim.Value.ToString("d MMMM yyyy", new CultureInfo("tr-TR"));
        Bilgi($"\"{OrnekDepo.Kitap(_kitapId).Ad}\" ödünç verildi.\n\nÜye: {OrnekDepo.Ogrenci(_uyeId).AdSoyad}\nSon teslim: {sonTeslim}");
        Close();
    }

    private void btnIadeAl_Click(object? sender, EventArgs e)
    {
        if (_seciliOdunc == 0)
        {
            Uyar("İade edilecek kaydı seçin.");
            return;
        }
        string? hata = null;
        if (!Dene(() => hata = OrnekDepo.IadeAl(_seciliOdunc)))
            return;
        if (hata != null)
        {
            Uyar(hata);
            return;
        }
        var odunc = OrnekDepo.Oduncler.First(o => o.Id == _seciliOdunc);
        Bilgi($"\"{OrnekDepo.Kitap(odunc.KitapId).Ad}\" iade alındı.\n\n"
            + (odunc.CezaTL > 0 ? $"Gecikme cezası: {odunc.CezaTL:0} TL" : "Gecikme cezası yok."));
        Close();
    }

    private static Label Etiket(string yazi, int x, int y)
    {
        return new Label
        {
            Text = yazi,
            Font = Tema.Govde,
            ForeColor = Tema.Yazi,
            BackColor = Tema.Kagit,
            AutoSize = false,
            Location = new Point(x, y),
            Size = new Size(300, 22)
        };
    }

}
