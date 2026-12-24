using System.Text.Json;
using AkilliKlinik.Entities;
using AkilliKlinik.Interfaces;
using AkilliKlinik.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliKlinik.Forms;

public class FrmRandevular : XtraForm
{
    private readonly RandevuService _randevuService = new();
    private readonly HastaService _hastaService = new();
    private readonly DoktorService _doktorService = new();
    private readonly IKlinikAiService _aiService = new KlinikAiService();

    private GridControl gridRandevular = null!;
    private GridView viewRandevular = null!;
    private LookUpEdit lueFiltreDoktor = null!;
    private ComboBoxEdit cmbFiltreDurum = null!;
    private DateEdit deFiltreTarih = null!;
    private CheckEdit chkTarihFiltre = null!;
    private TextEdit txtDogalDilFiltre = null!;
    private SimpleButton btnAiFiltrele = null!;

    private LookUpEdit lueHasta = null!;
    private LookUpEdit lueDoktor = null!;
    private DateEdit deTarih = null!;
    private ComboBoxEdit cmbSaat = null!;
    private MemoEdit txtSikayet = null!;
    private MemoEdit txtAiOneri = null!;
    private SimpleButton btnAiOner = null!;

    private List<Hasta> _hastalar = new();
    private List<Doktor> _doktorlar = new();
    private string? _aiBransFiltre;
    private string? _aiDoktorAdFiltre;
    private int _aiOneriIstekNo;

    public FrmRandevular()
    {
        InitializeLayout();
        VerileriYukle();
    }

    private void InitializeLayout()
    {
        Text = "Randevu İşlemleri";

        var split = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            Horizontal = true,
            SplitterPosition = 680
        };

        var pnlFiltre = new PanelControl
        {
            Dock = DockStyle.Top,
            Height = 122,
            Padding = new Padding(6)
        };

        pnlFiltre.Controls.Add(new LabelControl { Text = "Doktor:", Location = new Point(8, 12) });
        lueFiltreDoktor = new LookUpEdit { Location = new Point(58, 8), Size = new Size(175, 26) };
        pnlFiltre.Controls.Add(lueFiltreDoktor);

        pnlFiltre.Controls.Add(new LabelControl { Text = "Durum:", Location = new Point(242, 12) });
        cmbFiltreDurum = new ComboBoxEdit { Location = new Point(290, 8), Size = new Size(118, 26) };
        cmbFiltreDurum.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        cmbFiltreDurum.Properties.Items.AddRange(new object[] { "Tümü", "Bekliyor", "Muayenede", "Tamamlandı", "İptal Edildi" });
        cmbFiltreDurum.SelectedIndex = 0;
        pnlFiltre.Controls.Add(cmbFiltreDurum);

        chkTarihFiltre = new CheckEdit { Text = "Tarih:", Location = new Point(416, 10), Size = new Size(60, 22) };
        deFiltreTarih = new DateEdit { Location = new Point(478, 8), Size = new Size(105, 26), DateTime = DateTime.Today };
        pnlFiltre.Controls.Add(chkTarihFiltre);
        pnlFiltre.Controls.Add(deFiltreTarih);

        var btnFiltrele = new SimpleButton { Text = "Filtrele", Location = new Point(590, 7), Size = new Size(78, 28) };
        btnFiltrele.Click += (_, _) =>
        {
            _aiBransFiltre = null;
            _aiDoktorAdFiltre = null;
            RandevulariYukle();
        };
        pnlFiltre.Controls.Add(btnFiltrele);

