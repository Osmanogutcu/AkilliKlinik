using AkilliKlinik.Entities;
using AkilliKlinik.Services;

namespace AkilliKlinik.Forms;

public class FrmDashboard : Form
{
    private readonly HastaService _hastaService = new();
    private readonly DoktorService _doktorService = new();
    private readonly RandevuService _randevuService = new();

    private Label lblToplamHasta = null!;
    private Label lblToplamDoktor = null!;
    private Label lblBugunkuRandevu = null!;
    private Label lblBekleyenRandevu = null!;
    private DataGridView dgvBugunkuRandevular = null!;

    public FrmDashboard()
    {
        InitializeLayout();
        VerileriYukle();
    }

    private void InitializeLayout()
    {
        BackColor = Color.FromArgb(242, 245, 249);
        Font = new Font("Segoe UI", 10F);

        var pnlKartlar = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 120,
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
        lblBekleyenRandevu = KartOlustur(pnlKartlar, 3, "Bekleyen Randevular", Color.FromArgb(230, 126, 34));

        var pnlAlt = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(8, 12, 8, 8)
        };

        var pnlBaslik = new Panel
        {
            Dock = DockStyle.Top,
            Height = 40
        };

        var lblListeBaslik = new Label
        {
            Text = $"Bugünkü Randevular ({DateTime.Today:dd.MM.yyyy})",
            Dock = DockStyle.Left,
            Width = 350,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(44, 62, 80),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var btnYenile = new Button
        {
            Text = "Yenile",
            Dock = DockStyle.Right,
            Width = 100,
            BackColor = Color.FromArgb(26, 82, 118),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnYenile.Click += (_, _) => VerileriYukle();

        pnlBaslik.Controls.Add(btnYenile);
        pnlBaslik.Controls.Add(lblListeBaslik);

        dgvBugunkuRandevular = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        pnlAlt.Controls.Add(dgvBugunkuRandevular);
        pnlAlt.Controls.Add(pnlBaslik);

        Controls.Add(pnlAlt);
        Controls.Add(pnlKartlar);
    }

    private Label KartOlustur(TableLayoutPanel parent, int kolon, string baslik, Color renk)
    {
        var kart = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(6),
            BackColor = renk,
            Padding = new Padding(12)
        };

        var lblBaslik = new Label
        {
            Text = baslik,
            Dock = DockStyle.Top,
            Height = 28,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular)
        };

        var lblDeger = new Label
        {
            Text = "0",
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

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
                ? AuthService.AktifKullanici.DoktorId
                : null;

            var bugunkuRandevular = _randevuService.RandevulariFiltrele(doktorFiltre, DateTime.Today);
            var bekleyenler = bugunkuRandevular.Where(r => r.Durum == RandevuDurumu.Bekliyor).ToList();

            lblToplamHasta.Text = hastalar.Count.ToString();
            lblToplamDoktor.Text = doktorlar.Count.ToString();
            lblBugunkuRandevu.Text = bugunkuRandevular.Count.ToString();
            lblBekleyenRandevu.Text = bekleyenler.Count.ToString();

            dgvBugunkuRandevular.DataSource = bugunkuRandevular.Select(r => new
            {
                r.Id,
                Saat = r.RandevuTarihi.ToString("HH:mm"),
                Hasta = r.Hasta?.TamAd ?? string.Empty,
                Doktor = r.Doktor != null ? $"{r.Doktor.Unvan} {r.Doktor.TamAd}" : string.Empty,
                Brans = r.Doktor?.Brans ?? string.Empty,
                r.Sikayet,
                Durum = r.Durum.ToString()
            }).ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dashboard verileri yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

