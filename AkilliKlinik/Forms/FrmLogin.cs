using AkilliKlinik.Services;

namespace AkilliKlinik.Forms;

public class FrmLogin : Form
{
    private readonly AuthService _authService = new();
    private TextBox txtKullaniciAdi = null!;
    private TextBox txtSifre = null!;
    private Button btnGiris = null!;
    private Button btnIptal = null!;
    private Label lblDurum = null!;

    public FrmLogin()
    {
        InitializeLayout();
    }

    private void InitializeLayout()
    {
        Text = "Akıllı Klinik - Kullanıcı Girişi";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(400, 290);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10F);

        var lblBaslik = new Label
        {
            Text = "Akıllı Klinik & Randevu Asistanı",
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            ForeColor = Color.FromArgb(26, 82, 118),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 20),
            Size = new Size(360, 35)
        };

        var lblKullanici = new Label
        {
            Text = "Kullanıcı Adı:",
            Location = new Point(40, 75),
            Size = new Size(110, 25)
        };

        txtKullaniciAdi = new TextBox
        {
            Location = new Point(155, 72),
            Size = new Size(200, 28)
        };

        var lblSifre = new Label
        {
            Text = "Şifre:",
            Location = new Point(40, 120),
            Size = new Size(110, 25)
        };

        txtSifre = new TextBox
        {
            Location = new Point(155, 117),
            Size = new Size(200, 28),
            UseSystemPasswordChar = true
        };

        lblDurum = new Label
        {
            Text = string.Empty,
            ForeColor = Color.Firebrick,
            Location = new Point(40, 158),
            Size = new Size(315, 36),
            TextAlign = ContentAlignment.MiddleCenter
        };

        btnGiris = new Button
        {
            Text = "Giriş Yap",
            Location = new Point(155, 208),
            Size = new Size(95, 36),
            BackColor = Color.FromArgb(26, 82, 118),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnGiris.Click += BtnGiris_Click;

        btnIptal = new Button
        {
            Text = "Çıkış",
            Location = new Point(260, 208),
            Size = new Size(95, 36),
            BackColor = Color.FromArgb(149, 165, 166),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnIptal.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        Controls.AddRange(new Control[]
        {
            lblBaslik,
            lblKullanici,
            txtKullaniciAdi,
            lblSifre,
            txtSifre,
            lblDurum,
            btnGiris,
            btnIptal
        });

        AcceptButton = btnGiris;
        CancelButton = btnIptal;
    }

    private void BtnGiris_Click(object? sender, EventArgs e)
    {
        lblDurum.Text = string.Empty;
        var sonuc = _authService.GirisYap(txtKullaniciAdi.Text, txtSifre.Text);

        if (!sonuc.Basarili)
        {
            lblDurum.Text = sonuc.Mesaj;
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}

