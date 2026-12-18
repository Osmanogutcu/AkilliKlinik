using AkilliKlinik.Entities;
using AkilliKlinik.Interfaces;
using AkilliKlinik.Services;

namespace AkilliKlinik.Forms;

public class FrmHastalar : Form
{
    private readonly HastaService _hastaService = new();
    private readonly MuayeneReceteService _muayeneReceteService = new();
    private readonly IKlinikAiService _aiService = new KlinikAiService();

    private DataGridView dgvHastalar = null!;
    private TextBox txtAra = null!;
    private TextBox txtTc = null!;
    private TextBox txtAd = null!;
    private TextBox txtSoyad = null!;
    private TextBox txtTelefon = null!;
    private DateTimePicker dtpDogumTarihi = null!;
    private ComboBox cmbKanGrubu = null!;
    private ComboBox cmbSigorta = null!;
    private TextBox txtAlerjiler = null!;
    private TextBox txtKronik = null!;
    private TextBox txtAiOzet = null!;
    private Button btnAiOzet = null!;

    private int? _seciliHastaId;
    private List<Hasta> _tumHastalar = new();

    public FrmHastalar()
    {
        InitializeLayout();
        HastalariYukle();
    }

    private void InitializeLayout()
    {
        BackColor = Color.FromArgb(242, 245, 249);
        Font = new Font("Segoe UI", 9.5F);

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 560
        };

        var pnlSolUst = new Panel
        {
            Dock = DockStyle.Top,
            Height = 44,
            Padding = new Padding(4)
        };

        var lblAra = new Label
        {
            Text = "Ara (Ad / TC):",
            Location = new Point(6, 11),
            Size = new Size(95, 24)
        };

        txtAra = new TextBox
        {
            Location = new Point(105, 8),
            Size = new Size(260, 26)
        };
        txtAra.TextChanged += (_, _) => ListeFiltrele();

        pnlSolUst.Controls.Add(lblAra);
        pnlSolUst.Controls.Add(txtAra);

        dgvHastalar = new DataGridView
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
        dgvHastalar.SelectionChanged += DgvHastalar_SelectionChanged;

        split.Panel1.Controls.Add(dgvHastalar);
        split.Panel1.Controls.Add(pnlSolUst);

