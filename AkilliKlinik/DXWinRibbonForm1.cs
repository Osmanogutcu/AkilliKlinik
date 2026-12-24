using AkilliKlinik.Entities;
using AkilliKlinik.Forms;
using AkilliKlinik.Interfaces;
using AkilliKlinik.Reports;
using AkilliKlinik.Services;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;

namespace AkilliKlinik;

public partial class DXWinRibbonForm1 : RibbonForm
{
    private readonly IRaporVeriService _raporVeriService = new RaporVeriService();

    private PanelControl pnlIcerik = null!;
    private RibbonStatusBar ribbonStatusBar = null!;
    private BarStaticItem lblKullaniciDurum = null!;
    private BarStaticItem lblSayfaDurum = null!;

    private RibbonPageGroup grpYonetim = null!;

    private BarButtonItem btnDashboard = null!;
    private BarButtonItem btnHastalar = null!;
    private BarButtonItem btnDoktorlar = null!;
    private BarButtonItem btnRandevular = null!;
    private BarButtonItem btnMuayeneRecete = null!;
    private BarButtonItem btnIlaclar = null!;
    private BarButtonItem btnKullanicilar = null!;
    private BarButtonItem btnIslemLoglari = null!;
    private BarButtonItem btnOrnekRecete = null!;
    private BarButtonItem btnCikis = null!;

    private Form? _aktifForm;

    public bool OturumKapatildi { get; private set; }

    public DXWinRibbonForm1()
    {
        InitializeComponent();
        RibbonOlustur();
        YetkileriUygula();
        RibbonUiHelper.Hazirla(ribbonControl1);
        FormAc(new FrmDashboard(), "Klinik Özet Paneli & Grafikler");
    }

    private void RibbonOlustur()
    {
        Text = "Akıllı Klinik & Randevu / Reçete Asistanı";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1150, 720);

        ribbonControl1.Pages.Clear();
        ribbonControl1.Items.Clear();
        ribbonControl1.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;

        var pageKlinik = new RibbonPage("Klinik Yönetimi");
        var grpGenel = new RibbonPageGroup("Genel");
        var grpModuller = new RibbonPageGroup("Klinik Modülleri");
        grpYonetim = new RibbonPageGroup("Yönetim && Rapor");
        var grpOturum = new RibbonPageGroup("Oturum");

        btnDashboard = ButonOlustur("Dashboard && Grafikler");
        btnDashboard.ItemClick += (_, _) => FormAc(new FrmDashboard(), "Klinik Özet Paneli & Grafikler");

        btnHastalar = ButonOlustur("Hasta Yönetimi");
        btnHastalar.ItemClick += (_, _) => FormAc(new FrmHastalar(), "Hasta Yönetimi");

        btnDoktorlar = ButonOlustur("Doktor Yönetimi");
        btnDoktorlar.ItemClick += (_, _) => FormAc(new FrmDoktorlar(), "Doktor Yönetimi");

        btnRandevular = ButonOlustur("Randevu İşlemleri");
        btnRandevular.ItemClick += (_, _) => FormAc(new FrmRandevular(), "Randevu İşlemleri");

        btnMuayeneRecete = ButonOlustur("Muayene && Reçete");
        btnMuayeneRecete.ItemClick += (_, _) => FormAc(new FrmMuayeneRecete(), "Muayene & Reçete");

        btnIlaclar = ButonOlustur("İlaç Tanımları");
        btnIlaclar.ItemClick += (_, _) => FormAc(new FrmIlaclar(), "İlaç & Etken Madde Tanımları");

        btnKullanicilar = ButonOlustur("Kullanıcı Yönetimi");
        btnKullanicilar.ItemClick += (_, _) => FormAc(new FrmKullanicilar(), "Kullanıcı Yönetimi");

        btnIslemLoglari = ButonOlustur("İşlem Logları");
        btnIslemLoglari.ItemClick += (_, _) => FormAc(new FrmIslemLoglari(), "İşlem Denetim İzleri");

        btnOrnekRecete = ButonOlustur("Örnek Reçete (QR)");
        btnOrnekRecete.ItemClick += BtnOrnekRecete_ItemClick;

        btnCikis = ButonOlustur("Oturumu Kapat");
        btnCikis.ItemClick += (_, _) =>
        {
            AuthService.CikisYap();
            OturumKapatildi = true;
            Close();
        };

        lblKullaniciDurum = new BarStaticItem { Caption = "Kullanıcı: -" };
        lblSayfaDurum = new BarStaticItem { Caption = "Aktif Ekran: Dashboard" };

        ribbonControl1.Items.AddRange(new BarItem[]
        {
            btnDashboard, btnHastalar, btnDoktorlar, btnRandevular, btnMuayeneRecete, btnIlaclar,
            btnKullanicilar, btnIslemLoglari, btnOrnekRecete, btnCikis,
            lblKullaniciDurum, lblSayfaDurum
        });

        grpGenel.ItemLinks.Add(btnDashboard);
        grpModuller.ItemLinks.Add(btnHastalar);
        grpModuller.ItemLinks.Add(btnDoktorlar);
        grpModuller.ItemLinks.Add(btnRandevular);
        grpModuller.ItemLinks.Add(btnMuayeneRecete);
        grpModuller.ItemLinks.Add(btnIlaclar);
        grpYonetim.ItemLinks.Add(btnKullanicilar);
        grpYonetim.ItemLinks.Add(btnIslemLoglari);
        grpYonetim.ItemLinks.Add(btnOrnekRecete);
        grpOturum.ItemLinks.Add(btnCikis);

