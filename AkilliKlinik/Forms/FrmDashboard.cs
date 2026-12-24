using AkilliKlinik.Entities;
using AkilliKlinik.Interfaces;
using AkilliKlinik.Services;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliKlinik.Forms;

public class FrmDashboard : XtraForm
{
    private readonly HastaService _hastaService = new();
    private readonly DoktorService _doktorService = new();
    private readonly RandevuService _randevuService = new();
    private readonly IRaporVeriService _raporVeriService = new RaporVeriService();

    private LabelControl lblToplamHasta = null!;
    private LabelControl lblToplamDoktor = null!;
    private LabelControl lblBugunkuRandevu = null!;
    private LabelControl lblBekleyenRandevu = null!;
    private ChartControl chartBransRandevu = null!;
    private ChartControl chartSikIlaclar = null!;
    private GridControl gridBugunkuRandevular = null!;
    private GridView viewBugunkuRandevular = null!;

    public FrmDashboard()
    {
        InitializeLayout();
        VerileriYukle();
    }

    private void InitializeLayout()
    {
        Text = "Klinik Özet Paneli";

        var pnlKartlar = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 105,
            ColumnCount = 4,
            RowCount = 1,
            Padding = new Padding(4)
        };
        for (int i = 0; i < 4; i++)
        {
            pnlKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        }

        lblToplamHasta = KartOlustur(pnlKartlar, 0, "Toplam Hasta", Color.FromArgb(41, 128, 185));
        lblToplamDoktor = KartOlustur(pnlKartlar, 1, "Toplam Doktor", Color.FromArgb(39, 174, 96));
        lblBugunkuRandevu = KartOlustur(pnlKartlar, 2, "Bugünkü Randevular", Color.FromArgb(142, 68, 173));
        lblBekleyenRandevu = KartOlustur(pnlKartlar, 3, "Aktif Bekleyen / Muayenede", Color.FromArgb(230, 126, 34));

