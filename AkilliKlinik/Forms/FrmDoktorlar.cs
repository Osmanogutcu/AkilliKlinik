using AkilliKlinik.Entities;
using AkilliKlinik.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliKlinik.Forms;

public class FrmDoktorlar : XtraForm
{
    private readonly DoktorService _doktorService = new();

    private GridControl gridDoktorlar = null!;
    private GridView viewDoktorlar = null!;
    private TextEdit txtTc = null!;
    private TextEdit txtUnvan = null!;
    private TextEdit txtAd = null!;
    private TextEdit txtSoyad = null!;
    private TextEdit txtTelefon = null!;
    private DateEdit deDogumTarihi = null!;
    private TextEdit txtBrans = null!;
    private TextEdit txtOdaNo = null!;
    private SpinEdit spnUcret = null!;

    private List<Doktor> _tumDoktorlar = new();
    private int? _seciliDoktorId;

    public FrmDoktorlar()
    {
        InitializeLayout();
        DoktorlariYukle();
    }

    private void InitializeLayout()
    {
        Text = "Doktor Yönetimi";

        var split = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            Horizontal = true,
            SplitterPosition = 620
        };

        var pnlSolUst = new PanelControl { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8, 6, 8, 6) };
        var lblListe = new LabelControl
        {
            Text = "Klinik Hekim Kadrosu",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        lblListe.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblListe.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblListe.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
        var btnDisaAktar = new SimpleButton { Text = "Excel / PDF Aktar", Dock = DockStyle.Right, Width = 145 };
        btnDisaAktar.Click += (_, _) => GridUiHelper.TabloDisaAktar(gridDoktorlar, "Doktor_Listesi", this);
        pnlSolUst.Controls.Add(lblListe);
        pnlSolUst.Controls.Add(btnDisaAktar);

        gridDoktorlar = new GridControl { Dock = DockStyle.Fill };
        viewDoktorlar = new GridView(gridDoktorlar);
        gridDoktorlar.MainView = viewDoktorlar;
        viewDoktorlar.OptionsBehavior.Editable = false;
        viewDoktorlar.OptionsFind.AlwaysVisible = true;
        viewDoktorlar.OptionsView.ShowAutoFilterRow = true;
        viewDoktorlar.OptionsView.ShowGroupPanel = true;
        viewDoktorlar.OptionsView.ColumnAutoWidth = true;
        viewDoktorlar.FocusedRowChanged += ViewDoktorlar_FocusedRowChanged;

        split.Panel1.Controls.Add(gridDoktorlar);
        split.Panel1.Controls.Add(pnlSolUst);

        var pnlSag = new XtraScrollableControl
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12)
        };

        int y = 12;
        txtTc = FormAlaniEkle(pnlSag, "TC Kimlik No:", ref y);
        txtTc.Properties.MaxLength = 11;
        txtUnvan = FormAlaniEkle(pnlSag, "Ünvan:", ref y);
        txtAd = FormAlaniEkle(pnlSag, "Ad:", ref y);
        txtSoyad = FormAlaniEkle(pnlSag, "Soyad:", ref y);
        txtTelefon = FormAlaniEkle(pnlSag, "Telefon:", ref y);

        pnlSag.Controls.Add(new LabelControl { Text = "Doğum Tarihi:", Location = new Point(12, y + 4), Size = new Size(125, 22) });
        deDogumTarihi = new DateEdit { Location = new Point(142, y), Size = new Size(245, 26), DateTime = DateTime.Today.AddYears(-35) };
        pnlSag.Controls.Add(deDogumTarihi);
        y += 34;

        txtBrans = FormAlaniEkle(pnlSag, "Branş:", ref y);
        txtOdaNo = FormAlaniEkle(pnlSag, "Oda No:", ref y);

        pnlSag.Controls.Add(new LabelControl { Text = "Muayene Ücreti:", Location = new Point(12, y + 4), Size = new Size(125, 22) });
        spnUcret = new SpinEdit { Location = new Point(142, y), Size = new Size(245, 26) };
        spnUcret.Properties.MinValue = 0;
        spnUcret.Properties.MaxValue = 100000;
        spnUcret.Value = 1200;
        pnlSag.Controls.Add(spnUcret);
        y += 42;

        var btnEkle = new SimpleButton { Text = "Ekle", Location = new Point(12, y), Size = new Size(88, 34) };
        btnEkle.Click += BtnEkle_Click;

        var btnGuncelle = new SimpleButton { Text = "Güncelle", Location = new Point(108, y), Size = new Size(88, 34) };
        btnGuncelle.Click += BtnGuncelle_Click;

        var btnSil = new SimpleButton { Text = "Sil", Location = new Point(204, y), Size = new Size(88, 34) };
        btnSil.Click += BtnSil_Click;

        var btnTemizle = new SimpleButton { Text = "Temizle", Location = new Point(300, y), Size = new Size(88, 34) };
        btnTemizle.Click += (_, _) => FormuTemizle();

        pnlSag.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnTemizle });

        bool yonetimYetkisi = AuthService.AktifKullanici?.Rol == KullaniciRolu.Admin;
        btnEkle.Enabled = yonetimYetkisi;
        btnGuncelle.Enabled = yonetimYetkisi;
        btnSil.Enabled = yonetimYetkisi;
        if (!yonetimYetkisi)
        {
            var lblYetkiBilgi = new LabelControl
            {
                Text = "Bilgi: Doktor ekleme/güncelleme/silme yetkisi yalnızca Admin rolüne aittir.",
                AutoSizeMode = LabelAutoSizeMode.None,
                Location = new Point(12, y + 44),
                Size = new Size(375, 34)
            };
            lblYetkiBilgi.Appearance.Font = new Font("Segoe UI", 8.25F);
            lblYetkiBilgi.Appearance.ForeColor = Color.DimGray;
            lblYetkiBilgi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            pnlSag.Controls.Add(lblYetkiBilgi);
        }

        split.Panel2.Controls.Add(pnlSag);
        Controls.Add(split);
    }

    private TextEdit FormAlaniEkle(Control panel, string etiket, ref int y)
    {
        var lbl = new LabelControl { Text = etiket, Location = new Point(12, y + 4), Size = new Size(125, 22) };
        var txt = new TextEdit { Location = new Point(142, y), Size = new Size(245, 26) };
        panel.Controls.Add(lbl);
        panel.Controls.Add(txt);
        y += 34;
        return txt;
    }

    private void DoktorlariYukle()
    {
        try
        {
            _tumDoktorlar = _doktorService.TumDoktorlariGetir();
            gridDoktorlar.DataSource = _tumDoktorlar.Select(d => new
            {
                d.Id,
                d.TCKimlik,
                d.Unvan,
                d.Ad,
                d.Soyad,
                d.Brans,
                d.OdaNo,
                d.MuayeneUcreti,
                d.Telefon
            }).ToList();
            GridUiHelper.GorunumuDuzenle(viewDoktorlar);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ViewDoktorlar_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
    {
        var idObj = viewDoktorlar.GetFocusedRowCellValue("Id");
        if (idObj == null)
        {
            return;
        }

        int id = Convert.ToInt32(idObj);
        var doktor = _tumDoktorlar.FirstOrDefault(d => d.Id == id);
        if (doktor == null)
        {
            return;
        }

        _seciliDoktorId = doktor.Id;
        txtTc.Text = doktor.TCKimlik;
        txtUnvan.Text = doktor.Unvan;
        txtAd.Text = doktor.Ad;
        txtSoyad.Text = doktor.Soyad;
        txtTelefon.Text = doktor.Telefon;
        deDogumTarihi.DateTime = doktor.DogumTarihi > DateTime.MinValue ? doktor.DogumTarihi : DateTime.Today.AddYears(-35);
        txtBrans.Text = doktor.Brans;
        txtOdaNo.Text = doktor.OdaNo;
        spnUcret.Value = doktor.MuayeneUcreti;
    }

    private void BtnEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            var doktor = new Doktor
            {
                TCKimlik = txtTc.Text.Trim(),
                Unvan = txtUnvan.Text.Trim(),
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                DogumTarihi = deDogumTarihi.DateTime.Date,
                Brans = txtBrans.Text.Trim(),
                OdaNo = txtOdaNo.Text.Trim(),
                MuayeneUcreti = spnUcret.Value
            };

            var sonuc = _doktorService.Ekle(doktor);
            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                DoktorlariYukle();
                FormuTemizle();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnGuncelle_Click(object? sender, EventArgs e)
    {
        if (!_seciliDoktorId.HasValue)
        {
            XtraMessageBox.Show("Lütfen güncellemek için listeden bir doktor seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var doktor = new Doktor
            {
                Id = _seciliDoktorId.Value,
                TCKimlik = txtTc.Text.Trim(),
                Unvan = txtUnvan.Text.Trim(),
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                DogumTarihi = deDogumTarihi.DateTime.Date,
                Brans = txtBrans.Text.Trim(),
                OdaNo = txtOdaNo.Text.Trim(),
                MuayeneUcreti = spnUcret.Value
            };

            var sonuc = _doktorService.Guncelle(doktor);
            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                DoktorlariYukle();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnSil_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!_seciliDoktorId.HasValue)
            {
                XtraMessageBox.Show("Lütfen silmek için listeden bir doktor seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show("Seçili doktor kaydını silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var sonuc = _doktorService.Sil(_seciliDoktorId.Value);
            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                DoktorlariYukle();
                FormuTemizle();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Doktor silinirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FormuTemizle()
    {
        _seciliDoktorId = null;
        txtTc.Text = string.Empty;
        txtUnvan.Text = string.Empty;
        txtAd.Text = string.Empty;
        txtSoyad.Text = string.Empty;
        txtTelefon.Text = string.Empty;
        deDogumTarihi.DateTime = DateTime.Today.AddYears(-35);
        txtBrans.Text = string.Empty;
        txtOdaNo.Text = string.Empty;
        spnUcret.Value = 1200;
    }
}

