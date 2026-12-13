using Microsoft.Data.SqlClient;

namespace GorselProg.UI;

public class Sayfa : Form
{
    protected Panel Kagit { get; }

    protected Sayfa(string ad)
    {
        Text = "Kütüphane — " + ad;
        Icon = Tema.Simge;
        Font = Tema.Govde;
        BackColor = Tema.Zemin;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1080, 720);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96f, 96f);

        var ust = new Panel
        {
            Location = new Point(28, 16),
            Size = new Size(1024, 52),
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
            Size = new Size(760, 52),
            TextAlign = ContentAlignment.MiddleLeft
        });
        var btnGeri = new YuvarlakButon
        {
            Name = "btnGeri",
            Text = "Geri",
            Ikon = Ikon.Geri,
            Size = new Size(120, Tema.ButonYuksekligi),
            Location = new Point(904, 4)
        };
        btnGeri.Click += (_, _) => Close();
        ust.Controls.Add(btnGeri);
        Controls.Add(ust);

        Kagit = new Panel
        {
            Location = new Point(28, 80),
            Size = new Size(1024, 612),
            BackColor = Tema.Kagit
        };
        Kagit.Controls.Add(new Label
        {
            Text = ad,
            Font = Tema.BaslikKucuk,
            ForeColor = Tema.Yazi,
            BackColor = Tema.Kagit,
            AutoSize = false,
            Location = new Point(28, 18),
            Size = new Size(640, 28)
        });
        Controls.Add(Kagit);
    }

    protected static void Uyar(string mesaj)
    {
        MessageBox.Show(mesaj, "Kütüphane", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    protected static void Bilgi(string mesaj)
    {
        MessageBox.Show(mesaj, "Kütüphane", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>Veritabanı işlemini çalıştırır. Hata olursa uyarı gösterir ve false döner.</summary>
    protected static bool Dene(Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                "Veritabanı işlemi tamamlanamadı.\n\n" + ex.Message,
                "Kütüphane",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (InvalidOperationException ex)
        {
            Uyar(ex.Message);
        }
        return false;
    }

    protected static bool Onay(string mesaj)
    {
        return MessageBox.Show(mesaj, "Kütüphane", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