        pageKlinik.Groups.AddRange(new[] { grpGenel, grpModuller, grpYonetim, grpOturum });
        ribbonControl1.Pages.Add(pageKlinik);

        ribbonStatusBar = new RibbonStatusBar
        {
            Ribbon = ribbonControl1,
            Dock = DockStyle.Bottom
        };
        ribbonStatusBar.ItemLinks.Add(lblKullaniciDurum);
        ribbonStatusBar.ItemLinks.Add(lblSayfaDurum);
        StatusBar = ribbonStatusBar;

        pnlIcerik = new PanelControl
        {
            Dock = DockStyle.Fill,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
            Padding = new Padding(6)
        };

        Controls.Add(pnlIcerik);
        Controls.Add(ribbonStatusBar);
        Controls.SetChildIndex(pnlIcerik, 0);
    }

    private BarButtonItem ButonOlustur(string baslik)
    {
        return new BarButtonItem
        {
            Caption = baslik,
            RibbonStyle = RibbonItemStyles.Large
        };
    }

    private void YetkileriUygula()
    {
        var kullanici = AuthService.AktifKullanici;
        if (kullanici == null)
        {
            return;
        }

        string doktorBilgi = kullanici.Doktor != null ? $" ({kullanici.Doktor.Unvan} {kullanici.Doktor.TamAd})" : string.Empty;
        string sifreUyari = AuthService.VarsayilanSifreUyarisi ? "  |  ⚠ Varsayılan şifre kullanılıyor" : string.Empty;
        lblKullaniciDurum.Caption = $"Aktif Kullanıcı: {kullanici.KullaniciAdi} | Rol: {kullanici.Rol}{doktorBilgi}{sifreUyari}";

        switch (kullanici.Rol)
        {
            case KullaniciRolu.Admin:
                grpYonetim.Text = "Yönetim && Rapor";
                btnDashboard.Visibility = BarItemVisibility.Always;
                btnHastalar.Visibility = BarItemVisibility.Always;
                btnDoktorlar.Visibility = BarItemVisibility.Always;
                btnRandevular.Visibility = BarItemVisibility.Always;
                btnMuayeneRecete.Visibility = BarItemVisibility.Always;
                btnIlaclar.Visibility = BarItemVisibility.Always;
                btnKullanicilar.Visibility = BarItemVisibility.Always;
                btnIslemLoglari.Visibility = BarItemVisibility.Always;
                btnOrnekRecete.Visibility = BarItemVisibility.Always;
                break;

            case KullaniciRolu.Sekreter:
                btnDashboard.Visibility = BarItemVisibility.Always;
                btnHastalar.Visibility = BarItemVisibility.Always;
                btnDoktorlar.Visibility = BarItemVisibility.Always;
                btnRandevular.Visibility = BarItemVisibility.Always;
                btnMuayeneRecete.Visibility = BarItemVisibility.Never;
                btnIlaclar.Visibility = BarItemVisibility.Never;
                btnKullanicilar.Visibility = BarItemVisibility.Never;
                btnIslemLoglari.Visibility = BarItemVisibility.Never;
                btnOrnekRecete.Visibility = BarItemVisibility.Never;
                break;

            case KullaniciRolu.Doktor:
                grpYonetim.Text = "Rapor";
                btnDashboard.Visibility = BarItemVisibility.Always;
                btnHastalar.Visibility = BarItemVisibility.Never;
                btnDoktorlar.Visibility = BarItemVisibility.Never;
                btnRandevular.Visibility = BarItemVisibility.Always;
                btnMuayeneRecete.Visibility = BarItemVisibility.Always;
                btnIlaclar.Visibility = BarItemVisibility.Always;
                btnKullanicilar.Visibility = BarItemVisibility.Never;
                btnIslemLoglari.Visibility = BarItemVisibility.Never;
                btnOrnekRecete.Visibility = BarItemVisibility.Always;
                break;
        }
    }

    private void BtnOrnekRecete_ItemClick(object sender, ItemClickEventArgs e)
    {
        try
        {
            var raporVeri = _raporVeriService.ReceteKoduIleRaporGetir("RCT-20261220-DEMO01");
            if (raporVeri == null)
            {
                XtraMessageBox.Show("Örnek reçete kaydı bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var rapor = new ReceteReport(raporVeri);
            using var printTool = new ReportPrintTool(rapor);
            printTool.ShowPreviewDialog();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Reçete önizleme açılırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FormAc(Form altForm, string baslik)
    {
        try
        {
            if (_aktifForm != null)
            {
                _aktifForm.Close();
                _aktifForm.Dispose();
            }

            _aktifForm = altForm;
            altForm.TopLevel = false;
            altForm.FormBorderStyle = FormBorderStyle.None;
            altForm.Dock = DockStyle.Fill;

            pnlIcerik.Controls.Clear();
            pnlIcerik.Controls.Add(altForm);
            lblSayfaDurum.Caption = $"Aktif Ekran: {baslik}";
            altForm.Show();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Ekran açılırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (AuthService.AktifKullanici != null)
        {
            AuthService.CikisYap();
        }

        base.OnFormClosed(e);
    }
}