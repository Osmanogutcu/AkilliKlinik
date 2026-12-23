using AkilliKlinik.Entities;
using AkilliKlinik.Services;
using DevExpress.XtraEditors;

namespace AkilliKlinik.Forms;

public class FrmAnaEkran : Form
{
    private Panel pnlSolMenu = null!;
    private Panel pnlUstBar = null!;
    private Panel pnlIcerik = null!;
    private Label lblKullaniciBilgi = null!;
    private Label lblAktifSayfa = null!;
    private Button btnDashboard = null!;
    private Button btnHastalar = null!;
    private Button btnRandevular = null!;
    private Button btnMuayeneRecete = null!;
    private Button btnKullanicilar = null!;
    private Button btnCikis = null!;
    private Form? _aktifForm;

    public bool OturumKapatildi { get; private set; }

    public FrmAnaEkran()
    {
        InitializeLayout();
        YetkileriUygula();
        FormAc(new FrmDashboard(), "Klinik Özet Paneli");
    }

    private void InitializeLayout()
    {
        Text = "Akıllı Klinik & Randevu / Reçete Asistanı";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1100, 700);
        Font = new Font("Segoe UI", 10F);

        pnlSolMenu = new Panel
        {
            Dock = DockStyle.Left,
            Width = 220,
            BackColor = Color.FromArgb(26, 82, 118)
        };

        var lblLogo = new Label
        {
            Text = "AKILLI KLİNİK",
            Dock = DockStyle.Top,
            Height = 65,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };

        btnDashboard = MenuButonuOlustur("Dashboard");
        btnDashboard.Click += (_, _) => FormAc(new FrmDashboard(), "Klinik Özet Paneli");

        btnHastalar = MenuButonuOlustur("Hasta Yönetimi");
        btnHastalar.Click += (_, _) => FormAc(new FrmHastalar(), "Hasta Yönetimi");

        btnRandevular = MenuButonuOlustur("Randevu İşlemleri");
        btnRandevular.Click += (_, _) => FormAc(new FrmRandevular(), "Randevu İşlemleri");

        btnMuayeneRecete = MenuButonuOlustur("Muayene & Reçete");
        btnMuayeneRecete.Click += (_, _) => FormAc(new FrmMuayeneRecete(), "Muayene & Reçete");

        btnKullanicilar = MenuButonuOlustur("Kullanıcı Yönetimi");
        btnKullanicilar.Click += (_, _) => FormAc(new FrmKullanicilar(), "Kullanıcı Yönetimi");

        btnCikis = new Button
        {
            Text = "Oturumu Kapat",
            Dock = DockStyle.Bottom,
            Height = 48,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(192, 57, 43),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnCikis.FlatAppearance.BorderSize = 0;
        btnCikis.Click += (_, _) =>
        {
            AuthService.CikisYap();
            OturumKapatildi = true;
            Close();
        };

        pnlSolMenu.Controls.Add(btnKullanicilar);
        pnlSolMenu.Controls.Add(btnMuayeneRecete);
        pnlSolMenu.Controls.Add(btnRandevular);
        pnlSolMenu.Controls.Add(btnHastalar);
        pnlSolMenu.Controls.Add(btnDashboard);
        pnlSolMenu.Controls.Add(lblLogo);
        pnlSolMenu.Controls.Add(btnCikis);

        pnlUstBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.White,
            Padding = new Padding(16, 0, 16, 0)
        };

        lblAktifSayfa = new Label
        {
            Text = "Klinik Özet Paneli",
            Dock = DockStyle.Left,
            Width = 350,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.FromArgb(44, 62, 80),
            TextAlign = ContentAlignment.MiddleLeft
        };

        lblKullaniciBilgi = new Label
        {
            Dock = DockStyle.Right,
            Width = 420,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(52, 73, 94),
            TextAlign = ContentAlignment.MiddleRight
        };

        pnlUstBar.Controls.Add(lblKullaniciBilgi);
        pnlUstBar.Controls.Add(lblAktifSayfa);

        pnlIcerik = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(242, 245, 249),
            Padding = new Padding(12)
        };

        Controls.Add(pnlIcerik);
        Controls.Add(pnlUstBar);
        Controls.Add(pnlSolMenu);
    }

    private Button MenuButonuOlustur(string metin)
    {
        var btn = new Button
        {
            Text = $"  {metin}",
            Dock = DockStyle.Top,
            Height = 48,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(26, 82, 118),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 10.5F),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 113, 163);
        return btn;
    }

    private void YetkileriUygula()
    {
        var kullanici = AuthService.AktifKullanici;
        if (kullanici == null)
        {
            return;
        }

        string doktorBilgi = kullanici.Doktor != null ? $" ({kullanici.Doktor.Unvan} {kullanici.Doktor.TamAd})" : string.Empty;
        lblKullaniciBilgi.Text = $"Kullanıcı: {kullanici.KullaniciAdi} | Rol: {kullanici.Rol}{doktorBilgi}";

        switch (kullanici.Rol)
        {
            case KullaniciRolu.Admin:
                btnDashboard.Visible = true;
                btnHastalar.Visible = true;
                btnRandevular.Visible = true;
                btnMuayeneRecete.Visible = true;
                btnKullanicilar.Visible = true;
                break;

            case KullaniciRolu.Sekreter:
                btnDashboard.Visible = true;
                btnHastalar.Visible = true;
                btnRandevular.Visible = true;
                btnMuayeneRecete.Visible = false;
                btnKullanicilar.Visible = false;
                break;

            case KullaniciRolu.Doktor:
                btnDashboard.Visible = true;
                btnHastalar.Visible = false;
                btnRandevular.Visible = true;
                btnMuayeneRecete.Visible = true;
                btnKullanicilar.Visible = false;
                break;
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
            lblAktifSayfa.Text = baslik;
            altForm.Show();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Ekran açılırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