        var pnlGrafikler = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 260,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(4)
        };
        pnlGrafikler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlGrafikler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

        chartBransRandevu = new ChartControl { Dock = DockStyle.Fill, Margin = new Padding(6) };
        chartBransRandevu.Titles.Add(new ChartTitle { Text = "Branş Bazlı Randevu Sayıları" });

        chartSikIlaclar = new ChartControl { Dock = DockStyle.Fill, Margin = new Padding(6) };
        chartSikIlaclar.Titles.Add(new ChartTitle { Text = "En Sık Yazılan İlaçlar" });

        pnlGrafikler.Controls.Add(chartBransRandevu, 0, 0);
        pnlGrafikler.Controls.Add(chartSikIlaclar, 1, 0);

        var pnlAlt = new PanelControl
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(8)
        };

        var pnlBaslik = new Panel
        {
            Dock = DockStyle.Top,
            Height = 38
        };

        var lblListeBaslik = new LabelControl
        {
            Text = $"Bugünkü Randevular ({DateTime.Today:dd.MM.yyyy})",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        lblListeBaslik.Appearance.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblListeBaslik.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblListeBaslik.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;

        var btnYenile = new SimpleButton
        {
            Text = "Yenile",
            Dock = DockStyle.Right,
            Width = 100
        };
        btnYenile.Click += (_, _) => VerileriYukle();

        var btnKisiOzeti = new SimpleButton
        {
            Text = "Klinik Kişi Özeti",
            Dock = DockStyle.Right,
            Width = 145
        };
        btnKisiOzeti.Click += BtnKisiOzeti_Click;

        pnlBaslik.Controls.Add(lblListeBaslik);
        pnlBaslik.Controls.Add(btnKisiOzeti);
        pnlBaslik.Controls.Add(btnYenile);

        gridBugunkuRandevular = new GridControl { Dock = DockStyle.Fill };
        viewBugunkuRandevular = new GridView(gridBugunkuRandevular);
        gridBugunkuRandevular.MainView = viewBugunkuRandevular;
        viewBugunkuRandevular.OptionsBehavior.Editable = false;
        viewBugunkuRandevular.OptionsFind.AlwaysVisible = true;
        viewBugunkuRandevular.OptionsView.ShowAutoFilterRow = true;
        viewBugunkuRandevular.OptionsView.ShowGroupPanel = true;
        viewBugunkuRandevular.OptionsView.ColumnAutoWidth = true;

        pnlAlt.Controls.Add(gridBugunkuRandevular);
        pnlAlt.Controls.Add(pnlBaslik);

        Controls.Add(pnlAlt);
        Controls.Add(pnlGrafikler);
        Controls.Add(pnlKartlar);
    }

    private LabelControl KartOlustur(TableLayoutPanel parent, int kolon, string baslik, Color renk)
    {
        var kart = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(6),
            BackColor = renk,
            Padding = new Padding(12)
        };

        var lblBaslik = new LabelControl
        {
            Text = baslik,
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.None,
            Height = 24
        };
        lblBaslik.Appearance.ForeColor = Color.White;
        lblBaslik.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

        var lblDeger = new LabelControl
        {
            Text = "0",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        lblDeger.Appearance.ForeColor = Color.White;
        lblDeger.Appearance.Font = new Font("Segoe UI", 22F, FontStyle.Bold);

        kart.Controls.Add(lblDeger);
        kart.Controls.Add(lblBaslik);
        parent.Controls.Add(kart, kolon, 0);
        return lblDeger;
    }

    private void VerileriYukle()
    {
        try
        {
            var hastalar = _hastaService.TumHastalariGetir();
            var doktorlar = _doktorService.TumDoktorlariGetir();
            int? doktorFiltre = AuthService.AktifKullanici?.Rol == KullaniciRolu.Doktor
                ? (AuthService.AktifKullanici.DoktorId ?? -1)
                : null;

            var tumRandevular = _randevuService.RandevulariFiltrele(doktorFiltre);
            var bugunkuRandevular = tumRandevular.Where(r => r.RandevuTarihi.Date == DateTime.Today).ToList();
            var bekleyenler = tumRandevular
                .Where(r => r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Muayenede)
                .ToList();

            lblToplamHasta.Text = hastalar.Count.ToString();
            lblToplamDoktor.Text = doktorlar.Count.ToString();
            lblBugunkuRandevu.Text = bugunkuRandevular.Count(r => r.Durum != RandevuDurumu.IptalEdildi).ToString();
            lblBekleyenRandevu.Text = bekleyenler.Count.ToString();

            gridBugunkuRandevular.DataSource = bugunkuRandevular.Select(r => new
            {
                r.Id,
                Saat = r.RandevuTarihi,
                Hasta = r.Hasta?.TamAd ?? string.Empty,
                Doktor = r.Doktor != null ? $"{r.Doktor.Unvan} {r.Doktor.TamAd}" : string.Empty,
                Brans = r.Doktor?.Brans ?? string.Empty,
                r.Sikayet,
                Durum = RandevuService.DurumMetni(r.Durum)
            }).ToList();

            GridUiHelper.GorunumuDuzenle(viewBugunkuRandevular);
            GrafikleriYukle(doktorFiltre);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Dashboard verileri yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void GrafikleriYukle(int? doktorFiltre)
    {
        var bransVerileri = _raporVeriService.BransBazliRandevuSayilariGetir(doktorId: doktorFiltre);
        chartBransRandevu.Series.Clear();
        var sToplam = new Series("Toplam Randevu", ViewType.Bar)
        {
            LabelsVisibility = DevExpress.Utils.DefaultBoolean.True
        };
        var sTamamlanan = new Series("Tamamlanan", ViewType.Bar)
        {
            LabelsVisibility = DevExpress.Utils.DefaultBoolean.True
        };
        foreach (var item in bransVerileri)
        {
            sToplam.Points.Add(new SeriesPoint(item.Brans, item.ToplamRandevu));
            sTamamlanan.Points.Add(new SeriesPoint(item.Brans, item.TamamlananRandevu));
        }
        chartBransRandevu.Series.Add(sToplam);
        chartBransRandevu.Series.Add(sTamamlanan);

        var ilacVerileri = _raporVeriService.EnSikYazilanIlaclariGetir(10, doktorFiltre);
        chartSikIlaclar.Series.Clear();
        var sIlac = new Series("Yazılma Sayısı", ViewType.Bar)
        {
            LabelsVisibility = DevExpress.Utils.DefaultBoolean.True
        };
        foreach (var item in ilacVerileri)
        {
            sIlac.Points.Add(new SeriesPoint(item.IlacAdi, item.YazilmaSayisi));
        }
        chartSikIlaclar.Series.Add(sIlac);
    }

    private void BtnKisiOzeti_Click(object? sender, EventArgs e)
    {
        try
        {
            IEnumerable<Kisi> kisiler = _doktorService.TumDoktorlariGetir()
                .Cast<Kisi>()
                .Concat(_hastaService.TumHastalariGetir());

            string liste = string.Join(Environment.NewLine, kisiler.Select(k => "• " + k.RolBilgisiGetir()));

            if (string.IsNullOrWhiteSpace(liste))
            {
                liste = "Sistemde kayıtlı doktor veya hasta bulunmamaktadır.";
            }

            XtraMessageBox.Show(liste, "Klinik Kişi Özeti (Polimorfizm - RolBilgisiGetir)", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Kişi özeti hazırlanırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
