using System.Globalization;
using GorselProg.Data;
using GorselProg.UI;

namespace GorselProg.Forms;

public class FrmKitapDetay : Sayfa
{
    public FrmKitapDetay(int kitapId) : base("Kitap")
    {
        var kitap = OrnekDepo.Kitap(kitapId);
        var tr = new CultureInfo("tr-TR");

        var sirt = new Panel
        {
            Location = new Point(28, 64),
            Size = new Size(220, 300),
            BackColor = Tema.Zemin
        };
        sirt.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            using var baslik = new SolidBrush(Tema.Kagit);
            g.DrawString(kitap.Ad, Tema.BaslikKucuk, baslik, new RectangleF(20, 28, 180, 120));
            using var alt = new SolidBrush(Tema.Vurgu);
            g.DrawString(kitap.Yazar, Tema.Govde, alt, new RectangleF(20, 160, 180, 48));
        };
        Kagit.Controls.Add(sirt);

        int y = 64;
        Satir("Yazar", kitap.Yazar, y);
        Satir("Tür", kitap.Tur, y += 48);
        Satir("Sayfa", kitap.Sayfa.ToString(tr), y += 48);
        Satir("Raf", kitap.Raf, y += 48);
        Satir("Müsait adet", kitap.Adet.ToString(tr), y += 48);
        Satir("ISBN", string.IsNullOrWhiteSpace(kitap.Isbn) ? "—" : kitap.Isbn, y += 48);

        var gecmisBaslik = new Label
        {
            Text = "Ödünç geçmişi",
            Font = Tema.GovdeKalın,
            ForeColor = Tema.Yazi,
            BackColor = Tema.Kagit,
            AutoSize = false,
            Location = new Point(28, 384),
            Size = new Size(400, 24)
        };
        Kagit.Controls.Add(gecmisBaslik);

        var gecmis = OrnekDepo.Oduncler.Where(o => o.KitapId == kitapId).OrderByDescending(o => o.Verilis).ToList();
        if (gecmis.Count == 0)
        {
            Kagit.Controls.Add(new Label
            {
                Text = "Bu kitabın ödünç kaydı yok.",
                Font = Tema.Govde,
                ForeColor = Tema.Yazi,
                BackColor = Tema.Kagit,
                AutoSize = false,
                Location = new Point(28, 416),
                Size = new Size(500, 24)
            });
            return;
        }

        var liste = new Panel
        {
            Location = new Point(28, 416),
            Size = new Size(968, 180),
            BackColor = Tema.Kagit,
            AutoScroll = true
        };
        Kagit.Controls.Add(liste);

        int satirY = 0;
        foreach (var odunc in gecmis)
        {
            var ogrenci = OrnekDepo.Ogrenci(odunc.OgrenciId);
            var durum = odunc.Acik
                ? (odunc.GecenGun > 0 ? $"{odunc.GecenGun} gün gecikti" : "Açık")
                : $"İade {odunc.Iade:d MMMM} · {odunc.CezaTL:0} TL";
            liste.Controls.Add(new Label
            {
                Text = $"{ogrenci.AdSoyad}   ·   veriliş {odunc.Verilis.ToString("d MMMM", tr)}   ·   {durum}",
                Font = Tema.Govde,
                ForeColor = odunc.GecenGun > 0 ? Tema.Hata : Tema.Yazi,
                BackColor = Tema.Kagit,
                AutoSize = false,
                Location = new Point(0, satirY),
                Size = new Size(900, 24)
            });
            satirY += 28;
        }
    }

    private void Satir(string ad, string deger, int y)
    {
        Kagit.Controls.Add(new Label
        {
            Text = ad,
            Font = Tema.GovdeKucuk,
            ForeColor = Tema.Yazi,
            BackColor = Tema.Kagit,
            AutoSize = false,
            Location = new Point(272, y),
            Size = new Size(200, 18)
        });
        Kagit.Controls.Add(new Label
        {
            Text = deger,
            Font = Tema.Govde,
            ForeColor = Tema.Yazi,
            BackColor = Tema.Kagit,
            AutoSize = false,
            Location = new Point(272, y + 18),
            Size = new Size(680, 24)
        });
    }
}
