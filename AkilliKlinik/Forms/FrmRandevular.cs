using AkilliKlinik.Entities;
using AkilliKlinik.Interfaces;
using AkilliKlinik.Services;

namespace AkilliKlinik.Forms;

public class FrmRandevular : Form
{
    private readonly RandevuService _randevuService = new();
    private readonly HastaService _hastaService = new();
    private readonly DoktorService _doktorService = new();
    private readonly IKlinikAiService _aiService = new KlinikAiService();

    private DataGridView dgvRandevular = null!;
    private ComboBox cmbFiltreDoktor = null!;
    private DateTimePicker dtpFiltreTarih = null!;
    private CheckBox chkTarihFiltre = null!;

    private ComboBox cmbHasta = null!;
    private ComboBox cmbDoktor = null!;
    private DateTimePicker dtpTarih = null!;
    private ComboBox cmbSaat = null!;
    private TextBox txtSikayet = null!;
    private TextBox txtAiOneri = null!;
    private Button btnAiOner = null!;

    private List<Hasta> _hastalar = new();
    private List<Doktor> _doktorlar = new();

    public FrmRandevular()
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
            SplitterDistance = 580
        };

        var pnlFiltre = new Panel
        {
            Dock = DockStyle.Top,
            Height = 82,
            Padding = new Padding(6)
        };

        var lblFDoktor = new Label { Text = "Doktor:", Location = new Point(6, 11), Size = new Size(55, 24) };
        cmbFiltreDoktor = new ComboBox { Location = new Point(65, 8), Size = new Size(200, 26), DropDownStyle = ComboBoxStyle.DropDownList };

        chkTarihFiltre = new CheckBox { Text = "Tarih:", Location = new Point(275, 10), Size = new Size(65, 24) };
        dtpFiltreTarih = new DateTimePicker { Location = new Point(342, 8), Size = new Size(125, 26), Format = DateTimePickerFormat.Short };

        var btnFiltrele = new Button
        {
            Text = "Filtrele",
            Location = new Point(475, 7),
            Size = new Size(85, 28),
            BackColor = Color.FromArgb(41, 128, 185),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnFiltrele.Click += (_, _) => RandevulariYukle();

        var btnMuayeneyeAl = new Button
        {
            Text = "Muayeneye Al",
            Location = new Point(6, 44),
            Size = new Size(120, 30),
            BackColor = Color.FromArgb(230, 126, 34),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnMuayeneyeAl.Click += BtnMuayeneyeAl_Click;

        var btnIptalEt = new Button
        {
            Text = "Randevu İptal Et",
            Location = new Point(134, 44),
            Size = new Size(130, 30),
            BackColor = Color.FromArgb(192, 57, 43),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnIptalEt.Click += BtnIptalEt_Click;

        pnlFiltre.Controls.AddRange(new Control[]
        {
            lblFDoktor, cmbFiltreDoktor, chkTarihFiltre, dtpFiltreTarih, btnFiltrele, btnMuayeneyeAl, btnIptalEt
        });

        dgvRandevular = new DataGridView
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

        split.Panel1.Controls.Add(dgvRandevular);
        split.Panel1.Controls.Add(pnlFiltre);

        var pnlSag = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(12),
            BackColor = Color.White
        };

        var lblYeni = new Label
        {
            Text = "Yeni Randevu Oluştur",
            Location = new Point(12, 10),
            Size = new Size(360, 28),
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(26, 82, 118)
        };
        pnlSag.Controls.Add(lblYeni);

        int y = 46;

        pnlSag.Controls.Add(new Label { Text = "Hasta:", Location = new Point(12, y + 3), Size = new Size(100, 24) });
        cmbHasta = new ComboBox { Location = new Point(118, y), Size = new Size(255, 26), DropDownStyle = ComboBoxStyle.DropDownList };
        pnlSag.Controls.Add(cmbHasta);
        y += 36;

        pnlSag.Controls.Add(new Label { Text = "Doktor:", Location = new Point(12, y + 3), Size = new Size(100, 24) });
        cmbDoktor = new ComboBox { Location = new Point(118, y), Size = new Size(255, 26), DropDownStyle = ComboBoxStyle.DropDownList };
        pnlSag.Controls.Add(cmbDoktor);
        y += 36;

        pnlSag.Controls.Add(new Label { Text = "Tarih:", Location = new Point(12, y + 3), Size = new Size(100, 24) });
        dtpTarih = new DateTimePicker { Location = new Point(118, y), Size = new Size(140, 26), Format = DateTimePickerFormat.Short };
        pnlSag.Controls.Add(dtpTarih);

        cmbSaat = new ComboBox { Location = new Point(265, y), Size = new Size(108, 26), DropDownStyle = ComboBoxStyle.DropDownList };
        for (int saat = 9; saat < 17; saat++)
        {
            cmbSaat.Items.Add($"{saat:00}:00");
            cmbSaat.Items.Add($"{saat:00}:30");
        }
        cmbSaat.SelectedIndex = 0;
        pnlSag.Controls.Add(cmbSaat);
        y += 36;

        pnlSag.Controls.Add(new Label { Text = "Şikayet:", Location = new Point(12, y + 3), Size = new Size(100, 24) });
        txtSikayet = new TextBox { Location = new Point(118, y), Size = new Size(255, 65), Multiline = true, ScrollBars = ScrollBars.Vertical };
        pnlSag.Controls.Add(txtSikayet);
        y += 76;

        var btnOlustur = new Button
        {
            Text = "Randevu Oluştur",
            Location = new Point(12, y),
            Size = new Size(175, 36),
            BackColor = Color.FromArgb(39, 174, 96),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnOlustur.Click += BtnOlustur_Click;

        btnAiOner = new Button
        {
            Text = "AI Poliklinik / Ön Tanı",
            Location = new Point(195, y),
            Size = new Size(178, 36),
            BackColor = Color.FromArgb(142, 68, 173),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnAiOner.Click += BtnAiOner_Click;

        pnlSag.Controls.Add(btnOlustur);
        pnlSag.Controls.Add(btnAiOner);
        y += 46;

        pnlSag.Controls.Add(new Label
        {
            Text = "Yapay Zeka Asistan Önerisi:",
            Location = new Point(12, y),
            Size = new Size(250, 22),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
        });
        y += 26;

        txtAiOneri = new TextBox
        {
            Location = new Point(12, y),
            Size = new Size(361, 180),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.FromArgb(248, 249, 250)
        };
        pnlSag.Controls.Add(txtAiOneri);

        split.Panel2.Controls.Add(pnlSag);
        Controls.Add(split);
    }

    private void VerileriYukle()
    {
        try
        {
            _hastalar = _hastaService.TumHastalariGetir();
            _doktorlar = _doktorService.TumDoktorlariGetir();

            cmbHasta.DataSource = _hastalar.Select(h => new { h.Id, Ad = $"{h.TamAd} ({h.TCKimlik})" }).ToList();
            cmbHasta.DisplayMember = "Ad";
            cmbHasta.ValueMember = "Id";

            cmbDoktor.DataSource = _doktorlar.Select(d => new { d.Id, Ad = $"{d.Unvan} {d.TamAd} - {d.Brans}" }).ToList();
            cmbDoktor.DisplayMember = "Ad";
            cmbDoktor.ValueMember = "Id";

            var filtreListe = new List<object> { new { Id = 0, Ad = "Tüm Doktorlar" } };
            filtreListe.AddRange(_doktorlar.Select(d => (object)new { d.Id, Ad = $"{d.Unvan} {d.TamAd}" }));
            cmbFiltreDoktor.DataSource = filtreListe;
            cmbFiltreDoktor.DisplayMember = "Ad";
            cmbFiltreDoktor.ValueMember = "Id";

            if (AuthService.AktifKullanici?.Rol == KullaniciRolu.Doktor && AuthService.AktifKullanici.DoktorId.HasValue)
            {
                cmbFiltreDoktor.SelectedValue = AuthService.AktifKullanici.DoktorId.Value;
                cmbFiltreDoktor.Enabled = false;
            }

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
            int seciliDoktor = cmbFiltreDoktor.SelectedValue is int dId ? dId : 0;
            int? doktorId = seciliDoktor > 0 ? seciliDoktor : null;
            DateTime? tarih = chkTarihFiltre.Checked ? dtpFiltreTarih.Value.Date : null;

            var randevular = _randevuService.RandevulariFiltrele(doktorId, tarih);
            dgvRandevular.DataSource = randevular.Select(r => new
            {
                r.Id,
                Tarih = r.RandevuTarihi.ToString("dd.MM.yyyy HH:mm"),
                Hasta = r.Hasta?.TamAd ?? string.Empty,
                Doktor = r.Doktor != null ? $"{r.Doktor.Unvan} {r.Doktor.TamAd}" : string.Empty,
                Brans = r.Doktor?.Brans ?? string.Empty,
                r.Sikayet,
                Durum = r.Durum.ToString()
            }).ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnOlustur_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!_hastalar.Any() || !_doktorlar.Any() || cmbHasta.SelectedValue == null || cmbDoktor.SelectedValue == null)
            {
                MessageBox.Show("Randevu oluşturmak için sistemde en az bir hasta ve doktor seçili olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string saatMetni = cmbSaat.SelectedItem?.ToString() ?? "09:00";
            var saatParcalari = saatMetni.Split(':');
            DateTime randevuTarihi = dtpTarih.Value.Date
                .AddHours(int.Parse(saatParcalari[0]))
                .AddMinutes(int.Parse(saatParcalari[1]));

            var randevu = new Randevu
            {
                HastaId = Convert.ToInt32(cmbHasta.SelectedValue),
                DoktorId = Convert.ToInt32(cmbDoktor.SelectedValue),
                RandevuTarihi = randevuTarihi,
                Sikayet = string.IsNullOrWhiteSpace(txtSikayet.Text) ? null : txtSikayet.Text.Trim()
            };

            var sonuc = _randevuService.RandevuOlustur(randevu);
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Çakışma Uyarısı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                txtSikayet.Clear();
                RandevulariYukle();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Randevu oluşturulurken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnMuayeneyeAl_Click(object? sender, EventArgs e)
    {
        try
        {
            if (dgvRandevular.CurrentRow == null || dgvRandevular.CurrentRow.Cells["Id"].Value == null)
            {
                MessageBox.Show("Lütfen bir randevu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvRandevular.CurrentRow.Cells["Id"].Value);
            var sonuc = _randevuService.DurumGuncelle(id, RandevuDurumu.Muayenede);
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            RandevulariYukle();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Randevu durumu güncellenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnIptalEt_Click(object? sender, EventArgs e)
    {
        try
        {
            if (dgvRandevular.CurrentRow == null || dgvRandevular.CurrentRow.Cells["Id"].Value == null)
            {
                MessageBox.Show("Lütfen iptal etmek için bir randevu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvRandevular.CurrentRow.Cells["Id"].Value);
            var sonuc = _randevuService.RandevuIptalEt(id);
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            RandevulariYukle();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Randevu iptal edilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnAiOner_Click(object? sender, EventArgs e)
    {
        if (cmbHasta.SelectedValue == null)
        {
            MessageBox.Show("Lütfen önce bir hasta seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int hastaId = Convert.ToInt32(cmbHasta.SelectedValue);
        var hasta = _hastalar.FirstOrDefault(h => h.Id == hastaId);
        if (hasta == null)
        {
            return;
        }

        try
        {
            btnAiOner.Enabled = false;
            txtAiOneri.Text = "Yapay zeka poliklinik ve ön tanı önerisi hazırlıyor...";

            string oneri = await _aiService.PoliklinikVeOnTaniOnerAsync(
                txtSikayet.Text.Trim(),
                hasta.DogumTarihi,
                hasta.KronikHastaliklar ?? string.Empty);

            txtAiOneri.Text = oneri;
        }
        catch (Exception ex)
        {
            txtAiOneri.Text = $"Hata: {ex.Message}";
        }
        finally
        {
            btnAiOner.Enabled = true;
        }
    }
}

