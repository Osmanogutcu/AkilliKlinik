using System.Drawing;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.BarCode;
using DevExpress.XtraReports.UI;

namespace AkilliKlinik.Reports;

public partial class ReceteReport : XtraReport
{
    public ReceteReport()
    {
        InitializeComponent();
    }

    public ReceteReport(ReceteRaporDto raporVeri)
    {
        InitializeComponent();
        VeriBagla(raporVeri);
    }

    public void VeriBagla(ReceteRaporDto veri)
    {
        Bands.Clear();
        PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4;
        Margins = new System.Drawing.Printing.Margins(50, 50, 40, 40);

        var topMargin = new TopMarginBand { HeightF = 30 };
        var bottomMargin = new BottomMarginBand { HeightF = 30 };
        var reportHeader = new ReportHeaderBand { HeightF = 245 };
        var pageHeader = new PageHeaderBand { HeightF = 32 };
        var detail = new DetailBand { HeightF = 28 };
        var reportFooter = new ReportFooterBand { HeightF = 95 };

        var lblBaslik = new XRLabel
        {
            Text = "AKILLI KLİNİK — E-REÇETE",
            BoundsF = new RectangleF(0, 0, 540, 34),
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(26, 82, 118)
        };

        var lblTarih = new XRLabel
        {
            Text = $"Tarih: {veri.OlusturmaTarihi:dd.MM.yyyy HH:mm}   |   Reçete Kodu: {veri.ReceteKodu}",
            BoundsF = new RectangleF(0, 38, 540, 22),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(52, 73, 94)
        };

        var qrKod = new XRBarCode
        {
            Text = veri.ReceteKodu,
            BoundsF = new RectangleF(580, 0, 140, 140),
            Symbology = new QRCodeGenerator
            {
                CompactionMode = QRCodeCompactionMode.AlphaNumeric,
                ErrorCorrectionLevel = QRCodeErrorCorrectionLevel.M
            },
            AutoModule = true,
            ShowText = true,
            Alignment = TextAlignment.MiddleCenter
        };

        var lblHasta = new XRLabel
        {
            Text = $"Hasta: {veri.HastaAdSoyad}   |   TC Kimlik: {veri.HastaTcKimlik}   |   Kan Grubu: {veri.HastaKanGrubu}",
            BoundsF = new RectangleF(0, 72, 560, 22),
            Font = new Font("Segoe UI", 10F, FontStyle.Regular)
        };

        var lblAlerji = new XRLabel
        {
            Text = $"Alerjiler: {veri.HastaAlerjiler}",
            BoundsF = new RectangleF(0, 96, 560, 22),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.Firebrick
        };

        var lblDoktor = new XRLabel
        {
            Text = $"Hekim: {veri.DoktorUnvan} {veri.DoktorAdSoyad}   |   Branş: {veri.DoktorBrans}",
            BoundsF = new RectangleF(0, 124, 560, 22),
            Font = new Font("Segoe UI", 10F, FontStyle.Regular)
        };

        var lblTani = new XRLabel
        {
            Text = $"Tanı Kodu: {veri.TaniKodu}   |   Teşhis: {veri.Teshis}",
            BoundsF = new RectangleF(0, 152, 720, 24),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };

        var lblNot = new XRLabel
        {
            Text = string.IsNullOrWhiteSpace(veri.DoktorNotu) ? "Doktor Notu: -" : $"Doktor Notu: {veri.DoktorNotu}",
            BoundsF = new RectangleF(0, 180, 720, 40),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            Multiline = true
        };

        var cizgi = new XRLine
        {
            BoundsF = new RectangleF(0, 228, 720, 6),
            ForeColor = Color.FromArgb(26, 82, 118)
        };

        reportHeader.Controls.AddRange(new XRControl[]
        {
            lblBaslik, lblTarih, qrKod, lblHasta, lblAlerji, lblDoktor, lblTani, lblNot, cizgi
        });

        var headerTable = new XRTable
        {
            BoundsF = new RectangleF(0, 0, 720, 30),
            BackColor = Color.FromArgb(26, 82, 118),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Borders = BorderSide.All
        };
        var headerRow = new XRTableRow();
        headerRow.Cells.Add(HucreOlustur("İlaç Adı", 180));
        headerRow.Cells.Add(HucreOlustur("Etken Madde", 150));
        headerRow.Cells.Add(HucreOlustur("Barkod", 110));
        headerRow.Cells.Add(HucreOlustur("Doz", 70));
        headerRow.Cells.Add(HucreOlustur("Kullanım", 110));
        headerRow.Cells.Add(HucreOlustur("Adet", 50));
        headerRow.Cells.Add(HucreOlustur("Gün", 50));
        headerTable.Rows.Add(headerRow);
        pageHeader.Controls.Add(headerTable);

        var detailTable = new XRTable
        {
            BoundsF = new RectangleF(0, 0, 720, 28),
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            Borders = BorderSide.Left | BorderSide.Right | BorderSide.Bottom
        };
        var detailRow = new XRTableRow();
        detailRow.Cells.Add(BagliHucreOlustur("IlacAdi", 180));
        detailRow.Cells.Add(BagliHucreOlustur("EtkenMadde", 150));
        detailRow.Cells.Add(BagliHucreOlustur("Barkod", 110));
        detailRow.Cells.Add(BagliHucreOlustur("Doz", 70));
        detailRow.Cells.Add(BagliHucreOlustur("KullanimSekli", 110));
        detailRow.Cells.Add(BagliHucreOlustur("Adet", 50));
        detailRow.Cells.Add(BagliHucreOlustur("SureGun", 50));
        detailTable.Rows.Add(detailRow);
        detail.Controls.Add(detailTable);

        var lblAciklama = new XRLabel
        {
            Text = string.IsNullOrWhiteSpace(veri.ReceteAciklama) ? "Reçete Açıklaması: -" : $"Reçete Açıklaması: {veri.ReceteAciklama}",
            BoundsF = new RectangleF(0, 14, 480, 45),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            Multiline = true
        };

        var lblImza = new XRLabel
        {
            Text = $"Hekim İmza / Kaşe\n{veri.DoktorUnvan} {veri.DoktorAdSoyad}",
            BoundsF = new RectangleF(500, 14, 220, 55),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Multiline = true,
            TextAlignment = TextAlignment.TopCenter
        };

        reportFooter.Controls.AddRange(new XRControl[] { lblAciklama, lblImza });

        Bands.AddRange(new Band[] { topMargin, reportHeader, pageHeader, detail, reportFooter, bottomMargin });
        DataSource = veri.Ilaclar;
    }

    private XRTableCell HucreOlustur(string metin, float genislik)
    {
        return new XRTableCell
        {
            Text = metin,
            WidthF = genislik,
            Padding = new PaddingInfo(4, 4, 2, 2),
            TextAlignment = TextAlignment.MiddleLeft
        };
    }

    private XRTableCell BagliHucreOlustur(string alanAdi, float genislik)
    {
        var hucre = new XRTableCell
        {
            WidthF = genislik,
            Padding = new PaddingInfo(4, 4, 2, 2),
            TextAlignment = TextAlignment.MiddleLeft
        };
        hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{alanAdi}]"));
        return hucre;
    }
}
