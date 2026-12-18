using AkilliKlinik.Entities;
using AkilliKlinik.Interfaces;
using AkilliKlinik.Services;

namespace AkilliKlinik.Forms;

public class FrmMuayeneRecete : Form
{
    private readonly RandevuService _randevuService = new();
    private readonly MuayeneReceteService _muayeneReceteService = new();
    private readonly IKlinikAiService _aiService = new KlinikAiService();

    private DataGridView dgvAktifRandevular = null!;
    private Label lblHastaOzet = null!;
    private Label lblAlerjiUyari = null!;
    private TextBox txtTaniKodu = null!;
    private TextBox txtTeshis = null!;
    private TextBox txtDoktorNotu = null!;

    private ComboBox cmbIlac = null!;
    private TextBox txtDoz = null!;
    private TextBox txtKullanim = null!;
    private NumericUpDown numAdet = null!;
    private NumericUpDown numSureGun = null!;
    private DataGridView dgvReceteIlaclari = null!;
    private TextBox txtReceteAciklama = null!;
    private TextBox txtAiSonuc = null!;
    private Button btnAiAnaliz = null!;
    private Button btnAiGecmis = null!;

    private List<Randevu> _aktifRandevular = new();
    private List<Ilac> _tumIlaclar = new();
    private readonly List<ReceteDetay> _secilenDetaylar = new();
    private Randevu? _seciliRandevu;

