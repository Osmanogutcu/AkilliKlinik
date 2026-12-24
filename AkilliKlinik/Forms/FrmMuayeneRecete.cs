using AkilliKlinik.Entities;
using AkilliKlinik.Interfaces;
using AkilliKlinik.Reports;
using AkilliKlinik.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;
using DevExpress.XtraTab;

namespace AkilliKlinik.Forms;

public class FrmMuayeneRecete : XtraForm
{
    private readonly RandevuService _randevuService = new();
    private readonly MuayeneReceteService _muayeneReceteService = new();
    private readonly IRaporVeriService _raporVeriService = new RaporVeriService();
    private readonly IKlinikAiService _aiService = new KlinikAiService();

    private GridControl gridAktifRandevular = null!;
    private GridView viewAktifRandevular = null!;
    private LabelControl lblHastaOzet = null!;
    private LabelControl lblAlerjiUyari = null!;
    private TextEdit txtTaniKodu = null!;
    private TextEdit txtTeshis = null!;
    private MemoEdit txtDoktorNotu = null!;

    private LookUpEdit lueIlac = null!;
    private TextEdit txtDoz = null!;
    private TextEdit txtKullanim = null!;
    private SpinEdit spnAdet = null!;
    private SpinEdit spnSureGun = null!;
    private GridControl gridReceteIlaclari = null!;
    private GridView viewReceteIlaclari = null!;
    private TextEdit txtReceteAciklama = null!;
    private MemoEdit txtAiSonuc = null!;
    private SimpleButton btnAiAnaliz = null!;
    private SimpleButton btnAiGecmis = null!;
    private SimpleButton btnAiBilgilendirme = null!;
    private SimpleButton btnReceteOnizle = null!;
    private SimpleButton btnRecetePdf = null!;

    private GridControl gridGecmisReceteler = null!;
    private GridView viewGecmisReceteler = null!;

    private List<Randevu> _aktifRandevular = new();
    private List<Ilac> _tumIlaclar = new();
    private readonly List<ReceteDetay> _secilenDetaylar = new();
    private Randevu? _seciliRandevu;
    private int? _sonReceteId;
    private int _aiIstekNo;

    public FrmMuayeneRecete()
    {
        InitializeLayout();
        VerileriYukle();
    }

    private void InitializeLayout()
    {
        Text = "Muayene & Reçete";

        var tabControl = new XtraTabControl
        {
            Dock = DockStyle.Fill
        };

        var tabYeniMuayene = new XtraTabPage { Text = "Aktif Muayene & Reçete Oluştur" };
        var tabGecmisReceteler = new XtraTabPage { Text = "Geçmiş Reçeteler & E-Reçete Arşivi (QR / PDF)" };

        YeniMuayeneSekmesiOlustur(tabYeniMuayene);
        GecmisRecetelerSekmesiOlustur(tabGecmisReceteler);

        tabControl.TabPages.Add(tabYeniMuayene);
        tabControl.TabPages.Add(tabGecmisReceteler);
        tabControl.SelectedPageChanged += (_, e) =>
        {
            if (e.Page == tabGecmisReceteler)
            {
                GecmisReceteleriYukle();
            }
        };

        Controls.Add(tabControl);
    }

    private void YeniMuayeneSekmesiOlustur(XtraTabPage parentTab)
    {
        var split = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            Horizontal = true,
            SplitterPosition = 410
        };

