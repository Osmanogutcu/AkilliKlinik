using AkilliKlinik.Entities;
using AkilliKlinik.Services;

namespace AkilliKlinik.Forms;

public class FrmKullanicilar : Form
{
    private readonly KullaniciService _kullaniciService = new();
    private readonly DoktorService _doktorService = new();

    private DataGridView dgvKullanicilar = null!;
    private TextBox txtKullaniciAdi = null!;
    private TextBox txtSifre = null!;
    private TextBox txtSifreTekrar = null!;
    private ComboBox cmbRol = null!;
    private ComboBox cmbDoktor = null!;
    private Label lblSifreNot = null!;

    private List<Kullanici> _kullanicilar = new();
    private List<Doktor> _doktorlar = new();
    private int? _seciliKullaniciId;

    public FrmKullanicilar()
    {
        InitializeLayout();
        VerileriYukle();
    }

    private void InitializeLayout()
    {
        BackColor = Color.FromArgb(242, 245, 249);
        Font = new Font("Segoe UI", 9.5F);

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 540
        };

        dgvKullanicilar = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            BackgroundColor = Color.White
        };
        dgvKullanicilar.SelectionChanged += DgvKullanicilar_SelectionChanged;

        split.Panel1.Controls.Add(dgvKullanicilar);

        var pnlSag = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(14),
            BackColor = Color.White
        };

        var lblBaslik = new Label
        {
            Text = "Kullanıcı Hesabı Yönetimi",
            Location = new Point(12, 12),
            Size = new Size(340, 28),
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(26, 82, 118)
        };
        pnlSag.Controls.Add(lblBaslik);

        int y = 52;

        pnlSag.Controls.Add(new Label { Text = "Kullanıcı Adı:", Location = new Point(12, y + 3), Size = new Size(120, 24) });
        txtKullaniciAdi = new TextBox { Location = new Point(138, y), Size = new Size(235, 26) };
        pnlSag.Controls.Add(txtKullaniciAdi);
        y += 36;

        pnlSag.Controls.Add(new Label { Text = "Şifre:", Location = new Point(12, y + 3), Size = new Size(120, 24) });
        txtSifre = new TextBox { Location = new Point(138, y), Size = new Size(235, 26), UseSystemPasswordChar = true };
        pnlSag.Controls.Add(txtSifre);
        y += 36;

        pnlSag.Controls.Add(new Label { Text = "Şifre Tekrar:", Location = new Point(12, y + 3), Size = new Size(120, 24) });
        txtSifreTekrar = new TextBox { Location = new Point(138, y), Size = new Size(235, 26), UseSystemPasswordChar = true };
        pnlSag.Controls.Add(txtSifreTekrar);
        y += 28;

        lblSifreNot = new Label
        {
            Text = "Güncellemede şifre değişmeyecekse boş bırakabilirsiniz.",
            Location = new Point(138, y),
            Size = new Size(260, 20),
            Font = new Font("Segoe UI", 8F),
            ForeColor = Color.DimGray
        };
        pnlSag.Controls.Add(lblSifreNot);
        y += 28;

        pnlSag.Controls.Add(new Label { Text = "Rol:", Location = new Point(12, y + 3), Size = new Size(120, 24) });
        cmbRol = new ComboBox
        {
            Location = new Point(138, y),
            Size = new Size(235, 26),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbRol.DataSource = Enum.GetValues(typeof(KullaniciRolu));
        cmbRol.SelectedIndexChanged += (_, _) => DoktorSecimiDurumunuGuncelle();
        pnlSag.Controls.Add(cmbRol);
        y += 36;

        pnlSag.Controls.Add(new Label { Text = "Bağlı Doktor:", Location = new Point(12, y + 3), Size = new Size(120, 24) });
        cmbDoktor = new ComboBox
        {
            Location = new Point(138, y),
            Size = new Size(235, 26),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        pnlSag.Controls.Add(cmbDoktor);
        y += 46;

        var btnEkle = ButonOlustur("Ekle", new Point(12, y), Color.FromArgb(39, 174, 96));
        btnEkle.Click += BtnEkle_Click;

        var btnGuncelle = ButonOlustur("Güncelle", new Point(106, y), Color.FromArgb(41, 128, 185));
        btnGuncelle.Click += BtnGuncelle_Click;

        var btnSil = ButonOlustur("Sil", new Point(200, y), Color.FromArgb(192, 57, 43));
        btnSil.Click += BtnSil_Click;

        var btnTemizle = ButonOlustur("Temizle", new Point(294, y), Color.FromArgb(127, 140, 141));
        btnTemizle.Click += (_, _) => FormuTemizle();

        pnlSag.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnTemizle });

        split.Panel2.Controls.Add(pnlSag);
        Controls.Add(split);
    }

    private Button ButonOlustur(string metin, Point konum, Color renk)
    {
        return new Button
        {
            Text = metin,
            Location = konum,
            Size = new Size(86, 34),
            BackColor = renk,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
    }

    private void VerileriYukle()
    {
        try
        {
            _doktorlar = _doktorService.TumDoktorlariGetir();
            cmbDoktor.DataSource = _doktorlar.Select(d => new { d.Id, Ad = $"{d.Unvan} {d.TamAd} ({d.Brans})" }).ToList();
            cmbDoktor.DisplayMember = "Ad";
            cmbDoktor.ValueMember = "Id";

            KullanicilariYukle();
            DoktorSecimiDurumunuGuncelle();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void KullanicilariYukle()
    {
        try
        {
            _kullanicilar = _kullaniciService.TumKullanicilariGetir();
            dgvKullanicilar.DataSource = _kullanicilar.Select(k => new
            {
                k.Id,
                k.KullaniciAdi,
                Rol = k.Rol.ToString(),
                BagliDoktor = k.Doktor != null ? $"{k.Doktor.Unvan} {k.Doktor.TamAd}" : "-"
            }).ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kullanıcılar yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DoktorSecimiDurumunuGuncelle()
    {
        bool doktorMu = cmbRol.SelectedItem is KullaniciRolu rol && rol == KullaniciRolu.Doktor;
        cmbDoktor.Enabled = doktorMu;
    }

    private void DgvKullanicilar_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvKullanicilar.CurrentRow == null || dgvKullanicilar.CurrentRow.Cells["Id"].Value == null)
        {
            return;
        }

        int id = Convert.ToInt32(dgvKullanicilar.CurrentRow.Cells["Id"].Value);
        var kullanici = _kullanicilar.FirstOrDefault(k => k.Id == id);
        if (kullanici == null)
        {
            return;
        }

        _seciliKullaniciId = kullanici.Id;
        txtKullaniciAdi.Text = kullanici.KullaniciAdi;
        txtSifre.Clear();
        txtSifreTekrar.Clear();
        cmbRol.SelectedItem = kullanici.Rol;
        if (kullanici.DoktorId.HasValue)
        {
            cmbDoktor.SelectedValue = kullanici.DoktorId.Value;
        }
        DoktorSecimiDurumunuGuncelle();
    }

    private void BtnEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            if (cmbRol.SelectedItem is not KullaniciRolu rol)
            {
                MessageBox.Show("Lütfen bir rol seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rol == KullaniciRolu.Doktor && cmbDoktor.SelectedValue == null)
            {
                MessageBox.Show("Doktor rolü için seçilebilir doktor kaydı bulunmamaktadır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                KullanicilariYukle();
                FormuTemizle();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kullanıcı eklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnGuncelle_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!_seciliKullaniciId.HasValue)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir kullanıcı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRol.SelectedItem is not KullaniciRolu rol)
            {
                MessageBox.Show("Lütfen bir rol seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var kullanici = new Kullanici
            {
                Id = _seciliKullaniciId.Value,
                KullaniciAdi = txtKullaniciAdi.Text.Trim(),
                Sifre = txtSifre.Text,
                Rol = rol,
                DoktorId = rol == KullaniciRolu.Doktor && cmbDoktor.SelectedValue != null
                    ? Convert.ToInt32(cmbDoktor.SelectedValue)
                    : null
            };

            var sonuc = _kullaniciService.Guncelle(kullanici, txtSifreTekrar.Text);
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                KullanicilariYukle();
                txtSifre.Clear();
                txtSifreTekrar.Clear();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kullanıcı güncellenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnSil_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!_seciliKullaniciId.HasValue)
            {
                MessageBox.Show("Lütfen silmek için listeden bir kullanıcı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili kullanıcı hesabını silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var sonuc = _kullaniciService.Sil(_seciliKullaniciId.Value);
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                KullanicilariYukle();
                FormuTemizle();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kullanıcı silinirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FormuTemizle()
    {
        _seciliKullaniciId = null;
        txtKullaniciAdi.Clear();
        txtSifre.Clear();
        txtSifreTekrar.Clear();
        cmbRol.SelectedItem = KullaniciRolu.Sekreter;
        DoktorSecimiDurumunuGuncelle();
    }
}

