namespace GorselProg.UI;

/// <summary>Açıklama, ikon ve büyük bir sayıdan oluşan özet kartı.</summary>
public class OzetKarti : Panel
{
    private readonly Label _deger;

    public string Deger
    {
        get => _deger.Text;
        set => _deger.Text = value;
    }

    public OzetKarti(string aciklama, string ikon, Color renk, Rectangle alan)
    {
        Bounds = alan;
        BackColor = Color.White;
        Controls.Add(new Label
        {
            Text = ikon,
            Font = Tema.IkonBuyuk,
            ForeColor = renk == Tema.Yazi ? Tema.Vurgu : renk,
            BackColor = Color.White,
            TextAlign = ContentAlignment.TopRight,
            AutoSize = false,
            Location = new Point(alan.Width - 56, 14),
            Size = new Size(44, 32)
        });
        Controls.Add(new Label
        {
            Text = aciklama,
            Font = Tema.GovdeKucuk,
            ForeColor = Tema.Yazi,
            BackColor = Color.White,
            AutoSize = false,
            Location = new Point(16, 16),
            Size = new Size(alan.Width - 72, 54)
        });
        _deger = new Label
        {
            Font = Tema.Sayi,
            ForeColor = renk,
            BackColor = Color.White,
            AutoSize = false,
            Location = new Point(12, alan.Height - 60),
            Size = new Size(alan.Width - 20, 50)
        };
        Controls.Add(_deger);
        _deger.BringToFront();
    }
}