        var pnlSolUst = new PanelControl { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8, 6, 8, 6) };
        var lblSolBaslik = new LabelControl
        {
            Text = "Aktif Randevular",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        lblSolBaslik.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSolBaslik.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblSolBaslik.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;

        var btnYenile = new SimpleButton { Text = "Yenile", Dock = DockStyle.Right, Width = 85 };
        btnYenile.Click += (_, _) => RandevulariYukle();
        pnlSolUst.Controls.Add(lblSolBaslik);
        pnlSolUst.Controls.Add(btnYenile);

        gridAktifRandevular = new GridControl { Dock = DockStyle.Fill };
        viewAktifRandevular = new GridView(gridAktifRandevular);
        gridAktifRandevular.MainView = viewAktifRandevular;
        viewAktifRandevular.OptionsBehavior.Editable = false;
        viewAktifRandevular.OptionsFind.AlwaysVisible = true;
        viewAktifRandevular.OptionsView.ShowAutoFilterRow = true;
        viewAktifRandevular.OptionsView.ShowGroupPanel = true;
        viewAktifRandevular.OptionsView.ColumnAutoWidth = true;
        viewAktifRandevular.FocusedRowChanged += ViewAktifRandevular_FocusedRowChanged;

        split.Panel1.Controls.Add(gridAktifRandevular);
        split.Panel1.Controls.Add(pnlSolUst);

        var pnlSag = new XtraScrollableControl
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12)
        };

        lblHastaOzet = new LabelControl
        {
            Text = "Lütfen sol listeden bir randevu seçiniz.",
            Location = new Point(12, 10)
        };
        lblHastaOzet.Appearance.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblHastaOzet.Appearance.ForeColor = Color.FromArgb(26, 82, 118);

        lblAlerjiUyari = new LabelControl
        {
            Text = string.Empty,
            Location = new Point(12, 36)
        };
        lblAlerjiUyari.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAlerjiUyari.Appearance.ForeColor = Color.Firebrick;

        int y = 66;
        pnlSag.Controls.Add(new LabelControl { Text = "Tanı Kodu (ICD):", Location = new Point(12, y + 4) });
        txtTaniKodu = new TextEdit { Location = new Point(132, y), Size = new Size(150, 26) };
        pnlSag.Controls.Add(txtTaniKodu);

        pnlSag.Controls.Add(new LabelControl { Text = "Teşhis:", Location = new Point(295, y + 4) });
        txtTeshis = new TextEdit { Location = new Point(352, y), Size = new Size(310, 26) };
        pnlSag.Controls.Add(txtTeshis);
        y += 34;

        pnlSag.Controls.Add(new LabelControl { Text = "Doktor Notu:", Location = new Point(12, y + 4) });
        txtDoktorNotu = new MemoEdit { Location = new Point(132, y), Size = new Size(530, 50) };
        pnlSag.Controls.Add(txtDoktorNotu);
        y += 60;

        var lblReceteBaslik = new LabelControl { Text = "Reçete İlaç Ekleme", Location = new Point(12, y) };
        lblReceteBaslik.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        pnlSag.Controls.Add(lblReceteBaslik);
        y += 26;

        pnlSag.Controls.Add(new LabelControl { Text = "İlaç:", Location = new Point(12, y + 4) });
        lueIlac = new LookUpEdit { Location = new Point(56, y), Size = new Size(245, 26) };
        pnlSag.Controls.Add(lueIlac);

        pnlSag.Controls.Add(new LabelControl { Text = "Doz:", Location = new Point(310, y + 4) });
        txtDoz = new TextEdit { Location = new Point(348, y), Size = new Size(90, 26), Text = "2x1" };
        pnlSag.Controls.Add(txtDoz);

        pnlSag.Controls.Add(new LabelControl { Text = "Kullanım:", Location = new Point(448, y + 4) });
        txtKullanim = new TextEdit { Location = new Point(512, y), Size = new Size(150, 26), Text = "Tok karnına" };
        pnlSag.Controls.Add(txtKullanim);
        y += 34;

        pnlSag.Controls.Add(new LabelControl { Text = "Adet:", Location = new Point(12, y + 4) });
        spnAdet = new SpinEdit { Location = new Point(56, y), Size = new Size(70, 26) };
        spnAdet.Properties.MinValue = 1;
        spnAdet.Properties.MaxValue = 20;
        spnAdet.Properties.IsFloatValue = false;
        spnAdet.Value = 1;
        pnlSag.Controls.Add(spnAdet);

        pnlSag.Controls.Add(new LabelControl { Text = "Süre (Gün):", Location = new Point(140, y + 4) });
        spnSureGun = new SpinEdit { Location = new Point(222, y), Size = new Size(78, 26) };
        spnSureGun.Properties.MinValue = 1;
        spnSureGun.Properties.MaxValue = 90;
        spnSureGun.Properties.IsFloatValue = false;
        spnSureGun.Value = 7;
        pnlSag.Controls.Add(spnSureGun);

        var btnIlacEkle = new SimpleButton { Text = "İlaç Ekle (Alerji Kontrolü)", Location = new Point(310, y - 2), Size = new Size(195, 30) };
        btnIlacEkle.Click += BtnIlacEkle_Click;
        pnlSag.Controls.Add(btnIlacEkle);

        var btnIlacCikar = new SimpleButton { Text = "Seçileni Çıkar", Location = new Point(514, y - 2), Size = new Size(148, 30) };
        btnIlacCikar.Click += BtnIlacCikar_Click;
        pnlSag.Controls.Add(btnIlacCikar);
        y += 38;

        gridReceteIlaclari = new GridControl { Location = new Point(12, y), Size = new Size(650, 140) };
        viewReceteIlaclari = new GridView(gridReceteIlaclari);
        gridReceteIlaclari.MainView = viewReceteIlaclari;
        viewReceteIlaclari.OptionsBehavior.Editable = false;
        viewReceteIlaclari.OptionsFind.AlwaysVisible = false;
        viewReceteIlaclari.OptionsView.ShowAutoFilterRow = false;
        viewReceteIlaclari.OptionsView.ShowGroupPanel = false;
        viewReceteIlaclari.OptionsView.ColumnAutoWidth = true;
        pnlSag.Controls.Add(gridReceteIlaclari);
        y += 148;

        pnlSag.Controls.Add(new LabelControl { Text = "Reçete Açıklama:", Location = new Point(12, y + 4) });
        txtReceteAciklama = new TextEdit { Location = new Point(132, y), Size = new Size(530, 26) };
        pnlSag.Controls.Add(txtReceteAciklama);
        y += 36;

        var btnKaydet = new SimpleButton { Text = "Muayene & Reçete Kaydet", Location = new Point(12, y), Size = new Size(195, 34) };
        btnKaydet.Click += BtnKaydet_Click;

        btnReceteOnizle = new SimpleButton { Text = "Son Reçete Önizle (QR)", Location = new Point(215, y), Size = new Size(165, 34), Enabled = false };
        btnReceteOnizle.Click += (_, _) => ReceteOnizle(_sonReceteId);

        btnRecetePdf = new SimpleButton { Text = "Son Reçete PDF Kaydet", Location = new Point(388, y), Size = new Size(165, 34), Enabled = false };
        btnRecetePdf.Click += (_, _) => RecetePdfKaydet(_sonReceteId);

        pnlSag.Controls.AddRange(new Control[] { lblHastaOzet, lblAlerjiUyari, btnKaydet, btnReceteOnizle, btnRecetePdf });
        y += 42;

        btnAiAnaliz = new SimpleButton { Text = "AI İlaç & Alerji Analizi", Location = new Point(12, y), Size = new Size(210, 32) };
        btnAiAnaliz.Click += BtnAiAnaliz_Click;

        btnAiGecmis = new SimpleButton { Text = "AI Hasta Geçmişi", Location = new Point(230, y), Size = new Size(205, 32) };
        btnAiGecmis.Click += BtnAiGecmis_Click;

        btnAiBilgilendirme = new SimpleButton { Text = "AI Hasta Bilgilendirme", Location = new Point(443, y), Size = new Size(219, 32) };
        btnAiBilgilendirme.Click += BtnAiBilgilendirme_Click;

        pnlSag.Controls.AddRange(new Control[] { btnAiAnaliz, btnAiGecmis, btnAiBilgilendirme });
        y += 36;

        var lblAiUyari = new LabelControl
        {
            Text = "Not: Yapay zeka çıktıları yalnızca hekim değerlendirmesine yardımcı bilgilendirme amaçlıdır; kesin tıbbi tanı/reçete onayı yerine geçmez.",
            AutoSizeMode = LabelAutoSizeMode.None,
            Location = new Point(12, y),
            Size = new Size(650, 30)
        };
        lblAiUyari.Appearance.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
        lblAiUyari.Appearance.ForeColor = Color.DimGray;
        lblAiUyari.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        pnlSag.Controls.Add(lblAiUyari);
        y += 32;

        txtAiSonuc = new MemoEdit { Location = new Point(12, y), Size = new Size(650, 120) };
        txtAiSonuc.Properties.ReadOnly = true;
        pnlSag.Controls.Add(txtAiSonuc);

        split.Panel2.Controls.Add(pnlSag);
        parentTab.Controls.Add(split);
    }

    private void GecmisRecetelerSekmesiOlustur(XtraTabPage parentTab)
    {
        var pnlUst = new PanelControl
        {
            Dock = DockStyle.Top,
            Height = 48,
            Padding = new Padding(8)
        };

        var lblBaslik = new LabelControl
        {
            Text = "Kayıtlı E-Reçeteler",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        lblBaslik.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblBaslik.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblBaslik.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;

        var btnYenile = new SimpleButton { Text = "Yenile", Dock = DockStyle.Right, Width = 90 };
        btnYenile.Click += (_, _) => GecmisReceteleriYukle();

        var btnTabloAktar = new SimpleButton { Text = "Excel / PDF", Dock = DockStyle.Right, Width = 115 };
        btnTabloAktar.Click += (_, _) => GridUiHelper.TabloDisaAktar(gridGecmisReceteler, "Gecmis_Receteler", this);

        var btnArsivPdf = new SimpleButton { Text = "PDF Kaydet", Dock = DockStyle.Right, Width = 115 };
        btnArsivPdf.Click += (_, _) =>
        {
            var idObj = viewGecmisReceteler.GetFocusedRowCellValue("Id");
            RecetePdfKaydet(idObj != null ? Convert.ToInt32(idObj) : null);
        };

        var btnArsivOnizle = new SimpleButton { Text = "Önizle (QR)", Dock = DockStyle.Right, Width = 120 };
        btnArsivOnizle.Click += (_, _) =>
        {
            var idObj = viewGecmisReceteler.GetFocusedRowCellValue("Id");
            ReceteOnizle(idObj != null ? Convert.ToInt32(idObj) : null);
        };

        pnlUst.Controls.Add(lblBaslik);
        pnlUst.Controls.Add(btnArsivOnizle);
        pnlUst.Controls.Add(btnArsivPdf);
        pnlUst.Controls.Add(btnTabloAktar);
        pnlUst.Controls.Add(btnYenile);

        gridGecmisReceteler = new GridControl { Dock = DockStyle.Fill };
        viewGecmisReceteler = new GridView(gridGecmisReceteler);
        gridGecmisReceteler.MainView = viewGecmisReceteler;
        viewGecmisReceteler.OptionsBehavior.Editable = false;
        viewGecmisReceteler.OptionsFind.AlwaysVisible = true;
        viewGecmisReceteler.OptionsView.ShowAutoFilterRow = true;
        viewGecmisReceteler.OptionsView.ShowGroupPanel = true;
        viewGecmisReceteler.OptionsView.ColumnAutoWidth = true;
        viewGecmisReceteler.DoubleClick += (_, _) =>
        {
            var idObj = viewGecmisReceteler.GetFocusedRowCellValue("Id");
            if (idObj != null)
            {
                ReceteOnizle(Convert.ToInt32(idObj));
            }
        };

        parentTab.Controls.Add(gridGecmisReceteler);
        parentTab.Controls.Add(pnlUst);
    }

    private void VerileriYukle()
    {
        try
        {
            _tumIlaclar = _muayeneReceteService.TumIlaclariGetir();
            lueIlac.Properties.DataSource = _tumIlaclar.Select(i => new { i.Id, Ad = $"{i.Ad} - {i.EtkenMadde}" }).ToList();
            lueIlac.Properties.DisplayMember = "Ad";
            lueIlac.Properties.ValueMember = "Id";
            lueIlac.Properties.Columns.Clear();
            lueIlac.Properties.Columns.Add(new LookUpColumnInfo("Ad", "İlaç"));
            if (_tumIlaclar.Any())
            {
                lueIlac.EditValue = _tumIlaclar[0].Id;
            }

            RandevulariYukle();
            GecmisReceteleriYukle();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RandevulariYukle()
    {
        try
        {
            int? doktorId = AuthService.AktifKullanici?.Rol == KullaniciRolu.Doktor
                ? (AuthService.AktifKullanici.DoktorId ?? -1)
                : null;

            var tumu = _randevuService.RandevulariFiltrele(doktorId);
            _aktifRandevular = tumu
                .Where(r => r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Muayenede)
                .ToList();

            gridAktifRandevular.DataSource = _aktifRandevular.Select(r => new
            {
                r.Id,
                Tarih = r.RandevuTarihi,
                Hasta = r.Hasta?.TamAd ?? string.Empty,
                Durum = RandevuService.DurumMetni(r.Durum)
            }).ToList();

            GridUiHelper.GorunumuDuzenle(viewAktifRandevular);

            if (!_aktifRandevular.Any())
            {
                _seciliRandevu = null;
                MuayeneAlanlariniTemizle();
                lblHastaOzet.Text = "Bekleyen veya muayenede randevu bulunmamaktadır.";
                lblAlerjiUyari.Text = string.Empty;
            }
            else
            {
                SeciliRandevuyuSenkronizeEt();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void GecmisReceteleriYukle()
    {
        try
        {
            int? doktorId = AuthService.AktifKullanici?.Rol == KullaniciRolu.Doktor
                ? (AuthService.AktifKullanici.DoktorId ?? -1)
                : null;

            var receteler = _muayeneReceteService.TumReceteleriGetir(doktorId);
            gridGecmisReceteler.DataSource = receteler.Select(r => new
            {
                r.Id,
                r.ReceteKodu,
                Tarih = r.OlusturmaTarihi,
                Hasta = r.Muayene?.Randevu?.Hasta?.TamAd ?? "-",
                Doktor = r.Muayene?.Randevu?.Doktor != null
                    ? $"{r.Muayene.Randevu.Doktor.Unvan} {r.Muayene.Randevu.Doktor.TamAd}"
                    : "-",
                TaniKodu = r.Muayene?.TaniKodu ?? "-",
                Teshis = r.Muayene?.Teshis ?? "-",
                IlacSayisi = r.ReceteDetaylari.Count
            }).ToList();

            GridUiHelper.GorunumuDuzenle(viewGecmisReceteler);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ViewAktifRandevular_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
    {
        SeciliRandevuyuSenkronizeEt();
    }

    private void SeciliRandevuyuSenkronizeEt()
    {
        var idObj = viewAktifRandevular.GetFocusedRowCellValue("Id");
        if (idObj == null)
        {
            if (_seciliRandevu != null)
            {
                _seciliRandevu = null;
                MuayeneAlanlariniTemizle();
                lblHastaOzet.Text = "Lütfen sol listeden bir randevu seçiniz.";
                lblAlerjiUyari.Text = string.Empty;
            }
            return;
        }

        int id = Convert.ToInt32(idObj);
        int? oncekiId = _seciliRandevu?.Id;
        _seciliRandevu = _aktifRandevular.FirstOrDefault(r => r.Id == id);

        if (oncekiId != _seciliRandevu?.Id)
        {
            MuayeneAlanlariniTemizle();
        }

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

    private void MuayeneAlanlariniTemizle()
    {
        _aiIstekNo++;
        txtTaniKodu.Text = string.Empty;
        txtTeshis.Text = string.Empty;
        txtDoktorNotu.Text = string.Empty;
        txtReceteAciklama.Text = string.Empty;
        txtAiSonuc.Text = string.Empty;
        _secilenDetaylar.Clear();
        ReceteTablosunuYenile();
    }

    private void BtnIlacEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_seciliRandevu?.Hasta == null)
            {
                XtraMessageBox.Show("Lütfen önce bir randevu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_tumIlaclar.Any() || lueIlac.EditValue == null)
            {
                XtraMessageBox.Show("Sistemde eklenebilecek ilaç kaydı bulunmamaktadır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDoz.Text) || string.IsNullOrWhiteSpace(txtKullanim.Text))
            {
                XtraMessageBox.Show("Doz ve kullanım şekli alanları boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ilacId = Convert.ToInt32(lueIlac.EditValue);
            if (_secilenDetaylar.Any(d => d.IlacId == ilacId))
            {
                XtraMessageBox.Show("Bu ilaç reçete listesine zaten eklenmiş.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ilac = _tumIlaclar.FirstOrDefault(i => i.Id == ilacId);
            if (ilac == null)
            {
                return;
            }

            string alerjiUyarisi = _muayeneReceteService.AlerjiKontroluYap(_seciliRandevu.Hasta, new[] { ilac });
            if (!string.IsNullOrWhiteSpace(alerjiUyarisi))
            {
                var karar = XtraMessageBox.Show(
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
                Adet = (int)spnAdet.Value,
                SureGun = (int)spnSureGun.Value
            });

            ReceteTablosunuYenile();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"İlaç eklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnIlacCikar_Click(object? sender, EventArgs e)
    {
        try
        {
            int index = viewReceteIlaclari.GetFocusedDataSourceRowIndex();
            if (index >= 0 && index < _secilenDetaylar.Count)
            {
                _secilenDetaylar.RemoveAt(index);
                ReceteTablosunuYenile();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"İlaç çıkarılırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ReceteTablosunuYenile()
    {
        gridReceteIlaclari.DataSource = null;
        gridReceteIlaclari.DataSource = _secilenDetaylar.Select(d => new
        {
            Ilac = d.Ilac?.Ad ?? string.Empty,
            EtkenMadde = d.Ilac?.EtkenMadde ?? string.Empty,
            d.Doz,
            d.KullanimSekli,
            d.Adet,
            d.SureGun
        }).ToList();
        GridUiHelper.GorunumuDuzenle(viewReceteIlaclari);
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_seciliRandevu == null)
            {
                XtraMessageBox.Show("Lütfen muayene edilecek randevuyu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTeshis.Text))
            {
                XtraMessageBox.Show("Lütfen teşhis bilgisini giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_seciliRandevu.Hasta != null && _secilenDetaylar.Any())
            {
                var seciliIlaclar = _secilenDetaylar
                    .Select(d => d.Ilac ?? _tumIlaclar.FirstOrDefault(i => i.Id == d.IlacId))
                    .Where(i => i != null)
                    .Select(i => i!)
                    .ToList();

                string sonAlerjiUyarisi = _muayeneReceteService.AlerjiKontroluYap(_seciliRandevu.Hasta, seciliIlaclar);
                if (!string.IsNullOrWhiteSpace(sonAlerjiUyarisi))
                {
                    var onay = XtraMessageBox.Show(
                        $"KAYIT ÖNCESİ SON ALERJİ KONTROLÜ:\n\n{sonAlerjiUyarisi}\n\nSorumluluğu onaylayarak reçeteyi kaydetmek istiyor musunuz?",
                        "Kritik Alerji Onayı",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (onay != DialogResult.Yes)
                    {
                        return;
                    }
                }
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

            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                if (sonuc.Recete != null)
                {
                    _sonReceteId = sonuc.Recete.Id;
                    btnReceteOnizle.Enabled = true;
                    btnRecetePdf.Enabled = true;
                }

                MuayeneAlanlariniTemizle();
                RandevulariYukle();
                GecmisReceteleriYukle();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Muayene ve reçete kaydedilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ReceteOnizle(int? receteId)
    {
        try
        {
            if (!receteId.HasValue)
            {
                XtraMessageBox.Show("Önizleme için lütfen bir reçete seçiniz veya kaydediniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var raporVeri = _raporVeriService.ReceteDetayRaporuGetir(receteId.Value);
            if (raporVeri == null)
            {
                XtraMessageBox.Show("Reçete rapor verisi bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var rapor = new ReceteReport(raporVeri);
            using var printTool = new ReportPrintTool(rapor);
            printTool.ShowPreviewDialog();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Reçete önizleme açılırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RecetePdfKaydet(int? receteId)
    {
        try
        {
            if (!receteId.HasValue)
            {
                XtraMessageBox.Show("PDF çıktısı için lütfen bir reçete seçiniz veya kaydediniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var raporVeri = _raporVeriService.ReceteDetayRaporuGetir(receteId.Value);
            if (raporVeri == null)
            {
                XtraMessageBox.Show("Reçete rapor verisi bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "PDF Dosyası (*.pdf)|*.pdf",
                FileName = $"{raporVeri.ReceteKodu}.pdf"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            using var rapor = new ReceteReport(raporVeri);
            rapor.ExportToPdf(dialog.FileName);
            XtraMessageBox.Show($"Reçete PDF olarak kaydedildi:\n{dialog.FileName}", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Reçete PDF olarak kaydedilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnAiAnaliz_Click(object? sender, EventArgs e)
    {
        if (_seciliRandevu?.Hasta == null)
        {
            XtraMessageBox.Show("Lütfen önce bir randevu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var ilaclar = _secilenDetaylar
            .Where(d => d.Ilac != null)
            .Select(d => d.Ilac!)
            .ToList();

        if (!ilaclar.Any())
        {
            XtraMessageBox.Show("Analiz için reçete listesine en az bir ilaç ekleyiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int hedefRandevuId = _seciliRandevu.Id;
        int istekNo = ++_aiIstekNo;

        try
        {
            btnAiAnaliz.Enabled = false;
            txtAiSonuc.Text = "Yapay zeka ilaç-alerji ve etkileşim analizi yapıyor...";

            string analiz = await _aiService.IlacAlerjiVeEtkilesimAnaliziAsync(_seciliRandevu.Hasta, ilaclar);
            if (IsDisposed || istekNo != _aiIstekNo || _seciliRandevu?.Id != hedefRandevuId)
            {
                return;
            }

            txtAiSonuc.Text = analiz;
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                XtraMessageBox.Show($"AI ilaç analizi sırasında hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                btnAiAnaliz.Enabled = true;
            }
        }
    }

    private async void BtnAiGecmis_Click(object? sender, EventArgs e)
    {
        if (_seciliRandevu?.Hasta == null)
        {
            XtraMessageBox.Show("Lütfen önce bir randevu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int hedefRandevuId = _seciliRandevu.Id;
        int istekNo = ++_aiIstekNo;

        try
        {
            btnAiGecmis.Enabled = false;
            txtAiSonuc.Text = "Yapay zeka hasta geçmişini özetliyor...";

            var gecmis = _muayeneReceteService.HastaGecmisMuayeneleriniGetir(_seciliRandevu.Hasta.Id);
            string ozet = await _aiService.HastaGecmisiOzetleAsync(_seciliRandevu.Hasta, gecmis);
            if (IsDisposed || istekNo != _aiIstekNo || _seciliRandevu?.Id != hedefRandevuId)
            {
                return;
            }

            txtAiSonuc.Text = ozet;
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                XtraMessageBox.Show($"AI geçmiş özeti alınırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                btnAiGecmis.Enabled = true;
            }
        }
    }

    private async void BtnAiBilgilendirme_Click(object? sender, EventArgs e)
    {
        if (_seciliRandevu?.Hasta == null)
        {
            XtraMessageBox.Show("Lütfen önce bir randevu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int hedefRandevuId = _seciliRandevu.Id;
        int istekNo = ++_aiIstekNo;

        try
        {
            btnAiBilgilendirme.Enabled = false;
            txtAiSonuc.Text = "Yapay zeka hasta bilgilendirme notunu hazırlıyor...";

            var ilaclar = _secilenDetaylar
                .Where(d => d.Ilac != null)
                .Select(d => d.Ilac!)
                .ToList();

            string notMetni = await _aiService.HastaBilgilendirmeNotuUretAsync(
                _seciliRandevu.Hasta,
                ilaclar,
                txtTeshis.Text.Trim());

            if (IsDisposed || istekNo != _aiIstekNo || _seciliRandevu?.Id != hedefRandevuId)
            {
                return;
            }

            txtAiSonuc.Text = notMetni;
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                XtraMessageBox.Show($"AI hasta bilgilendirme notu oluşturulurken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                btnAiBilgilendirme.Enabled = true;
            }
        }
    }
}
