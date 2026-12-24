using AkilliKlinik.Entities;
using AkilliKlinik.Interfaces;
using AkilliKlinik.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliKlinik.Forms;

public class FrmHastalar : XtraForm
{
    private readonly HastaService _hastaService = new();
    private readonly MuayeneReceteService _muayeneReceteService = new();
    private readonly IKlinikAiService _aiService = new KlinikAiService();

    private GridControl gridHastalar = null!;
    private GridView viewHastalar = null!;
    private TextEdit txtTc = null!;
    private TextEdit txtAd = null!;
    private TextEdit txtSoyad = null!;
    private TextEdit txtTelefon = null!;
    private DateEdit deDogumTarihi = null!;
    private ComboBoxEdit cmbKanGrubu = null!;
    private ComboBoxEdit cmbSigorta = null!;
    private TextEdit txtAlerjiler = null!;
    private TextEdit txtKronik = null!;
    private MemoEdit txtAiOzet = null!;
    private SimpleButton btnAiOzet = null!;

    private int? _seciliHastaId;
    private int _aiIstekNo;
    private List<Hasta> _tumHastalar = new();

    public FrmHastalar()
    {
        InitializeLayout();
        HastalariYukle();
    }

    private void InitializeLayout()
    {
        Text = "Hasta Yönetimi";

        var split = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            Horizontal = true,
            SplitterPosition = 620
        };

