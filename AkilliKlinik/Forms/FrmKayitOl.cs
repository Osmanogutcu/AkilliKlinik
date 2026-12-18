using AkilliKlinik.Entities;
using AkilliKlinik.Services;

namespace AkilliKlinik.Forms;

public class FrmKayitOl : Form
{
    private readonly KullaniciService _kullaniciService = new();
    private readonly DoktorService _doktorService = new();

    private TextBox txtKullaniciAdi = null!;
    private TextBox txtSifre = null!;
    private TextBox txtSifreTekrar = null!;
    private ComboBox cmbRol = null!;
    private ComboBox cmbDoktor = null!;
    private Label lblDurum = null!;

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
        ClientSize = new Size(430, 360);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10F);

        var lblBaslik = new Label
        {
            Text = "Yeni Hesap Oluştur",
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            ForeColor = Color.FromArgb(26, 82, 118),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 16),
            Size = new Size(390, 32)
        };

        int y = 62;

        Controls.Add(new Label { Text = "Kullanıcı Adı:", Location = new Point(30, y + 3), Size = new Size(125, 25) });
        txtKullaniciAdi = new TextBox { Location = new Point(160, y), Size = new Size(230, 28) };
        Controls.Add(txtKullaniciAdi);
        y += 40;

        Controls.Add(new Label { Text = "Şifre:", Location = new Point(30, y + 3), Size = new Size(125, 25) });
        txtSifre = new TextBox { Location = new Point(160, y), Size = new Size(230, 28), UseSystemPasswordChar = true };
        Controls.Add(txtSifre);
        y += 40;

        Controls.Add(new Label { Text = "Şifre Tekrar:", Location = new Point(30, y + 3), Size = new Size(125, 25) });
        txtSifreTekrar = new TextBox { Location = new Point(160, y), Size = new Size(230, 28), UseSystemPasswordChar = true };
        Controls.Add(txtSifreTekrar);
        y += 40;

        Controls.Add(new Label { Text = "Rol:", Location = new Point(30, y + 3), Size = new Size(125, 25) });
        cmbRol = new ComboBox
        {
            Location = new Point(160, y),
            Size = new Size(230, 28),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbRol.Items.Add(KullaniciRolu.Sekreter);
        cmbRol.Items.Add(KullaniciRolu.Doktor);
        cmbRol.SelectedIndex = 0;
        cmbRol.SelectedIndexChanged += (_, _) => DoktorSecimiGuncelle();
        Controls.Add(cmbRol);
        y += 40;

        Controls.Add(new Label { Text = "Bağlı Doktor:", Location = new Point(30, y + 3), Size = new Size(125, 25) });
        cmbDoktor = new ComboBox
        {
            Location = new Point(160, y),
            Size = new Size(230, 28),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Enabled = false
        };
        Controls.Add(cmbDoktor);
        y += 38;

        lblDurum = new Label
        {
            Text = string.Empty,
            ForeColor = Color.Firebrick,
            Location = new Point(30, y),
            Size = new Size(360, 32),
            TextAlign = ContentAlignment.MiddleCenter
        };
        Controls.Add(lblDurum);
        y += 40;

        var btnKayitOl = new Button
        {
            Text = "Kayıt Ol",
            Location = new Point(160, y),
            Size = new Size(110, 36),
            BackColor = Color.FromArgb(39, 174, 96),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnKayitOl.Click += BtnKayitOl_Click;

        var btnVazgec = new Button
        {
            Text = "Vazgeç",
            Location = new Point(280, y),
            Size = new Size(110, 36),
            BackColor = Color.FromArgb(149, 165, 166),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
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
            cmbDoktor.DataSource = doktorlar.Select(d => new { d.Id, Ad = $"{d.Unvan} {d.TamAd} ({d.Brans})" }).ToList();
            cmbDoktor.DisplayMember = "Ad";
            cmbDoktor.ValueMember = "Id";
            DoktorSecimiGuncelle();
        }
        catch (Exception ex)
        {
            lblDurum.Text = ex.Message;
        }
    }

    private void DoktorSecimiGuncelle()
    {
        bool doktorMu = cmbRol.SelectedItem is KullaniciRolu rol && rol == KullaniciRolu.Doktor;
        cmbDoktor.Enabled = doktorMu;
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

            if (rol == KullaniciRolu.Doktor && cmbDoktor.SelectedValue == null)
            {
                lblDurum.Text = "Sistemde seçilebilir doktor kaydı bulunmamaktadır.";
                return;
            }

            var kullanici = new Kullanici
            {
                KullaniciAdi = txtKullaniciAdi.Text.Trim(),
                Sifre = txtSifre.Text,
                Rol = rol,
                DoktorId = rol == KullaniciRolu.Doktor && cmbDoktor.SelectedValue != null
                    ? Convert.ToInt32(cmbDoktor.SelectedValue)
                    : null
            };

            var sonuc = _kullaniciService.Ekle(kullanici, txtSifreTekrar.Text);
            if (!sonuc.Basarili)
            {
                lblDurum.Text = sonuc.Mesaj;
                return;
            }

            MessageBox.Show("Hesabınız başarıyla oluşturuldu. Giriş yapabilirsiniz.", "Kayıt Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            OlusturulanKullaniciAdi = kullanici.KullaniciAdi;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            lblDurum.Text = $"Kayıt işlemi sırasında hata oluştu: {ex.Message}";
        }
    }
}

