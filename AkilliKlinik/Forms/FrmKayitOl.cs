using AkilliKlinik.Entities;
using AkilliKlinik.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AkilliKlinik.Forms;

public class FrmKayitOl : XtraForm
{
    private readonly KullaniciService _kullaniciService = new();
    private readonly DoktorService _doktorService = new();

    private TextEdit txtAdminKullanici = null!;
    private TextEdit txtAdminSifre = null!;
    private TextEdit txtKullaniciAdi = null!;
    private TextEdit txtSifre = null!;
    private TextEdit txtSifreTekrar = null!;
    private ComboBoxEdit cmbRol = null!;
    private LookUpEdit lueDoktor = null!;
    private LabelControl lblDurum = null!;

    public string OlusturulanKullaniciAdi { get; private set; } = string.Empty;

    public FrmKayitOl()
    {
        InitializeLayout();
        DoktorlariYukle();
    }

    private void InitializeLayout()
    {
        Text = "Akıllı Klinik - Yeni Kullanıcı Kaydı";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(440, 478);

        var lblBaslik = new LabelControl
        {
            Text = "Admin Onaylı Yeni Hesap Oluştur",
            AutoSizeMode = LabelAutoSizeMode.None,
            Location = new Point(20, 14),
            Size = new Size(400, 30)
        };
        lblBaslik.Appearance.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblBaslik.Appearance.ForeColor = Color.FromArgb(26, 82, 118);
        lblBaslik.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

        int y = 54;

        Controls.Add(new LabelControl { Text = "Admin Kullanıcı Adı:", Location = new Point(30, y + 4), Size = new Size(125, 22) });
        txtAdminKullanici = new TextEdit { Location = new Point(160, y), Size = new Size(240, 28) };
        Controls.Add(txtAdminKullanici);
        y += 38;

        Controls.Add(new LabelControl { Text = "Admin Şifre:", Location = new Point(30, y + 4), Size = new Size(125, 22) });
        txtAdminSifre = new TextEdit { Location = new Point(160, y), Size = new Size(240, 28) };
        txtAdminSifre.Properties.UseSystemPasswordChar = true;
        Controls.Add(txtAdminSifre);
        y += 44;

        Controls.Add(new LabelControl { Text = "Kullanıcı Adı:", Location = new Point(30, y + 4), Size = new Size(120, 22) });
        txtKullaniciAdi = new TextEdit { Location = new Point(160, y), Size = new Size(240, 28) };
        Controls.Add(txtKullaniciAdi);
        y += 40;

        Controls.Add(new LabelControl { Text = "Şifre:", Location = new Point(30, y + 4), Size = new Size(120, 22) });
        txtSifre = new TextEdit { Location = new Point(160, y), Size = new Size(240, 28) };
        txtSifre.Properties.UseSystemPasswordChar = true;
        Controls.Add(txtSifre);
        y += 40;

        Controls.Add(new LabelControl { Text = "Şifre Tekrar:", Location = new Point(30, y + 4), Size = new Size(120, 22) });
        txtSifreTekrar = new TextEdit { Location = new Point(160, y), Size = new Size(240, 28) };
        txtSifreTekrar.Properties.UseSystemPasswordChar = true;
        Controls.Add(txtSifreTekrar);
        y += 40;

        Controls.Add(new LabelControl { Text = "Rol:", Location = new Point(30, y + 4), Size = new Size(120, 22) });
        cmbRol = new ComboBoxEdit { Location = new Point(160, y), Size = new Size(240, 28) };
        cmbRol.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        cmbRol.Properties.Items.Add(KullaniciRolu.Sekreter);
        cmbRol.Properties.Items.Add(KullaniciRolu.Doktor);
        cmbRol.SelectedIndex = 0;
        cmbRol.SelectedIndexChanged += (_, _) => DoktorSecimiGuncelle();
        Controls.Add(cmbRol);
        y += 40;

        Controls.Add(new LabelControl { Text = "Bağlı Doktor:", Location = new Point(30, y + 4), Size = new Size(120, 22) });
        lueDoktor = new LookUpEdit { Location = new Point(160, y), Size = new Size(240, 28), Enabled = false };
        lueDoktor.Properties.NullText = "Doktor seçiniz...";
        Controls.Add(lueDoktor);
        y += 38;

        lblDurum = new LabelControl
        {
            Text = string.Empty,
            AutoSizeMode = LabelAutoSizeMode.None,
            Location = new Point(24, y),
            Size = new Size(392, 42)
        };
        lblDurum.Appearance.ForeColor = Color.Firebrick;
        lblDurum.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        lblDurum.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblDurum.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        Controls.Add(lblDurum);
        y += 48;

        var btnKayitOl = new SimpleButton
        {
            Text = "Kayıt Ol",
            Location = new Point(160, y),
            Size = new Size(115, 36)
        };
        btnKayitOl.Click += BtnKayitOl_Click;

        var btnVazgec = new SimpleButton
        {
            Text = "Vazgeç",
            Location = new Point(285, y),
            Size = new Size(115, 36)
        };
        btnVazgec.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        Controls.Add(lblBaslik);
        Controls.Add(btnKayitOl);
        Controls.Add(btnVazgec);

        AcceptButton = btnKayitOl;
        CancelButton = btnVazgec;
    }

    private void DoktorlariYukle()
    {
        try
        {
            var doktorlar = _doktorService.TumDoktorlariGetir();
            lueDoktor.Properties.DataSource = doktorlar.Select(d => new { d.Id, Ad = $"{d.Unvan} {d.TamAd} ({d.Brans})" }).ToList();
            lueDoktor.Properties.DisplayMember = "Ad";
            lueDoktor.Properties.ValueMember = "Id";
            lueDoktor.Properties.Columns.Clear();
            lueDoktor.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Doktor"));
            if (doktorlar.Any())
            {
                lueDoktor.EditValue = doktorlar[0].Id;
            }
            DoktorSecimiGuncelle();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Doktorlar yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DoktorSecimiGuncelle()
    {
        bool doktorMu = cmbRol.SelectedItem is KullaniciRolu rol && rol == KullaniciRolu.Doktor;
        lueDoktor.Enabled = doktorMu;
    }

    private void BtnKayitOl_Click(object? sender, EventArgs e)
    {
        try
        {
            lblDurum.Text = string.Empty;
            if (cmbRol.SelectedItem is not KullaniciRolu rol)
            {
                lblDurum.Text = "Lütfen bir rol seçiniz.";
                return;
            }

            if (rol == KullaniciRolu.Doktor && lueDoktor.EditValue == null)
            {
                lblDurum.Text = "Sistemde seçilebilir doktor kaydı bulunmamaktadır.";
                return;
            }

            var kullanici = new Kullanici
            {
                KullaniciAdi = txtKullaniciAdi.Text.Trim(),
                Sifre = txtSifre.Text,
                Rol = rol,
                DoktorId = rol == KullaniciRolu.Doktor && lueDoktor.EditValue != null
                    ? Convert.ToInt32(lueDoktor.EditValue)
                    : null
            };

            var sonuc = _kullaniciService.Ekle(kullanici, txtSifreTekrar.Text, txtAdminKullanici.Text, txtAdminSifre.Text);
            if (!sonuc.Basarili)
            {
                lblDurum.Text = sonuc.Mesaj;
                return;
            }

            XtraMessageBox.Show("Hesabınız başarıyla oluşturuldu. Giriş yapabilirsiniz.", "Kayıt Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            OlusturulanKullaniciAdi = kullanici.KullaniciAdi;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Kayıt işlemi sırasında hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
