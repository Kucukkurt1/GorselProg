using System.Drawing.Drawing2D;
using System.Globalization;

namespace GorselProg.UI;

/// <summary>Son günlerde verilen ve iade edilen kitap sayısını yan yana sütunlarla çizer.</summary>
public class HaftaGrafigi : Panel
{
    private const int SutunGenisligi = 20;
    private const int SutunArasi = 2;
    private const int Kenar = 16;
    private const int UstBosluk = 58;
    private const int AltBosluk = 28;

    private static readonly CultureInfo Tr = new("tr-TR");
    private readonly ToolTip _ipucu = new() { InitialDelay = 100, ReshowDelay = 50 };
    private IReadOnlyList<(DateTime Gun, int Verilen, int Iade)> _gunler = Array.Empty<(DateTime, int, int)>();
    private int _uzerinde = -1;

    public HaftaGrafigi()
    {
        DoubleBuffered = true;
        BackColor = Color.White;
    }

    public void Goster(IReadOnlyList<(DateTime Gun, int Verilen, int Iade)> gunler)
    {
        _gunler = gunler;
        AccessibleName = "Son günlerin ödünç grafiği. " + string.Join("; ", gunler.Select(Aciklama));
        Invalidate();
    }

    private static string Aciklama((DateTime Gun, int Verilen, int Iade) g) =>
        $"{g.Gun.ToString("d MMMM dddd", Tr)}: {g.Verilen} verildi, {g.Iade} iade edildi";

    private float BantGenisligi => (Width - 2f * Kenar) / Math.Max(1, _gunler.Count);

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Yaz(g, "Son 7 gün", Tema.GovdeKalın, new Rectangle(Kenar - 4, 10, 160, 24), TextFormatFlags.Left);
        Aciklik(g, Width - 222, "Verilen", Tema.GrafikVerilen);
        Aciklik(g, Width - 122, "İade edilen", Tema.GrafikIade);

        int taban = Height - AltBosluk;
        if (_gunler.Count == 0)
            return;

        int enCok = Math.Max(1, _gunler.Max(x => Math.Max(x.Verilen, x.Iade)));
        float bant = BantGenisligi;
        for (int i = 0; i < _gunler.Count; i++)
        {
            var gun = _gunler[i];
            float solu = Kenar + i * bant;
            if (i == _uzerinde)
            {
                using var zemin = new SolidBrush(Tema.Kagit);
                g.FillRectangle(zemin, solu, UstBosluk - 18, bant, taban - UstBosluk + 18);
            }

            int x = (int)(solu + (bant - 2 * SutunGenisligi - SutunArasi) / 2);
            Sutun(g, x, taban, gun.Verilen, enCok, Tema.GrafikVerilen);
            Sutun(g, x + SutunGenisligi + SutunArasi, taban, gun.Iade, enCok, Tema.GrafikIade);

            bool bugun = gun.Gun.Date == DateTime.Today;
            Yaz(g, bugun ? "Bugün" : gun.Gun.ToString("d MMM", Tr),
                bugun ? Tema.GovdeKucukKalin : Tema.GovdeKucuk,
                new Rectangle((int)solu, taban + 4, (int)bant, 20), TextFormatFlags.HorizontalCenter);
        }

        using var cizgi = new Pen(Tema.Cizgi, 1);
        g.DrawLine(cizgi, Kenar, taban, Width - Kenar, taban);

        if (_gunler.All(x => x.Verilen == 0 && x.Iade == 0))
            Yaz(g, "Son 7 günde ödünç veya iade yok.", Tema.Govde,
                new Rectangle(0, UstBosluk, Width, taban - UstBosluk),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private static void Sutun(Graphics g, int x, int taban, int deger, int enCok, Color renk)
    {
        if (deger == 0)
            return;
        int boy = Math.Max(6, (taban - UstBosluk) * deger / enCok);
        int ust = taban - boy;
        const int cap = 8;
        using var yol = new GraphicsPath();
        yol.AddArc(x, ust, cap, cap, 180, 90);
        yol.AddArc(x + SutunGenisligi - cap, ust, cap, cap, 270, 90);
        yol.AddLine(x + SutunGenisligi, taban, x, taban);
        yol.CloseFigure();
        using var firca = new SolidBrush(renk);
        g.FillPath(firca, yol);
        Yaz(g, deger.ToString(Tr), Tema.GovdeKucuk, new Rectangle(x - 8, ust - 18, SutunGenisligi + 16, 18), TextFormatFlags.HorizontalCenter);
    }

    private static void Aciklik(Graphics g, int x, string yazi, Color renk)
    {
        using var firca = new SolidBrush(renk);
        g.FillRectangle(firca, x, 17, 12, 12);
        Yaz(g, yazi, Tema.GovdeKucuk, new Rectangle(x + 16, 13, 96, 20), TextFormatFlags.Left);
    }

    private static void Yaz(Graphics g, string yazi, Font font, Rectangle alan, TextFormatFlags bicim) =>
        TextRenderer.DrawText(g, yazi, font, alan, Tema.Yazi, bicim | TextFormatFlags.NoPrefix);

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int sira = e.X < Kenar || e.X >= Width - Kenar || e.Y < UstBosluk - 18
            ? -1
            : (int)((e.X - Kenar) / BantGenisligi);
        if (sira >= _gunler.Count)
            sira = -1;
        if (sira == _uzerinde)
            return;
        _uzerinde = sira;
        _ipucu.SetToolTip(this, sira < 0 ? "" : Aciklama(_gunler[sira]));
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _uzerinde = -1;
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _ipucu.Dispose();
        base.Dispose(disposing);
    }
}
