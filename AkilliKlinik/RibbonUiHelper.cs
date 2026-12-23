using System.Drawing;
using System.Drawing.Drawing2D;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;

namespace AkilliKlinik;

public static class RibbonUiHelper
{
    public static void Hazirla(RibbonControl ribbon)
    {
        if (ribbon == null)
        {
            return;
        }

        foreach (BarItem item in ribbon.Items)
        {
            if (item is BarButtonItem button)
            {
                button.PaintStyle = BarItemPaintStyle.CaptionGlyph;
                button.RibbonStyle = RibbonItemStyles.Large | RibbonItemStyles.SmallWithText;
                button.ImageOptions.SvgImageSize = new Size(32, 32);

                bool ikonEksik = button.ImageOptions.Image == null
                    && button.ImageOptions.LargeImage == null
                    && button.ImageOptions.SvgImage == null;

                if (ikonEksik)
                {
                    var ikon = VarsayilanIkonOlustur(button.Caption);
                    button.ImageOptions.LargeImage = ikon;
                    button.ImageOptions.Image = ikon;
                }
            }
        }

        BosGruplariGizle(ribbon);
    }

    public static void BosGruplariGizle(RibbonControl ribbon)
    {
        if (ribbon == null)
        {
            return;
        }

        foreach (RibbonPage page in ribbon.Pages)
        {
            bool sayfadaGorunurGrupVar = false;

            foreach (RibbonPageGroup group in page.Groups)
            {
                bool gorunurOgeVar = false;

                foreach (BarItemLink link in group.ItemLinks)
                {
                    if (link.Visible && link.Item != null && link.Item.Visibility != BarItemVisibility.Never)
                    {
                        gorunurOgeVar = true;
                        break;
                    }
                }

                group.Visible = gorunurOgeVar;
                if (gorunurOgeVar)
                {
                    sayfadaGorunurGrupVar = true;
                }
            }

            page.Visible = sayfadaGorunurGrupVar;
        }
    }

    private static Bitmap VarsayilanIkonOlustur(string caption)
    {
        var bmp = new Bitmap(32, 32);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        (Color renk, string simge) = SimgeVeRenkSec(caption ?? string.Empty);

        using var firca = new SolidBrush(renk);
        using var yol = YuvarlakDikdortgen(new Rectangle(2, 2, 28, 28), 7);
        g.FillPath(firca, yol);

        using var yaziFirca = new SolidBrush(Color.White);
        using var font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        using var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        g.DrawString(simge, font, yaziFirca, new RectangleF(2, 2, 28, 28), format);

        return bmp;
    }

    private static (Color Renk, string Simge) SimgeVeRenkSec(string caption)
    {
        string metin = caption.ToLowerInvariant();
        if (metin.Contains("dashboard") || metin.Contains("grafik"))
        {
            return (Color.FromArgb(41, 128, 185), "DB");
        }
        if (metin.Contains("hasta"))
        {
            return (Color.FromArgb(39, 174, 96), "HS");
        }
        if (metin.Contains("doktor"))
        {
            return (Color.FromArgb(22, 160, 133), "DR");
        }
        if (metin.Contains("randevu"))
        {
            return (Color.FromArgb(142, 68, 173), "RN");
        }
        if (metin.Contains("muayene"))
        {
            return (Color.FromArgb(230, 126, 34), "MR");
        }
        if (metin.Contains("ilaç") || metin.Contains("ilac"))
        {
            return (Color.FromArgb(211, 84, 0), "İL");
        }
        if (metin.Contains("kullan"))
        {
            return (Color.FromArgb(52, 73, 94), "KL");
        }
        if (metin.Contains("log"))
        {
            return (Color.FromArgb(127, 140, 141), "LG");
        }
        if (metin.Contains("reçete") || metin.Contains("recete") || metin.Contains("qr"))
        {
            return (Color.FromArgb(46, 134, 193), "QR");
        }
        if (metin.Contains("oturum") || metin.Contains("çıkış") || metin.Contains("cikis"))
        {
            return (Color.FromArgb(192, 57, 43), "ÇK");
        }

        string kisaltma = string.IsNullOrWhiteSpace(caption) ? "AK" : caption.Trim()[..Math.Min(2, caption.Trim().Length)].ToUpperInvariant();
        return (Color.FromArgb(26, 82, 118), kisaltma);
    }

    private static GraphicsPath YuvarlakDikdortgen(Rectangle rect, int yaricap)
    {
        var path = new GraphicsPath();
        int cap = yaricap * 2;
        path.AddArc(rect.X, rect.Y, cap, cap, 180, 90);
        path.AddArc(rect.Right - cap, rect.Y, cap, cap, 270, 90);
        path.AddArc(rect.Right - cap, rect.Bottom - cap, cap, cap, 0, 90);
        path.AddArc(rect.X, rect.Bottom - cap, cap, cap, 90, 90);
        path.CloseFigure();
        return path;
    }
}