        var pnlSag = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(12),
            BackColor = Color.White
        };

        int y = 12;
        txtTc = FormAlaniEkle(pnlSag, "TC Kimlik No:", ref y);
        txtTc.MaxLength = 11;
        txtAd = FormAlaniEkle(pnlSag, "Ad:", ref y);
        txtSoyad = FormAlaniEkle(pnlSag, "Soyad:", ref y);
        txtTelefon = FormAlaniEkle(pnlSag, "Telefon:", ref y);

        var lblDogum = new Label { Text = "Doğum Tarihi:", Location = new Point(12, y + 3), Size = new Size(125, 24) };
        dtpDogumTarihi = new DateTimePicker { Location = new Point(142, y), Size = new Size(240, 26), Format = DateTimePickerFormat.Short };
        pnlSag.Controls.Add(lblDogum);
        pnlSag.Controls.Add(dtpDogumTarihi);
        y += 34;

        var lblKan = new Label { Text = "Kan Grubu:", Location = new Point(12, y + 3), Size = new Size(125, 24) };
        cmbKanGrubu = new ComboBox { Location = new Point(142, y), Size = new Size(240, 26), DropDownStyle = ComboBoxStyle.DropDownList };
        cmbKanGrubu.Items.AddRange(new object[] { "A Rh+", "A Rh-", "B Rh+", "B Rh-", "AB Rh+", "AB Rh-", "0 Rh+", "0 Rh-" });
        cmbKanGrubu.SelectedIndex = 0;
        pnlSag.Controls.Add(lblKan);
        pnlSag.Controls.Add(cmbKanGrubu);
        y += 34;

        var lblSigorta = new Label { Text = "Sigorta Türü:", Location = new Point(12, y + 3), Size = new Size(125, 24) };
        cmbSigorta = new ComboBox { Location = new Point(142, y), Size = new Size(240, 26), DropDownStyle = ComboBoxStyle.DropDownList };
        cmbSigorta.Items.AddRange(new object[] { "SGK", "Özel Sigorta", "Tamamlayıcı Sigorta", "Ücretli" });
        cmbSigorta.SelectedIndex = 0;
        pnlSag.Controls.Add(lblSigorta);
        pnlSag.Controls.Add(cmbSigorta);
        y += 34;

        txtAlerjiler = FormAlaniEkle(pnlSag, "Alerjiler:", ref y);
        txtKronik = FormAlaniEkle(pnlSag, "Kronik Hastalıklar:", ref y);

        var btnEkle = ButonOlustur("Ekle", new Point(12, y + 6), Color.FromArgb(39, 174, 96));
        btnEkle.Click += BtnEkle_Click;

        var btnGuncelle = ButonOlustur("Güncelle", new Point(108, y + 6), Color.FromArgb(41, 128, 185));
        btnGuncelle.Click += BtnGuncelle_Click;

        var btnSil = ButonOlustur("Sil", new Point(204, y + 6), Color.FromArgb(192, 57, 43));
        btnSil.Click += BtnSil_Click;

        var btnTemizle = ButonOlustur("Temizle", new Point(300, y + 6), Color.FromArgb(127, 140, 141));
        btnTemizle.Click += (_, _) => FormuTemizle();

        pnlSag.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnTemizle });
        y += 50;

        btnAiOzet = new Button
        {
            Text = "AI Hasta Geçmişi Özeti Al",
            Location = new Point(12, y),
            Size = new Size(370, 34),
            BackColor = Color.FromArgb(142, 68, 173),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnAiOzet.Click += BtnAiOzet_Click;
        pnlSag.Controls.Add(btnAiOzet);
        y += 42;

        txtAiOzet = new TextBox
        {
            Location = new Point(12, y),
            Size = new Size(370, 140),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.FromArgb(248, 249, 250)
        };
        pnlSag.Controls.Add(txtAiOzet);

        split.Panel2.Controls.Add(pnlSag);
        Controls.Add(split);
    }

    private TextBox FormAlaniEkle(Panel panel, string etiket, ref int y)
    {
        var lbl = new Label { Text = etiket, Location = new Point(12, y + 3), Size = new Size(125, 24) };
        var txt = new TextBox { Location = new Point(142, y), Size = new Size(240, 26) };
        panel.Controls.Add(lbl);
        panel.Controls.Add(txt);
        y += 34;
        return txt;
    }

    private Button ButonOlustur(string metin, Point konum, Color renk)
    {
        return new Button
        {
            Text = metin,
            Location = konum,
            Size = new Size(88, 34),
            BackColor = renk,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
    }

    private void HastalariYukle()
    {
        try
        {
            _tumHastalar = _hastaService.TumHastalariGetir();
            ListeFiltrele();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ListeFiltrele()
    {
        string aranan = txtAra.Text.Trim().ToLower();
        var filtreli = string.IsNullOrWhiteSpace(aranan)
            ? _tumHastalar
            : _tumHastalar.Where(h =>
                h.TamAd.ToLower().Contains(aranan) ||
                h.TCKimlik.Contains(aranan)).ToList();

        dgvHastalar.DataSource = filtreli.Select(h => new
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
    }

    private void DgvHastalar_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvHastalar.CurrentRow == null || dgvHastalar.CurrentRow.Cells["Id"].Value == null)
        {
            return;
        }

        int id = Convert.ToInt32(dgvHastalar.CurrentRow.Cells["Id"].Value);
        var hasta = _tumHastalar.FirstOrDefault(h => h.Id == id);
        if (hasta == null)
        {
            return;
        }

        _seciliHastaId = hasta.Id;
        txtTc.Text = hasta.TCKimlik;
        txtAd.Text = hasta.Ad;
        txtSoyad.Text = hasta.Soyad;
        txtTelefon.Text = hasta.Telefon;
        dtpDogumTarihi.Value = hasta.DogumTarihi >= dtpDogumTarihi.MinDate ? hasta.DogumTarihi : DateTime.Today;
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
                DogumTarihi = dtpDogumTarihi.Value.Date,
                KanGrubu = cmbKanGrubu.SelectedItem?.ToString() ?? "A Rh+",
                SigortaTuru = cmbSigorta.SelectedItem?.ToString() ?? "SGK",
                Alerjiler = string.IsNullOrWhiteSpace(txtAlerjiler.Text) ? null : txtAlerjiler.Text.Trim(),
                KronikHastaliklar = string.IsNullOrWhiteSpace(txtKronik.Text) ? null : txtKronik.Text.Trim()
            };

            var sonuc = _hastaService.Ekle(hasta);
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                HastalariYukle();
                FormuTemizle();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnGuncelle_Click(object? sender, EventArgs e)
    {
        if (!_seciliHastaId.HasValue)
        {
            MessageBox.Show("Lütfen güncellemek için listeden bir hasta seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                DogumTarihi = dtpDogumTarihi.Value.Date,
                KanGrubu = cmbKanGrubu.SelectedItem?.ToString() ?? "A Rh+",
                SigortaTuru = cmbSigorta.SelectedItem?.ToString() ?? "SGK",
                Alerjiler = string.IsNullOrWhiteSpace(txtAlerjiler.Text) ? null : txtAlerjiler.Text.Trim(),
                KronikHastaliklar = string.IsNullOrWhiteSpace(txtKronik.Text) ? null : txtKronik.Text.Trim()
            };

            var sonuc = _hastaService.Guncelle(hasta);
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                HastalariYukle();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnSil_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!_seciliHastaId.HasValue)
            {
                MessageBox.Show("Lütfen silmek için listeden bir hasta seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili hasta kaydını silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var sonuc = _hastaService.Sil(_seciliHastaId.Value);
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                HastalariYukle();
                FormuTemizle();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Silme işlemi sırasında hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnAiOzet_Click(object? sender, EventArgs e)
    {
        if (!_seciliHastaId.HasValue)
        {
            MessageBox.Show("Lütfen geçmiş özeti için bir hasta seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var hasta = _tumHastalar.FirstOrDefault(h => h.Id == _seciliHastaId.Value);
        if (hasta == null)
        {
            return;
        }

        try
        {
            btnAiOzet.Enabled = false;
            txtAiOzet.Text = "Yapay zeka hasta geçmişini analiz ediyor...";

            var gecmis = _muayeneReceteService.HastaGecmisMuayeneleriniGetir(hasta.Id);
            string ozet = await _aiService.HastaGecmisiOzetleAsync(hasta, gecmis);
            txtAiOzet.Text = ozet;
        }
        catch (Exception ex)
        {
            txtAiOzet.Text = $"Hata: {ex.Message}";
        }
        finally
        {
            btnAiOzet.Enabled = true;
        }
    }

    private void FormuTemizle()
    {
        _seciliHastaId = null;
        txtTc.Clear();
        txtAd.Clear();
        txtSoyad.Clear();
        txtTelefon.Clear();
        dtpDogumTarihi.Value = DateTime.Today.AddYears(-30);
        cmbKanGrubu.SelectedIndex = 0;
        cmbSigorta.SelectedIndex = 0;
        txtAlerjiler.Clear();
        txtKronik.Clear();
        txtAiOzet.Clear();
    }
}

