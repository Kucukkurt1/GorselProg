using System.Drawing.Drawing2D;

namespace GorselProg.UI;

public static class Tema
{
    public static readonly Color Zemin = ColorTranslator.FromHtml("#1F3D32");
    public static readonly Color Kagit = ColorTranslator.FromHtml("#F6F1E7");
    public static readonly Color Vurgu = ColorTranslator.FromHtml("#C4A46B");
    public static readonly Color Buton = ColorTranslator.FromHtml("#E2C56A");
    public static readonly Color ButonUst = ColorTranslator.FromHtml("#EBD488");
    public static readonly Color ButonBasili = ColorTranslator.FromHtml("#D4B45A");
    public static readonly Color ButonTaban = ColorTranslator.FromHtml("#C4A04A");
    public static readonly Color Yazi = ColorTranslator.FromHtml("#2C2416");
    public static readonly Color Hata = ColorTranslator.FromHtml("#8C3A3A");
    public static readonly Color GrafikVerilen = ColorTranslator.FromHtml("#1F7A54");
    public static readonly Color GrafikIade = ColorTranslator.FromHtml("#C08A1E");
    public static readonly Color Cizgi = ColorTranslator.FromHtml("#D9D2C3");

    public static readonly Font Sayi = new("Segoe UI", 28f, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font Saat = new("Segoe UI", 18f, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font Baslik = new("Georgia", 28f, FontStyle.Bold, GraphicsUnit.Point);
    public static readonly Font BaslikKucuk = new("Georgia", 16f, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font Govde = new("Segoe UI", 11f, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font GovdeKalın = new("Segoe UI", 11f, FontStyle.Bold, GraphicsUnit.Point);
    public static readonly Font GovdeKucuk = new("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);

    public static readonly Font GovdeKucukKalin = new("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point);
    public static readonly Font IkonKucuk = new("Segoe MDL2 Assets", 12f, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font IkonBuyuk = new("Segoe MDL2 Assets", 17f, FontStyle.Regular, GraphicsUnit.Point);

    public static readonly Icon Simge = new(typeof(Tema).Assembly.GetManifestResourceStream("uygulama.ico")!);

    public const int ButonYuksekligi = 44;
    public const int ButonYaricap = 10;
    public const int Bosluk = 16;

    public static GraphicsPath Kose(Rectangle alan, int yaricap)
    {
        int cap = Math.Max(2, yaricap * 2);
        var yol = new GraphicsPath();
        yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
        yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
        yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
