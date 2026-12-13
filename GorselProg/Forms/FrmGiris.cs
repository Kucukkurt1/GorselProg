using GorselProg.Data;
using GorselProg.UI;
using Microsoft.Data.SqlClient;

namespace GorselProg.Forms;

public class FrmGiris : Form
{
    private readonly TextBox txtKullanici = new();
    private readonly TextBox txtSifre = new();
    private readonly YuvarlakButon btnGiris = new();
    private readonly Label lblUyari = new();

    public FrmGiris()
    {
        HazirlaPencere();
        var kart = HazirlaKart();
        var sag = HazirlaSagPanel();
        var sol = HazirlaSolPanel();
        kart.Controls.Add(sag);
        kart.Controls.Add(sol);
        Controls.Add(kart);
        AcceptButton = btnGiris;
        Shown += (_, _) => txtKullanici.Focus();
    }

    private void HazirlaPencere()
    {
        Text = "Kütüphane — Görevli girişi";
        Icon = Tema.Simge;
        Font = Tema.Govde;
        BackColor = Tema.Zemin;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(960, 600);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96f, 96f);
    }

    private Panel HazirlaKart()
    {
        var kart = new Panel
        {
            Size = new Size(860, 500),
            Location = new Point(50, 50),
            BackColor = Tema.Kagit
        };
        return kart;
    }

    private Panel HazirlaSolPanel()
    {
        var sol = new Panel
        {
            Dock = DockStyle.Left,
            Width = 340,
            BackColor = Tema.Zemin
        };
        sol.Paint += SolPanel_Paint;
        return sol;
    }

    private void SolPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel sol)
            return;

        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        g.Clear(Tema.Zemin);

        const int genislik1 = 42;
        const int genislik2 = 36;
        const int genislik3 = 48;
        const int boy1 = 168;
        const int boy2 = 150;
        const int boy3 = 178;
        const int ara = 18;

        int grup = genislik1 + ara + genislik2 + ara + genislik3;
        int x = (sol.Width - grup) / 2;
        var baslikOlcu = g.MeasureString("Kütüphane", Tema.Baslik, PointF.Empty, StringFormat.GenericTypographic);
        float blok = boy3 + 36 + baslikOlcu.Height;
        float taban = ((sol.Height - blok) / 2f) + boy3;

        CizSirt(g, x, (int)(taban - boy1), genislik1, boy1, Tema.Vurgu);
        CizSirt(g, x + genislik1 + ara, (int)(taban - boy2), genislik2, boy2, Tema.Kagit);
        CizSirt(g, x + genislik1 + ara + genislik2 + ara, (int)(taban - boy3), genislik3, boy3, Tema.Vurgu);
        CizOrtali(g, "Kütüphane", Tema.Baslik, Tema.Kagit, sol.Width / 2f, taban + 32);
    }

    private static void CizSirt(Graphics g, int x, int y, int genislik, int yukseklik, Color renk)
    {
        var alan = new Rectangle(x, y, genislik, yukseklik);
        using var yol = Tema.Kose(alan, 4);
        using var firca = new SolidBrush(renk);
        g.FillPath(firca, yol);

        using var etiket = new Pen(Tema.Zemin, 2);
        g.DrawLine(etiket, x + 8, y + 28, x + genislik - 8, y + 28);
        g.DrawLine(etiket, x + 8, y + yukseklik - 24, x + genislik - 8, y + yukseklik - 24);
    }

    private static void CizOrtali(Graphics g, string yazi, Font font, Color renk, float merkezX, float y)
    {
        using var firca = new SolidBrush(renk);
        var format = StringFormat.GenericTypographic;
        var olcu = g.MeasureString(yazi, font, PointF.Empty, format);
        g.DrawString(yazi, font, firca, merkezX - (olcu.Width / 2f), y, format);
    }

    private Panel HazirlaSagPanel()
    {
        var sag = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.Kagit
        };

        const int x = 60;
        const int genislik = 400;

        var baslik = new Label
        {
            Text = "Görevli girişi",
            Font = Tema.BaslikKucuk,
            ForeColor = Tema.Yazi,
            BackColor = Tema.Kagit,
            AutoSize = false,
            Location = new Point(x, 78),
            Size = new Size(genislik, 42)
        };
        var cizgi = new Panel
        {
            BackColor = Tema.Vurgu,
            Location = new Point(x, 126),
            Size = new Size(42, 2)
        };

        var lblKullanici = Etiket("Kullanıcı adı", x, 164, genislik);
        var kutuKullanici = Alan(txtKullanici, x, 190, genislik, gizli: false);
        var lblSifre = Etiket("Şifre", x, 256, genislik);
        var kutuSifre = Alan(txtSifre, x, 282, genislik, gizli: true);

        lblUyari.Text = "";
        lblUyari.Font = Tema.GovdeKucuk;
        lblUyari.ForeColor = Tema.Hata;
        lblUyari.BackColor = Tema.Kagit;
        lblUyari.AutoSize = false;
        lblUyari.Location = new Point(x, 338);
        lblUyari.Size = new Size(genislik, 36);

        btnGiris.Name = "btnGiris";
        btnGiris.Text = "Giriş yap";
        btnGiris.Ikon = Ikon.Kisi;
        btnGiris.Location = new Point(x, 390);
        btnGiris.Size = new Size(genislik, Tema.ButonYuksekligi);
        btnGiris.Click += btnGiris_Click;

        sag.Controls.Add(baslik);
        sag.Controls.Add(cizgi);
        sag.Controls.Add(lblKullanici);
        sag.Controls.Add(kutuKullanici);
        sag.Controls.Add(lblSifre);
        sag.Controls.Add(kutuSifre);
        sag.Controls.Add(lblUyari);
        sag.Controls.Add(btnGiris);
        return sag;
    }

    private static Label Etiket(string yazi, int x, int y, int genislik)
    {
        return new Label
        {
            Text = yazi,
            Font = Tema.Govde,
            ForeColor = Tema.Yazi,
            BackColor = Tema.Kagit,
            AutoSize = false,
            Location = new Point(x, y),
            Size = new Size(genislik, 22)
        };
    }

    private static Panel Alan(TextBox kutu, int x, int y, int genislik, bool gizli)
    {
        var cerceve = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(genislik, Tema.ButonYuksekligi),
            BackColor = Tema.Vurgu,
            Padding = new Padding(1)
        };
        var ic = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12, 11, 12, 0)
        };
        kutu.BorderStyle = BorderStyle.None;
        kutu.Dock = DockStyle.Fill;
        kutu.Font = Tema.Govde;
        kutu.BackColor = Color.White;
        kutu.ForeColor = Tema.Yazi;
        if (gizli)
        {
            kutu.Name = "txtSifre";
            kutu.UseSystemPasswordChar = true;
        }
        else
        {
            kutu.Name = "txtKullanici";
        }

        ic.Controls.Add(kutu);
        cerceve.Controls.Add(ic);
        return cerceve;
    }

    private void btnGiris_Click(object? sender, EventArgs e)
    {
        var kullanici = txtKullanici.Text.Trim();
        var sifre = txtSifre.Text;
        string? mesaj = null;

        if (kullanici.Length == 0 && sifre.Length == 0)
            mesaj = "Kullanıcı adı ve şifre boş bırakılamaz.";
        else if (kullanici.Length == 0)
            mesaj = "Kullanıcı adı boş bırakılamaz.";
        else if (sifre.Length == 0)
            mesaj = "Şifre boş bırakılamaz.";

        if (mesaj != null)
        {
            lblUyari.Text = mesaj;
            MessageBox.Show(mesaj, "Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (kullanici.Length == 0)
                txtKullanici.Focus();
            else
                txtSifre.Focus();
            return;
        }

        bool dogru;
        try
        {
            dogru = Db.GirisDogru(kullanici, sifre);
        }
        catch (SqlException ex)
        {
            MessageBox.Show("Veritabanına bağlanılamadı.\n\n" + ex.Message, "Giriş", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (!dogru)
        {
            mesaj = "Kullanıcı adı veya şifre hatalı.";
            lblUyari.Text = mesaj;
            MessageBox.Show(mesaj, "Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSifre.Clear();
            txtSifre.Focus();
            return;
        }

        lblUyari.Text = "";
        Hide();
        using var pano = new FrmPano();
        pano.ShowDialog(this);
        Show();
        txtSifre.Clear();
        txtKullanici.Focus();
    }
}
