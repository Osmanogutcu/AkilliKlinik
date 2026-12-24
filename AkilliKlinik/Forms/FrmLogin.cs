using AkilliKlinik.Services;
using DevExpress.XtraEditors;

namespace AkilliKlinik.Forms;

public class FrmLogin : XtraForm
{
    private readonly AuthService _authService = new();
    private TextEdit txtKullaniciAdi = null!;
    private TextEdit txtSifre = null!;
    private SimpleButton btnGiris = null!;
    private SimpleButton btnKayitOl = null!;
    private SimpleButton btnIptal = null!;
    private LabelControl lblDurum = null!;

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
        ClientSize = new Size(440, 310);

        var lblBaslik = new LabelControl
        {
            Text = "Akıllı Klinik & Randevu Asistanı",
            AutoSizeMode = LabelAutoSizeMode.None,
            Location = new Point(20, 20),
            Size = new Size(400, 34)
        };
        lblBaslik.Appearance.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
        lblBaslik.Appearance.ForeColor = Color.FromArgb(26, 82, 118);
        lblBaslik.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

        var lblKullanici = new LabelControl
        {
            Text = "Kullanıcı Adı:",
            Location = new Point(40, 78),
            Size = new Size(105, 22)
        };

        txtKullaniciAdi = new TextEdit
        {
            Location = new Point(155, 74),
            Size = new Size(240, 28)
        };

        var lblSifre = new LabelControl
        {
            Text = "Şifre:",
            Location = new Point(40, 122),
            Size = new Size(105, 22)
        };

        txtSifre = new TextEdit
        {
            Location = new Point(155, 118),
            Size = new Size(240, 28)
        };
        txtSifre.Properties.UseSystemPasswordChar = true;

        lblDurum = new LabelControl
        {
            Text = string.Empty,
            AutoSizeMode = LabelAutoSizeMode.None,
            Location = new Point(24, 156),
            Size = new Size(392, 44)
        };
        lblDurum.Appearance.ForeColor = Color.Firebrick;
        lblDurum.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        lblDurum.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblDurum.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;

        btnGiris = new SimpleButton
        {
            Text = "Giriş Yap",
            Location = new Point(40, 214),
            Size = new Size(112, 36)
        };
        btnGiris.Click += BtnGiris_Click;

        btnKayitOl = new SimpleButton
        {
            Text = "Kayıt Ol",
            Location = new Point(162, 214),
            Size = new Size(112, 36)
        };
        btnKayitOl.Click += BtnKayitOl_Click;

        btnIptal = new SimpleButton
        {
            Text = "Çıkış",
            Location = new Point(284, 214),
            Size = new Size(111, 36)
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
            btnKayitOl,
            btnIptal
        });

        AcceptButton = btnGiris;
        CancelButton = btnIptal;
    }

    private void BtnGiris_Click(object? sender, EventArgs e)
    {
        try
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
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Giriş sırasında beklenmeyen hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnKayitOl_Click(object? sender, EventArgs e)
    {
        try
        {
            using var kayitForm = new FrmKayitOl();
            if (kayitForm.ShowDialog(this) == DialogResult.OK)
            {
                txtKullaniciAdi.Text = kayitForm.OlusturulanKullaniciAdi;
                txtSifre.Text = string.Empty;
                txtSifre.Focus();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Kayıt ekranı açılırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
