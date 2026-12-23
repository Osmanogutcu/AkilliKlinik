using AkilliKlinik.Entities;
using AkilliKlinik.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliKlinik.Forms;

public class FrmKullanicilar : XtraForm
{
    private readonly KullaniciService _kullaniciService = new();
    private readonly DoktorService _doktorService = new();

    private GridControl gridKullanicilar = null!;
    private GridView viewKullanicilar = null!;
    private TextEdit txtKullaniciAdi = null!;
    private TextEdit txtSifre = null!;
    private TextEdit txtSifreTekrar = null!;
    private ComboBoxEdit cmbRol = null!;
    private LookUpEdit lueDoktor = null!;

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
        Text = "Kullanıcı Yönetimi";

        var split = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            Horizontal = true,
            SplitterPosition = 580
        };

        gridKullanicilar = new GridControl { Dock = DockStyle.Fill };
        viewKullanicilar = new GridView(gridKullanicilar);
        gridKullanicilar.MainView = viewKullanicilar;
        viewKullanicilar.OptionsBehavior.Editable = false;
        viewKullanicilar.OptionsFind.AlwaysVisible = true;
        viewKullanicilar.OptionsView.ShowAutoFilterRow = true;
        viewKullanicilar.OptionsView.ShowGroupPanel = true;
        viewKullanicilar.OptionsView.ColumnAutoWidth = true;
        viewKullanicilar.FocusedRowChanged += ViewKullanicilar_FocusedRowChanged;

        split.Panel1.Controls.Add(gridKullanicilar);

        var pnlSag = new XtraScrollableControl
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14)
        };

        var lblBaslik = new LabelControl { Text = "Kullanıcı Hesabı Yönetimi", Location = new Point(12, 12) };
        lblBaslik.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblBaslik.Appearance.ForeColor = Color.FromArgb(26, 82, 118);
        pnlSag.Controls.Add(lblBaslik);

        int y = 52;

        pnlSag.Controls.Add(new LabelControl { Text = "Kullanıcı Adı:", Location = new Point(12, y + 4) });
        txtKullaniciAdi = new TextEdit { Location = new Point(138, y), Size = new Size(240, 26) };
        pnlSag.Controls.Add(txtKullaniciAdi);
        y += 36;

        pnlSag.Controls.Add(new LabelControl { Text = "Şifre:", Location = new Point(12, y + 4) });
        txtSifre = new TextEdit { Location = new Point(138, y), Size = new Size(240, 26) };
        txtSifre.Properties.UseSystemPasswordChar = true;
        pnlSag.Controls.Add(txtSifre);
        y += 36;

        pnlSag.Controls.Add(new LabelControl { Text = "Şifre Tekrar:", Location = new Point(12, y + 4) });
        txtSifreTekrar = new TextEdit { Location = new Point(138, y), Size = new Size(240, 26) };
        txtSifreTekrar.Properties.UseSystemPasswordChar = true;
        pnlSag.Controls.Add(txtSifreTekrar);
        y += 28;

        var lblSifreNot = new LabelControl
        {
            Text = "Güncellemede şifre değişmeyecekse boş bırakabilirsiniz.",
            Location = new Point(138, y)
        };
        lblSifreNot.Appearance.Font = new Font("Segoe UI", 8F);
        lblSifreNot.Appearance.ForeColor = Color.DimGray;
        pnlSag.Controls.Add(lblSifreNot);
        y += 28;

        pnlSag.Controls.Add(new LabelControl { Text = "Rol:", Location = new Point(12, y + 4) });
        cmbRol = new ComboBoxEdit { Location = new Point(138, y), Size = new Size(240, 26) };
        cmbRol.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        foreach (var rol in Enum.GetValues(typeof(KullaniciRolu)))
        {
            cmbRol.Properties.Items.Add(rol);
        }
        cmbRol.SelectedIndex = 0;
        cmbRol.SelectedIndexChanged += (_, _) => DoktorSecimiDurumunuGuncelle();
        pnlSag.Controls.Add(cmbRol);
        y += 36;

        pnlSag.Controls.Add(new LabelControl { Text = "Bağlı Doktor:", Location = new Point(12, y + 4) });
        lueDoktor = new LookUpEdit { Location = new Point(138, y), Size = new Size(240, 26) };
        pnlSag.Controls.Add(lueDoktor);
        y += 46;

        var btnEkle = new SimpleButton { Text = "Ekle", Location = new Point(12, y), Size = new Size(88, 34) };
        btnEkle.Click += BtnEkle_Click;

        var btnGuncelle = new SimpleButton { Text = "Güncelle", Location = new Point(108, y), Size = new Size(88, 34) };
        btnGuncelle.Click += BtnGuncelle_Click;

        var btnSil = new SimpleButton { Text = "Sil", Location = new Point(204, y), Size = new Size(88, 34) };
        btnSil.Click += BtnSil_Click;

        var btnTemizle = new SimpleButton { Text = "Temizle", Location = new Point(300, y), Size = new Size(88, 34) };
        btnTemizle.Click += (_, _) => FormuTemizle();

        pnlSag.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnTemizle });

        split.Panel2.Controls.Add(pnlSag);
        Controls.Add(split);
    }

    private void VerileriYukle()
    {
        try
        {
            _doktorlar = _doktorService.TumDoktorlariGetir();
            lueDoktor.Properties.DataSource = _doktorlar.Select(d => new { d.Id, Ad = $"{d.Unvan} {d.TamAd} ({d.Brans})" }).ToList();
            lueDoktor.Properties.DisplayMember = "Ad";
            lueDoktor.Properties.ValueMember = "Id";
            lueDoktor.Properties.Columns.Clear();
            lueDoktor.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Doktor"));
            if (_doktorlar.Any())
            {
                lueDoktor.EditValue = _doktorlar[0].Id;
            }

            KullanicilariYukle();
            DoktorSecimiDurumunuGuncelle();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void KullanicilariYukle()
    {
        try
        {
            _kullanicilar = _kullaniciService.TumKullanicilariGetir();
            gridKullanicilar.DataSource = _kullanicilar.Select(k => new
            {
                k.Id,
                k.KullaniciAdi,
                Rol = k.Rol.ToString(),
                BagliDoktor = k.Doktor != null ? $"{k.Doktor.Unvan} {k.Doktor.TamAd}" : "-"
            }).ToList();
            GridUiHelper.GorunumuDuzenle(viewKullanicilar);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Kullanıcılar yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DoktorSecimiDurumunuGuncelle()
    {
        bool doktorMu = cmbRol.SelectedItem is KullaniciRolu rol && rol == KullaniciRolu.Doktor;
        lueDoktor.Enabled = doktorMu;
    }

    private void ViewKullanicilar_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
    {
        var idObj = viewKullanicilar.GetFocusedRowCellValue("Id");
        if (idObj == null)
        {
            return;
        }

        int id = Convert.ToInt32(idObj);
        var kullanici = _kullanicilar.FirstOrDefault(k => k.Id == id);
        if (kullanici == null)
        {
            return;
        }

        _seciliKullaniciId = kullanici.Id;
        txtKullaniciAdi.Text = kullanici.KullaniciAdi;
        txtSifre.Text = string.Empty;
        txtSifreTekrar.Text = string.Empty;
        cmbRol.SelectedItem = kullanici.Rol;
        if (kullanici.DoktorId.HasValue)
        {
            lueDoktor.EditValue = kullanici.DoktorId.Value;
        }
        DoktorSecimiDurumunuGuncelle();
    }

    private void BtnEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            if (cmbRol.SelectedItem is not KullaniciRolu rol)
            {
                XtraMessageBox.Show("Lütfen bir rol seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rol == KullaniciRolu.Doktor && lueDoktor.EditValue == null)
            {
                XtraMessageBox.Show("Doktor rolü için seçilebilir doktor kaydı bulunmamaktadır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            var sonuc = _kullaniciService.Ekle(kullanici, txtSifreTekrar.Text);
            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                KullanicilariYukle();
                FormuTemizle();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Kullanıcı eklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnGuncelle_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!_seciliKullaniciId.HasValue)
            {
                XtraMessageBox.Show("Lütfen güncellemek için listeden bir kullanıcı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRol.SelectedItem is not KullaniciRolu rol)
            {
                XtraMessageBox.Show("Lütfen bir rol seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var kullanici = new Kullanici
            {
                Id = _seciliKullaniciId.Value,
                KullaniciAdi = txtKullaniciAdi.Text.Trim(),
                Sifre = txtSifre.Text,
                Rol = rol,
                DoktorId = rol == KullaniciRolu.Doktor && lueDoktor.EditValue != null
                    ? Convert.ToInt32(lueDoktor.EditValue)
                    : null
            };

            var sonuc = _kullaniciService.Guncelle(kullanici, txtSifreTekrar.Text);
            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                KullanicilariYukle();
                txtSifre.Text = string.Empty;
                txtSifreTekrar.Text = string.Empty;
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Kullanıcı güncellenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnSil_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!_seciliKullaniciId.HasValue)
            {
                XtraMessageBox.Show("Lütfen silmek için listeden bir kullanıcı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show("Seçili kullanıcı hesabını silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var sonuc = _kullaniciService.Sil(_seciliKullaniciId.Value);
            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                KullanicilariYukle();
                FormuTemizle();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Kullanıcı silinirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FormuTemizle()
    {
        _seciliKullaniciId = null;
        txtKullaniciAdi.Text = string.Empty;
        txtSifre.Text = string.Empty;
        txtSifreTekrar.Text = string.Empty;
        cmbRol.SelectedItem = KullaniciRolu.Sekreter;
        DoktorSecimiDurumunuGuncelle();
    }
}