    public FrmMuayeneRecete()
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
            SplitterDistance = 380
        };

        var pnlSolUst = new Panel { Dock = DockStyle.Top, Height = 38, Padding = new Padding(4) };
        var lblSolBaslik = new Label
        {
            Text = "Bekleyen / Muayenedeki Randevular",
            Dock = DockStyle.Left,
            Width = 260,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        var btnYenile = new Button
        {
            Text = "Yenile",
            Dock = DockStyle.Right,
            Width = 80,
            BackColor = Color.FromArgb(41, 128, 185),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnYenile.Click += (_, _) => RandevulariYukle();
        pnlSolUst.Controls.Add(btnYenile);
        pnlSolUst.Controls.Add(lblSolBaslik);

        dgvAktifRandevular = new DataGridView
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
        dgvAktifRandevular.SelectionChanged += DgvAktifRandevular_SelectionChanged;

        split.Panel1.Controls.Add(dgvAktifRandevular);
        split.Panel1.Controls.Add(pnlSolUst);

        var pnlSag = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(12),
            BackColor = Color.White
        };

        lblHastaOzet = new Label
        {
            Text = "Lütfen sol listeden bir randevu seçiniz.",
            Location = new Point(12, 10),
            Size = new Size(640, 26),
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(26, 82, 118)
        };

        lblAlerjiUyari = new Label
        {
            Text = string.Empty,
            Location = new Point(12, 38),
            Size = new Size(640, 24),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.Firebrick
        };

        int y = 68;
        pnlSag.Controls.Add(new Label { Text = "Tanı Kodu (ICD):", Location = new Point(12, y + 3), Size = new Size(115, 24) });
        txtTaniKodu = new TextBox { Location = new Point(132, y), Size = new Size(150, 26) };
        pnlSag.Controls.Add(txtTaniKodu);

        pnlSag.Controls.Add(new Label { Text = "Teşhis:", Location = new Point(295, y + 3), Size = new Size(60, 24) });
        txtTeshis = new TextBox { Location = new Point(360, y), Size = new Size(290, 26) };
        pnlSag.Controls.Add(txtTeshis);
        y += 34;

        pnlSag.Controls.Add(new Label { Text = "Doktor Notu:", Location = new Point(12, y + 3), Size = new Size(115, 24) });
        txtDoktorNotu = new TextBox { Location = new Point(132, y), Size = new Size(518, 48), Multiline = true, ScrollBars = ScrollBars.Vertical };
        pnlSag.Controls.Add(txtDoktorNotu);
        y += 58;

        pnlSag.Controls.Add(new Label
        {
            Text = "Reçete İlaç Ekleme",
            Location = new Point(12, y),
            Size = new Size(200, 24),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(44, 62, 80)
        });
        y += 28;

        pnlSag.Controls.Add(new Label { Text = "İlaç:", Location = new Point(12, y + 3), Size = new Size(45, 24) });
        cmbIlac = new ComboBox { Location = new Point(60, y), Size = new Size(240, 26), DropDownStyle = ComboBoxStyle.DropDownList };
        pnlSag.Controls.Add(cmbIlac);

        pnlSag.Controls.Add(new Label { Text = "Doz:", Location = new Point(310, y + 3), Size = new Size(40, 24) });
        txtDoz = new TextBox { Location = new Point(352, y), Size = new Size(90, 26), Text = "2x1" };
        pnlSag.Controls.Add(txtDoz);

        pnlSag.Controls.Add(new Label { Text = "Kullanım:", Location = new Point(450, y + 3), Size = new Size(65, 24) });
        txtKullanim = new TextBox { Location = new Point(518, y), Size = new Size(132, 26), Text = "Tok karnına" };
        pnlSag.Controls.Add(txtKullanim);
        y += 34;

        pnlSag.Controls.Add(new Label { Text = "Adet:", Location = new Point(12, y + 3), Size = new Size(45, 24) });
        numAdet = new NumericUpDown { Location = new Point(60, y), Size = new Size(70, 26), Minimum = 1, Maximum = 20, Value = 1 };
        pnlSag.Controls.Add(numAdet);

        pnlSag.Controls.Add(new Label { Text = "Süre (Gün):", Location = new Point(145, y + 3), Size = new Size(80, 24) });
        numSureGun = new NumericUpDown { Location = new Point(228, y), Size = new Size(70, 26), Minimum = 1, Maximum = 90, Value = 7 };
        pnlSag.Controls.Add(numSureGun);

        var btnIlacEkle = new Button
        {
            Text = "İlaç Ekle (Alerji Kontrolü)",
            Location = new Point(310, y - 2),
            Size = new Size(195, 30),
            BackColor = Color.FromArgb(41, 128, 185),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnIlacEkle.Click += BtnIlacEkle_Click;
        pnlSag.Controls.Add(btnIlacEkle);

        var btnIlacCikar = new Button
        {
            Text = "Seçileni Çıkar",
            Location = new Point(515, y - 2),
            Size = new Size(135, 30),
            BackColor = Color.FromArgb(192, 57, 43),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnIlacCikar.Click += BtnIlacCikar_Click;
        pnlSag.Controls.Add(btnIlacCikar);
        y += 38;

        dgvReceteIlaclari = new DataGridView
        {
            Location = new Point(12, y),
            Size = new Size(638, 120),
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Color.White
        };
        pnlSag.Controls.Add(dgvReceteIlaclari);
        y += 128;

        pnlSag.Controls.Add(new Label { Text = "Reçete Açıklama:", Location = new Point(12, y + 3), Size = new Size(115, 24) });
        txtReceteAciklama = new TextBox { Location = new Point(132, y), Size = new Size(518, 26) };
        pnlSag.Controls.Add(txtReceteAciklama);
        y += 36;

        var btnKaydet = new Button
        {
            Text = "Muayene ve Reçeteyi Kaydet",
            Location = new Point(12, y),
            Size = new Size(215, 36),
            BackColor = Color.FromArgb(39, 174, 96),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnKaydet.Click += BtnKaydet_Click;

        btnAiAnaliz = new Button
        {
            Text = "AI İlaç & Alerji Analizi",
            Location = new Point(236, y),
            Size = new Size(200, 36),
            BackColor = Color.FromArgb(142, 68, 173),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnAiAnaliz.Click += BtnAiAnaliz_Click;

        btnAiGecmis = new Button
        {
            Text = "AI Hasta Geçmişi",
            Location = new Point(445, y),
            Size = new Size(205, 36),
            BackColor = Color.FromArgb(52, 73, 94),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnAiGecmis.Click += BtnAiGecmis_Click;

        pnlSag.Controls.AddRange(new Control[] { lblHastaOzet, lblAlerjiUyari, btnKaydet, btnAiAnaliz, btnAiGecmis });
        y += 44;

        txtAiSonuc = new TextBox
        {
            Location = new Point(12, y),
            Size = new Size(638, 125),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.FromArgb(248, 249, 250)
        };
        pnlSag.Controls.Add(txtAiSonuc);

        split.Panel2.Controls.Add(pnlSag);
        Controls.Add(split);
    }

    private void VerileriYukle()
    {
        try
        {
            _tumIlaclar = _muayeneReceteService.TumIlaclariGetir();
            cmbIlac.DataSource = _tumIlaclar.Select(i => new { i.Id, Ad = $"{i.Ad} - {i.EtkenMadde}" }).ToList();
            cmbIlac.DisplayMember = "Ad";
            cmbIlac.ValueMember = "Id";

            RandevulariYukle();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RandevulariYukle()
    {
        try
        {
            int? doktorId = AuthService.AktifKullanici?.Rol == KullaniciRolu.Doktor
                ? AuthService.AktifKullanici.DoktorId
                : null;

            var tumu = _randevuService.RandevulariFiltrele(doktorId);
            _aktifRandevular = tumu
                .Where(r => r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Muayenede)
                .ToList();

            dgvAktifRandevular.DataSource = _aktifRandevular.Select(r => new
            {
                r.Id,
                Tarih = r.RandevuTarihi.ToString("dd.MM HH:mm"),
                Hasta = r.Hasta?.TamAd ?? string.Empty,
                Durum = r.Durum.ToString()
            }).ToList();

            if (!_aktifRandevular.Any())
            {
                _seciliRandevu = null;
                lblHastaOzet.Text = "Bekleyen veya muayenede randevu bulunmamaktadır.";
                lblAlerjiUyari.Text = string.Empty;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvAktifRandevular_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvAktifRandevular.CurrentRow == null || dgvAktifRandevular.CurrentRow.Cells["Id"].Value == null)
        {
            return;
        }

        int id = Convert.ToInt32(dgvAktifRandevular.CurrentRow.Cells["Id"].Value);
        _seciliRandevu = _aktifRandevular.FirstOrDefault(r => r.Id == id);

        if (_seciliRandevu?.Hasta == null)
        {
            return;
        }

        var hasta = _seciliRandevu.Hasta;
        lblHastaOzet.Text = $"Hasta: {hasta.TamAd} | Kan Grubu: {hasta.KanGrubu} | Şikayet: {_seciliRandevu.Sikayet ?? "-"}";
        lblAlerjiUyari.Text = string.IsNullOrWhiteSpace(hasta.Alerjiler)
            ? "Bilinen Alerji: Yok"
            : $"ALERJİ UYARISI: {hasta.Alerjiler}";
    }

    private void BtnIlacEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_seciliRandevu?.Hasta == null)
            {
                MessageBox.Show("Lütfen önce bir randevu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_tumIlaclar.Any() || cmbIlac.SelectedValue == null)
            {
                MessageBox.Show("Sistemde eklenebilecek ilaç kaydı bulunmamaktadır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ilacId = Convert.ToInt32(cmbIlac.SelectedValue);
            var ilac = _tumIlaclar.FirstOrDefault(i => i.Id == ilacId);
            if (ilac == null)
            {
                return;
            }

            string alerjiUyarisi = _muayeneReceteService.AlerjiKontroluYap(_seciliRandevu.Hasta, new[] { ilac });
            if (!string.IsNullOrWhiteSpace(alerjiUyarisi))
            {
                var karar = MessageBox.Show(
                    $"{alerjiUyarisi}\n\nYine de bu ilacı reçeteye eklemek istiyor musunuz?",
                    "İlaç - Alerji Uyarısı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (karar != DialogResult.Yes)
                {
                    return;
                }
            }

            _secilenDetaylar.Add(new ReceteDetay
            {
                IlacId = ilac.Id,
                Ilac = ilac,
                Doz = txtDoz.Text.Trim(),
                KullanimSekli = txtKullanim.Text.Trim(),
                Adet = (int)numAdet.Value,
                SureGun = (int)numSureGun.Value
            });

            ReceteTablosunuYenile();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"İlaç eklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnIlacCikar_Click(object? sender, EventArgs e)
    {
        if (dgvReceteIlaclari.CurrentRow == null)
        {
            return;
        }

        int index = dgvReceteIlaclari.CurrentRow.Index;
        if (index >= 0 && index < _secilenDetaylar.Count)
        {
            _secilenDetaylar.RemoveAt(index);
            ReceteTablosunuYenile();
        }
    }

    private void ReceteTablosunuYenile()
    {
        dgvReceteIlaclari.DataSource = null;
        dgvReceteIlaclari.DataSource = _secilenDetaylar.Select(d => new
        {
            Ilac = d.Ilac?.Ad ?? string.Empty,
            EtkenMadde = d.Ilac?.EtkenMadde ?? string.Empty,
            d.Doz,
            d.KullanimSekli,
            d.Adet,
            d.SureGun
        }).ToList();
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_seciliRandevu == null)
            {
                MessageBox.Show("Lütfen muayene edilecek randevuyu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTeshis.Text))
            {
                MessageBox.Show("Lütfen teşhis bilgisini giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var muayene = new Muayene
            {
                RandevuId = _seciliRandevu.Id,
                TaniKodu = txtTaniKodu.Text.Trim(),
                Teshis = txtTeshis.Text.Trim(),
                DoktorNotu = string.IsNullOrWhiteSpace(txtDoktorNotu.Text) ? null : txtDoktorNotu.Text.Trim()
            };

            var sonuc = _muayeneReceteService.MuayeneVeReceteKaydet(
                muayene,
                _secilenDetaylar,
                string.IsNullOrWhiteSpace(txtReceteAciklama.Text) ? null : txtReceteAciklama.Text.Trim());

            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                txtTaniKodu.Clear();
                txtTeshis.Clear();
                txtDoktorNotu.Clear();
                txtReceteAciklama.Clear();
                _secilenDetaylar.Clear();
                ReceteTablosunuYenile();
                RandevulariYukle();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Muayene ve reçete kaydedilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnAiAnaliz_Click(object? sender, EventArgs e)
    {
        if (_seciliRandevu?.Hasta == null)
        {
            MessageBox.Show("Lütfen önce bir randevu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var ilaclar = _secilenDetaylar
            .Where(d => d.Ilac != null)
            .Select(d => d.Ilac!)
            .ToList();

        if (!ilaclar.Any())
        {
            MessageBox.Show("Analiz için reçete listesine en az bir ilaç ekleyiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            btnAiAnaliz.Enabled = false;
            txtAiSonuc.Text = "Yapay zeka ilaç-alerji ve etkileşim analizi yapıyor...";

            string analiz = await _aiService.IlacAlerjiVeEtkilesimAnaliziAsync(_seciliRandevu.Hasta, ilaclar);
            txtAiSonuc.Text = analiz;
        }
        catch (Exception ex)
        {
            txtAiSonuc.Text = $"Hata: {ex.Message}";
        }
        finally
        {
            btnAiAnaliz.Enabled = true;
        }
    }

    private async void BtnAiGecmis_Click(object? sender, EventArgs e)
    {
        if (_seciliRandevu?.Hasta == null)
        {
            MessageBox.Show("Lütfen önce bir randevu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            btnAiGecmis.Enabled = false;
            txtAiSonuc.Text = "Yapay zeka hasta geçmişini özetliyor...";

            var gecmis = _muayeneReceteService.HastaGecmisMuayeneleriniGetir(_seciliRandevu.Hasta.Id);
            string ozet = await _aiService.HastaGecmisiOzetleAsync(_seciliRandevu.Hasta, gecmis);
            txtAiSonuc.Text = ozet;
        }
        catch (Exception ex)
        {
            txtAiSonuc.Text = $"Hata: {ex.Message}";
        }
        finally
        {
            btnAiGecmis.Enabled = true;
        }
    }
}