        txtDogalDilFiltre = new TextEdit
        {
            Location = new Point(8, 44),
            Size = new Size(415, 28)
        };
        txtDogalDilFiltre.Properties.NullValuePrompt = "AI doğal dil arama (ör: Bugün Kardiyoloji bekleyen randevular)...";
        txtDogalDilFiltre.Properties.NullValuePromptShowForEmptyValue = true;
        txtDogalDilFiltre.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnAiFiltrele_Click(s, EventArgs.Empty);
            }
        };
        pnlFiltre.Controls.Add(txtDogalDilFiltre);

        btnAiFiltrele = new SimpleButton { Text = "AI ile Filtrele", Location = new Point(430, 43), Size = new Size(125, 28) };
        btnAiFiltrele.Click += BtnAiFiltrele_Click;
        pnlFiltre.Controls.Add(btnAiFiltrele);

        var btnSifirla = new SimpleButton { Text = "Sıfırla", Location = new Point(562, 43), Size = new Size(106, 28) };
        btnSifirla.Click += (_, _) => FiltreyiSifirla();
        pnlFiltre.Controls.Add(btnSifirla);

        var btnMuayeneyeAl = new SimpleButton { Text = "Muayeneye Al", Location = new Point(8, 82), Size = new Size(125, 30) };
        btnMuayeneyeAl.Click += BtnMuayeneyeAl_Click;

        var btnIptalEt = new SimpleButton { Text = "Randevu İptal Et", Location = new Point(140, 82), Size = new Size(135, 30) };
        btnIptalEt.Click += BtnIptalEt_Click;

        var btnDisaAktar = new SimpleButton { Text = "Excel / PDF Aktar", Location = new Point(282, 82), Size = new Size(140, 30) };
        btnDisaAktar.Click += (_, _) => GridUiHelper.TabloDisaAktar(gridRandevular, "Randevu_Listesi", this);

        pnlFiltre.Controls.Add(btnMuayeneyeAl);
        pnlFiltre.Controls.Add(btnIptalEt);
        pnlFiltre.Controls.Add(btnDisaAktar);

        gridRandevular = new GridControl { Dock = DockStyle.Fill };
        viewRandevular = new GridView(gridRandevular);
        gridRandevular.MainView = viewRandevular;
        viewRandevular.OptionsBehavior.Editable = false;
        viewRandevular.OptionsFind.AlwaysVisible = true;
        viewRandevular.OptionsView.ShowAutoFilterRow = true;
        viewRandevular.OptionsView.ShowGroupPanel = true;
        viewRandevular.OptionsView.ColumnAutoWidth = true;

        split.Panel1.Controls.Add(gridRandevular);
        split.Panel1.Controls.Add(pnlFiltre);

        var pnlSag = new XtraScrollableControl
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12)
        };

        var lblYeni = new LabelControl { Text = "Yeni Randevu Oluştur", Location = new Point(12, 12) };
        lblYeni.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblYeni.Appearance.ForeColor = Color.FromArgb(26, 82, 118);
        pnlSag.Controls.Add(lblYeni);

        int y = 46;

        pnlSag.Controls.Add(new LabelControl { Text = "Hasta:", Location = new Point(12, y + 4) });
        lueHasta = new LookUpEdit { Location = new Point(112, y), Size = new Size(265, 26) };
        lueHasta.EditValueChanged += (_, _) =>
        {
            _aiOneriIstekNo++;
            txtAiOneri.Text = string.Empty;
        };
        pnlSag.Controls.Add(lueHasta);
        y += 36;

        pnlSag.Controls.Add(new LabelControl { Text = "Doktor:", Location = new Point(12, y + 4) });
        lueDoktor = new LookUpEdit { Location = new Point(112, y), Size = new Size(265, 26) };
        pnlSag.Controls.Add(lueDoktor);
        y += 36;

        pnlSag.Controls.Add(new LabelControl { Text = "Tarih / Saat:", Location = new Point(12, y + 4) });
        deTarih = new DateEdit { Location = new Point(112, y), Size = new Size(145, 26), DateTime = DateTime.Today };
        pnlSag.Controls.Add(deTarih);

        cmbSaat = new ComboBoxEdit { Location = new Point(265, y), Size = new Size(112, 26) };
        cmbSaat.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        for (int saat = 9; saat < 17; saat++)
        {
            cmbSaat.Properties.Items.Add($"{saat:00}:00");
            cmbSaat.Properties.Items.Add($"{saat:00}:30");
        }
        cmbSaat.SelectedIndex = 0;
        pnlSag.Controls.Add(cmbSaat);
        y += 36;

        pnlSag.Controls.Add(new LabelControl { Text = "Şikayet:", Location = new Point(12, y + 4) });
        txtSikayet = new MemoEdit { Location = new Point(112, y), Size = new Size(265, 70) };
        pnlSag.Controls.Add(txtSikayet);
        y += 80;

        var btnOlustur = new SimpleButton { Text = "Randevu Oluştur", Location = new Point(12, y), Size = new Size(178, 36) };
        btnOlustur.Click += BtnOlustur_Click;

        btnAiOner = new SimpleButton { Text = "AI Poliklinik / Ön Tanı", Location = new Point(198, y), Size = new Size(179, 36) };
        btnAiOner.Click += BtnAiOner_Click;

        pnlSag.Controls.Add(btnOlustur);
        pnlSag.Controls.Add(btnAiOner);
        y += 46;

        var lblAi = new LabelControl { Text = "Yapay Zeka Asistan Önerisi:", Location = new Point(12, y) };
        lblAi.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        pnlSag.Controls.Add(lblAi);
        y += 20;

        var lblAiUyari = new LabelControl
        {
            Text = "Not: AI çıktıları yalnızca hekim değerlendirmesine yardımcı bilgilendirme amaçlıdır.",
            AutoSizeMode = LabelAutoSizeMode.None,
            Location = new Point(12, y),
            Size = new Size(365, 30)
        };
        lblAiUyari.Appearance.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
        lblAiUyari.Appearance.ForeColor = Color.DimGray;
        lblAiUyari.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        pnlSag.Controls.Add(lblAiUyari);
        y += 32;

        txtAiOneri = new MemoEdit { Location = new Point(12, y), Size = new Size(365, 175) };
        txtAiOneri.Properties.ReadOnly = true;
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

            lueHasta.Properties.DataSource = _hastalar.Select(h => new { h.Id, Ad = $"{h.TamAd} ({h.TCKimlik})" }).ToList();
            lueHasta.Properties.DisplayMember = "Ad";
            lueHasta.Properties.ValueMember = "Id";
            lueHasta.Properties.Columns.Clear();
            lueHasta.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Hasta"));
            if (_hastalar.Any())
            {
                lueHasta.EditValue = _hastalar[0].Id;
            }

            lueDoktor.Properties.DataSource = _doktorlar.Select(d => new { d.Id, Ad = $"{d.Unvan} {d.TamAd} - {d.Brans}" }).ToList();
            lueDoktor.Properties.DisplayMember = "Ad";
            lueDoktor.Properties.ValueMember = "Id";
            lueDoktor.Properties.Columns.Clear();
            lueDoktor.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Doktor"));
            if (_doktorlar.Any())
            {
                lueDoktor.EditValue = _doktorlar[0].Id;
            }

            var filtreListe = new List<object> { new { Id = 0, Ad = "Tüm Doktorlar" } };
            filtreListe.AddRange(_doktorlar.Select(d => (object)new { d.Id, Ad = $"{d.Unvan} {d.TamAd}" }));
            lueFiltreDoktor.Properties.DataSource = filtreListe;
            lueFiltreDoktor.Properties.DisplayMember = "Ad";
            lueFiltreDoktor.Properties.ValueMember = "Id";
            lueFiltreDoktor.Properties.Columns.Clear();
            lueFiltreDoktor.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Doktor"));
            lueFiltreDoktor.EditValue = 0;

            if (AuthService.AktifKullanici?.Rol == KullaniciRolu.Doktor)
            {
                if (AuthService.AktifKullanici.DoktorId.HasValue)
                {
                    lueFiltreDoktor.EditValue = AuthService.AktifKullanici.DoktorId.Value;
                    lueDoktor.EditValue = AuthService.AktifKullanici.DoktorId.Value;
                }
                else
                {
                    lueFiltreDoktor.EditValue = -1;
                    lueDoktor.EditValue = null;
                }

                lueFiltreDoktor.Enabled = false;
                lueDoktor.Enabled = false;
            }

            RandevulariYukle();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private RandevuDurumu? SeciliFiltreDurumuGetir()
    {
        return cmbFiltreDurum.SelectedItem?.ToString() switch
        {
            "Bekliyor" => RandevuDurumu.Bekliyor,
            "Muayenede" => RandevuDurumu.Muayenede,
            "Tamamlandı" => RandevuDurumu.Tamamlandi,
            "İptal Edildi" => RandevuDurumu.IptalEdildi,
            _ => null
        };
    }

    private void FiltreyiSifirla()
    {
        _aiBransFiltre = null;
        _aiDoktorAdFiltre = null;
        txtDogalDilFiltre.Text = string.Empty;
        cmbFiltreDurum.SelectedIndex = 0;
        chkTarihFiltre.Checked = false;

        if (AuthService.AktifKullanici?.Rol == KullaniciRolu.Doktor && AuthService.AktifKullanici.DoktorId.HasValue)
        {
            lueFiltreDoktor.EditValue = AuthService.AktifKullanici.DoktorId.Value;
        }
        else
        {
            lueFiltreDoktor.EditValue = 0;
        }

        RandevulariYukle();
    }

    private void RandevulariYukle()
    {
        try
        {
            int? doktorId;
            if (AuthService.AktifKullanici?.Rol == KullaniciRolu.Doktor)
            {
                doktorId = AuthService.AktifKullanici.DoktorId ?? -1;
            }
            else
            {
                int seciliDoktor = lueFiltreDoktor.EditValue is int dId ? dId : 0;
                doktorId = seciliDoktor > 0 ? seciliDoktor : null;
            }

            DateTime? tarih = chkTarihFiltre.Checked ? deFiltreTarih.DateTime.Date : null;
            RandevuDurumu? durum = SeciliFiltreDurumuGetir();

            var randevular = _randevuService.RandevulariFiltrele(doktorId, tarih, durum);

            if (!string.IsNullOrWhiteSpace(_aiBransFiltre))
            {
                string arananBrans = _aiBransFiltre.Trim();
                randevular = randevular
                    .Where(r => r.Doktor != null && r.Doktor.Brans.Contains(arananBrans, StringComparison.CurrentCultureIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(_aiDoktorAdFiltre))
            {
                string arananDoktor = _aiDoktorAdFiltre.Trim();
                randevular = randevular
                    .Where(r => r.Doktor != null && ($"{r.Doktor.Unvan} {r.Doktor.TamAd}").Contains(arananDoktor, StringComparison.CurrentCultureIgnoreCase))
                    .ToList();
            }

            gridRandevular.DataSource = randevular.Select(r => new
            {
                r.Id,
                Tarih = r.RandevuTarihi,
                Hasta = r.Hasta?.TamAd ?? string.Empty,
                Doktor = r.Doktor != null ? $"{r.Doktor.Unvan} {r.Doktor.TamAd}" : string.Empty,
                Brans = r.Doktor?.Brans ?? string.Empty,
                r.Sikayet,
                Durum = RandevuService.DurumMetni(r.Durum)
            }).ToList();

            GridUiHelper.GorunumuDuzenle(viewRandevular);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnAiFiltrele_Click(object? sender, EventArgs e)
    {
        string cumle = txtDogalDilFiltre.Text.Trim();
        if (string.IsNullOrWhiteSpace(cumle))
        {
            XtraMessageBox.Show("Lütfen doğal dille bir filtreleme ifadesi yazınız (ör: 'Yarın Kardiyoloji bekleyen randevular').", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            btnAiFiltrele.Enabled = false;
            btnAiFiltrele.Text = "Analiz...";

            string yanit = await _aiService.DogalDilFiltreIsteAsync(cumle);

            int bas = yanit.IndexOf('{');
            int son = yanit.LastIndexOf('}');
            if (bas < 0 || son <= bas)
            {
                XtraMessageBox.Show(yanit, "Yapay Zeka Filtre Bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string jsonParca = yanit.Substring(bas, son - bas + 1);
            using var doc = JsonDocument.Parse(jsonParca);
            var root = doc.RootElement;

            _aiBransFiltre = JsonStringOku(root, "brans");
            _aiDoktorAdFiltre = null;

            string? doktorAdi = JsonStringOku(root, "doktorAdi");
            if (AuthService.AktifKullanici?.Rol != KullaniciRolu.Doktor)
            {
                if (!string.IsNullOrWhiteSpace(doktorAdi))
                {
                    var eslesenDoktor = _doktorlar.FirstOrDefault(d =>
                        d.TamAd.Contains(doktorAdi, StringComparison.CurrentCultureIgnoreCase) ||
                        $"{d.Unvan} {d.TamAd}".Contains(doktorAdi, StringComparison.CurrentCultureIgnoreCase));

                    if (eslesenDoktor != null)
                    {
                        lueFiltreDoktor.EditValue = eslesenDoktor.Id;
                    }
                    else
                    {
                        lueFiltreDoktor.EditValue = 0;
                        _aiDoktorAdFiltre = doktorAdi;
                    }
                }
                else
                {
                    lueFiltreDoktor.EditValue = 0;
                }
            }

            string? tarihMetni = JsonStringOku(root, "tarih");
            if (!string.IsNullOrWhiteSpace(tarihMetni) && DateTime.TryParse(tarihMetni, out DateTime filtreTarihi))
            {
                chkTarihFiltre.Checked = true;
                deFiltreTarih.DateTime = filtreTarihi.Date;
            }
            else
            {
                chkTarihFiltre.Checked = false;
            }

            string? durumMetni = JsonStringOku(root, "durum");
            if (!string.IsNullOrWhiteSpace(durumMetni) && Enum.TryParse<RandevuDurumu>(durumMetni, true, out var durumEnum))
            {
                cmbFiltreDurum.SelectedItem = RandevuService.DurumMetni(durumEnum);
            }
            else
            {
                cmbFiltreDurum.SelectedIndex = 0;
            }

            RandevulariYukle();
        }
        catch (JsonException)
        {
            XtraMessageBox.Show("Yapay zeka yanıtı filtre formatına dönüştürülemedi. Lütfen ifadeyi daha açık yazarak tekrar deneyiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"AI doğal dil filtrelemesi sırasında hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnAiFiltrele.Enabled = true;
            btnAiFiltrele.Text = "AI ile Filtrele";
        }
    }

    private static string? JsonStringOku(JsonElement root, string alanAdi)
    {
        if (root.TryGetProperty(alanAdi, out var prop) && prop.ValueKind == JsonValueKind.String)
        {
            string? deger = prop.GetString();
            return string.IsNullOrWhiteSpace(deger) ? null : deger.Trim();
        }

        return null;
    }

    private void BtnOlustur_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!_hastalar.Any() || !_doktorlar.Any() || lueHasta.EditValue == null || lueDoktor.EditValue == null)
            {
                XtraMessageBox.Show("Randevu oluşturmak için sistemde en az bir hasta ve doktor seçili olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string saatMetni = cmbSaat.SelectedItem?.ToString() ?? "09:00";
            var saatParcalari = saatMetni.Split(':');
            DateTime randevuTarihi = deTarih.DateTime.Date
                .AddHours(int.Parse(saatParcalari[0]))
                .AddMinutes(int.Parse(saatParcalari[1]));

            var randevu = new Randevu
            {
                HastaId = Convert.ToInt32(lueHasta.EditValue),
                DoktorId = Convert.ToInt32(lueDoktor.EditValue),
                RandevuTarihi = randevuTarihi,
                Sikayet = string.IsNullOrWhiteSpace(txtSikayet.Text) ? null : txtSikayet.Text.Trim()
            };

            var sonuc = _randevuService.RandevuOlustur(randevu);
            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Çakışma Uyarısı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                txtSikayet.Text = string.Empty;
                RandevulariYukle();
            }
            else if (sonuc.OnerilenSaatler.Any())
            {
                string enYakinSaat = sonuc.OnerilenSaatler[0].ToString("HH:mm");
                if (cmbSaat.Properties.Items.Contains(enYakinSaat))
                {
                    cmbSaat.SelectedItem = enYakinSaat;
                }
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Randevu oluşturulurken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnMuayeneyeAl_Click(object? sender, EventArgs e)
    {
        try
        {
            var idObj = viewRandevular.GetFocusedRowCellValue("Id");
            if (idObj == null)
            {
                XtraMessageBox.Show("Lütfen bir randevu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(idObj);
            var sonuc = _randevuService.DurumGuncelle(id, RandevuDurumu.Muayenede);
            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (sonuc.Basarili)
            {
                RandevulariYukle();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Randevu durumu güncellenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnIptalEt_Click(object? sender, EventArgs e)
    {
        try
        {
            var idObj = viewRandevular.GetFocusedRowCellValue("Id");
            if (idObj == null)
            {
                XtraMessageBox.Show("Lütfen iptal etmek için bir randevu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show("Seçili randevuyu iptal etmek istediğinize emin misiniz?", "Randevu İptal Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            int id = Convert.ToInt32(idObj);
            var sonuc = _randevuService.RandevuIptalEt(id);
            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (sonuc.Basarili)
            {
                RandevulariYukle();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Randevu iptal edilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnAiOner_Click(object? sender, EventArgs e)
    {
        if (lueHasta.EditValue == null)
        {
            XtraMessageBox.Show("Lütfen önce bir hasta seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int hastaId = Convert.ToInt32(lueHasta.EditValue);
        var hasta = _hastalar.FirstOrDefault(h => h.Id == hastaId);
        if (hasta == null)
        {
            return;
        }

        int istekNo = ++_aiOneriIstekNo;

        try
        {
            btnAiOner.Enabled = false;
            txtAiOneri.Text = "Yapay zeka poliklinik ve ön tanı önerisi hazırlıyor...";

            string oneri = await _aiService.PoliklinikVeOnTaniOnerAsync(
                txtSikayet.Text.Trim(),
                hasta.DogumTarihi,
                hasta.KronikHastaliklar ?? string.Empty);

            if (IsDisposed || istekNo != _aiOneriIstekNo || lueHasta.EditValue == null || Convert.ToInt32(lueHasta.EditValue) != hastaId)
            {
                return;
            }

            txtAiOneri.Text = oneri;
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                XtraMessageBox.Show($"Yapay zeka önerisi alınırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                btnAiOner.Enabled = true;
            }
        }
    }
}