        var pnlSolUst = new PanelControl { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8, 6, 8, 6) };
        var lblListe = new LabelControl
        {
            Text = "Kayıtlı Hastalar",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        lblListe.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblListe.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblListe.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
        var btnDisaAktar = new SimpleButton { Text = "Excel / PDF Aktar", Dock = DockStyle.Right, Width = 145 };
        btnDisaAktar.Click += (_, _) => GridUiHelper.TabloDisaAktar(gridHastalar, "Hasta_Listesi", this);
        pnlSolUst.Controls.Add(lblListe);
        pnlSolUst.Controls.Add(btnDisaAktar);

        gridHastalar = new GridControl { Dock = DockStyle.Fill };
        viewHastalar = new GridView(gridHastalar);
        gridHastalar.MainView = viewHastalar;
        viewHastalar.OptionsBehavior.Editable = false;
        viewHastalar.OptionsFind.AlwaysVisible = true;
        viewHastalar.OptionsView.ShowAutoFilterRow = true;
        viewHastalar.OptionsView.ShowGroupPanel = true;
        viewHastalar.OptionsView.ColumnAutoWidth = true;
        viewHastalar.FocusedRowChanged += ViewHastalar_FocusedRowChanged;

        split.Panel1.Controls.Add(gridHastalar);
        split.Panel1.Controls.Add(pnlSolUst);

        var pnlSag = new XtraScrollableControl
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12)
        };

        int y = 12;
        txtTc = FormAlaniEkle(pnlSag, "TC Kimlik No:", ref y);
        txtTc.Properties.MaxLength = 11;
        txtAd = FormAlaniEkle(pnlSag, "Ad:", ref y);
        txtSoyad = FormAlaniEkle(pnlSag, "Soyad:", ref y);
        txtTelefon = FormAlaniEkle(pnlSag, "Telefon:", ref y);

        pnlSag.Controls.Add(new LabelControl { Text = "Doğum Tarihi:", Location = new Point(12, y + 4), Size = new Size(125, 22) });
        deDogumTarihi = new DateEdit { Location = new Point(142, y), Size = new Size(245, 26), DateTime = DateTime.Today.AddYears(-30) };
        pnlSag.Controls.Add(deDogumTarihi);
        y += 34;

        pnlSag.Controls.Add(new LabelControl { Text = "Kan Grubu:", Location = new Point(12, y + 4), Size = new Size(125, 22) });
        cmbKanGrubu = new ComboBoxEdit { Location = new Point(142, y), Size = new Size(245, 26) };
        cmbKanGrubu.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        cmbKanGrubu.Properties.Items.AddRange(new object[] { "A Rh+", "A Rh-", "B Rh+", "B Rh-", "AB Rh+", "AB Rh-", "0 Rh+", "0 Rh-" });
        cmbKanGrubu.SelectedIndex = 0;
        pnlSag.Controls.Add(cmbKanGrubu);
        y += 34;

        pnlSag.Controls.Add(new LabelControl { Text = "Sigorta Türü:", Location = new Point(12, y + 4), Size = new Size(125, 22) });
        cmbSigorta = new ComboBoxEdit { Location = new Point(142, y), Size = new Size(245, 26) };
        cmbSigorta.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        cmbSigorta.Properties.Items.AddRange(new object[] { "SGK", "Özel Sigorta", "Tamamlayıcı Sigorta", "Ücretli" });
        cmbSigorta.SelectedIndex = 0;
        pnlSag.Controls.Add(cmbSigorta);
        y += 34;

        txtAlerjiler = FormAlaniEkle(pnlSag, "Alerjiler:", ref y);
        txtKronik = FormAlaniEkle(pnlSag, "Kronik Hastalıklar:", ref y);

        var btnEkle = new SimpleButton { Text = "Ekle", Location = new Point(12, y + 6), Size = new Size(88, 34) };
        btnEkle.Click += BtnEkle_Click;

        var btnGuncelle = new SimpleButton { Text = "Güncelle", Location = new Point(108, y + 6), Size = new Size(88, 34) };
        btnGuncelle.Click += BtnGuncelle_Click;

        var btnSil = new SimpleButton { Text = "Sil", Location = new Point(204, y + 6), Size = new Size(88, 34) };
        btnSil.Click += BtnSil_Click;

        var btnTemizle = new SimpleButton { Text = "Temizle", Location = new Point(300, y + 6), Size = new Size(88, 34) };
        btnTemizle.Click += (_, _) => FormuTemizle();

        pnlSag.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnTemizle });
        y += 50;

        btnAiOzet = new SimpleButton
        {
            Text = "AI Hasta Geçmişi Özeti Al",
            Location = new Point(12, y),
            Size = new Size(375, 34)
        };
        btnAiOzet.Click += BtnAiOzet_Click;
        pnlSag.Controls.Add(btnAiOzet);
        y += 38;

        var lblAiUyari = new LabelControl
        {
            Text = "Not: AI çıktıları yalnızca hekim değerlendirmesine yardımcı bilgilendirme amaçlıdır.",
            AutoSizeMode = LabelAutoSizeMode.None,
            Location = new Point(12, y),
            Size = new Size(375, 30)
        };
        lblAiUyari.Appearance.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
        lblAiUyari.Appearance.ForeColor = Color.DimGray;
        lblAiUyari.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        pnlSag.Controls.Add(lblAiUyari);
        y += 32;

        txtAiOzet = new MemoEdit
        {
            Location = new Point(12, y),
            Size = new Size(375, 150)
        };
        txtAiOzet.Properties.ReadOnly = true;
        pnlSag.Controls.Add(txtAiOzet);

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

    private void HastalariYukle()
    {
        try
        {
            _tumHastalar = _hastaService.TumHastalariGetir();
            gridHastalar.DataSource = _tumHastalar.Select(h => new
            {
                h.Id,
                h.TCKimlik,
                h.Ad,
                h.Soyad,
                h.Telefon,
                h.KanGrubu,
                h.Alerjiler,
                h.SigortaTuru
            }).ToList();
            GridUiHelper.GorunumuDuzenle(viewHastalar);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ViewHastalar_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
    {
        var idObj = viewHastalar.GetFocusedRowCellValue("Id");
        if (idObj == null)
        {
            return;
        }

        int id = Convert.ToInt32(idObj);
        var hasta = _tumHastalar.FirstOrDefault(h => h.Id == id);
        if (hasta == null)
        {
            return;
        }

        if (_seciliHastaId != hasta.Id)
        {
            _aiIstekNo++;
            txtAiOzet.Text = string.Empty;
        }

        _seciliHastaId = hasta.Id;
        txtTc.Text = hasta.TCKimlik;
        txtAd.Text = hasta.Ad;
        txtSoyad.Text = hasta.Soyad;
        txtTelefon.Text = hasta.Telefon;
        deDogumTarihi.DateTime = hasta.DogumTarihi > DateTime.MinValue ? hasta.DogumTarihi : DateTime.Today;
        cmbKanGrubu.SelectedItem = hasta.KanGrubu;
        cmbSigorta.SelectedItem = hasta.SigortaTuru;
        txtAlerjiler.Text = hasta.Alerjiler ?? string.Empty;
        txtKronik.Text = hasta.KronikHastaliklar ?? string.Empty;
    }

    private void BtnEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            var hasta = new Hasta
            {
                TCKimlik = txtTc.Text.Trim(),
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                DogumTarihi = deDogumTarihi.DateTime.Date,
                KanGrubu = cmbKanGrubu.SelectedItem?.ToString() ?? "A Rh+",
                SigortaTuru = cmbSigorta.SelectedItem?.ToString() ?? "SGK",
                Alerjiler = string.IsNullOrWhiteSpace(txtAlerjiler.Text) ? null : txtAlerjiler.Text.Trim(),
                KronikHastaliklar = string.IsNullOrWhiteSpace(txtKronik.Text) ? null : txtKronik.Text.Trim()
            };

            var sonuc = _hastaService.Ekle(hasta);
            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                HastalariYukle();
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
        if (!_seciliHastaId.HasValue)
        {
            XtraMessageBox.Show("Lütfen güncellemek için listeden bir hasta seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var hasta = new Hasta
            {
                Id = _seciliHastaId.Value,
                TCKimlik = txtTc.Text.Trim(),
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                DogumTarihi = deDogumTarihi.DateTime.Date,
                KanGrubu = cmbKanGrubu.SelectedItem?.ToString() ?? "A Rh+",
                SigortaTuru = cmbSigorta.SelectedItem?.ToString() ?? "SGK",
                Alerjiler = string.IsNullOrWhiteSpace(txtAlerjiler.Text) ? null : txtAlerjiler.Text.Trim(),
                KronikHastaliklar = string.IsNullOrWhiteSpace(txtKronik.Text) ? null : txtKronik.Text.Trim()
            };

            var sonuc = _hastaService.Guncelle(hasta);
            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                HastalariYukle();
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
            if (!_seciliHastaId.HasValue)
            {
                XtraMessageBox.Show("Lütfen silmek için listeden bir hasta seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show("Seçili hasta kaydını silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var sonuc = _hastaService.Sil(_seciliHastaId.Value);
            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                HastalariYukle();
                FormuTemizle();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Silme işlemi sırasında hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnAiOzet_Click(object? sender, EventArgs e)
    {
        if (!_seciliHastaId.HasValue)
        {
            XtraMessageBox.Show("Lütfen geçmiş özeti için bir hasta seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var hasta = _tumHastalar.FirstOrDefault(h => h.Id == _seciliHastaId.Value);
        if (hasta == null)
        {
            return;
        }

        int hedefHastaId = hasta.Id;
        int istekNo = ++_aiIstekNo;

        try
        {
            btnAiOzet.Enabled = false;
            txtAiOzet.Text = "Yapay zeka hasta geçmişini analiz ediyor...";

            var gecmis = _muayeneReceteService.HastaGecmisMuayeneleriniGetir(hasta.Id);
            string ozet = await _aiService.HastaGecmisiOzetleAsync(hasta, gecmis);

            if (IsDisposed || istekNo != _aiIstekNo || _seciliHastaId != hedefHastaId)
            {
                return;
            }

            txtAiOzet.Text = ozet;
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                XtraMessageBox.Show($"AI hasta özeti alınırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                btnAiOzet.Enabled = true;
            }
        }
    }

    private void FormuTemizle()
    {
        _seciliHastaId = null;
        _aiIstekNo++;
        txtTc.Text = string.Empty;
        txtAd.Text = string.Empty;
        txtSoyad.Text = string.Empty;
        txtTelefon.Text = string.Empty;
        deDogumTarihi.DateTime = DateTime.Today.AddYears(-30);
        cmbKanGrubu.SelectedIndex = 0;
        cmbSigorta.SelectedIndex = 0;
        txtAlerjiler.Text = string.Empty;
        txtKronik.Text = string.Empty;
        txtAiOzet.Text = string.Empty;
    }
}
