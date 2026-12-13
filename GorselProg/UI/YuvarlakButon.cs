namespace GorselProg.UI;

public class YuvarlakButon : Button
{
    private bool _ustunde;
    private bool _basili;
    private bool _dolu = true;
    private string _ikon = "";

    /// <summary>Yazının solunda çizilen ikon. Boşsa yalnızca yazı görünür.</summary>
    public string Ikon
    {
        get => _ikon;
        set
        {
            _ikon = value;
            Invalidate();
        }
    }

    public bool Dolu
    {
        get => _dolu;
        set
        {
            _dolu = value;
            Invalidate();
        }
    }

    public YuvarlakButon()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Tema.Kagit;
        ForeColor = Tema.Yazi;
        Font = Tema.Govde;
        Cursor = Cursors.Hand;
        Height = Tema.ButonYuksekligi;
        TabStop = true;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _ustunde = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _ustunde = false;
        _basili = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        _basili = true;
        Invalidate();
        base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        _basili = false;
        Invalidate();
        base.OnMouseUp(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
        g.Clear(Parent?.BackColor ?? Tema.Kagit);

        var alan = new Rectangle(0, 0, Width - 1, Height - 1);
        using var yol = Tema.Kose(alan, 6);

        var yuz = !Enabled
            ? Color.FromArgb(150, Tema.Buton)
            : _basili
                ? Tema.ButonBasili
                : _ustunde
                    ? Tema.ButonUst
                    : Tema.Buton;
        var taban = Enabled ? Tema.ButonTaban : Color.FromArgb(150, Tema.ButonTaban);

        g.SetClip(yol);
        using (var firca = new SolidBrush(yuz))
            g.FillRectangle(firca, alan);
        using (var firca = new SolidBrush(taban))
            g.FillRectangle(firca, 0, Height - 4, Width, 4);
        g.ResetClip();

        var yaziAlani = new Rectangle(8, 0, Width - 16, Height - 4);
        var yazi = Enabled ? Tema.Yazi : Color.FromArgb(160, Tema.Yazi);
        if (_ikon.Length > 0)
        {
            const int ikonGenisligi = 22;
            const int ara = 6;
            int yaziGenisligi = TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding).Width;
            int sol = Math.Max(6, (Width - ikonGenisligi - ara - yaziGenisligi) / 2);
            TextRenderer.DrawText(g, _ikon, Tema.IkonKucuk, new Rectangle(sol, 1, ikonGenisligi, Height - 4), yazi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(sol + ikonGenisligi + ara, 0, Width - sol - ikonGenisligi - ara - 4, Height - 4), yazi,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            return;
        }

        TextRenderer.DrawText(
            g,
            Text,
            Font,
            yaziAlani,
            yazi,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}
