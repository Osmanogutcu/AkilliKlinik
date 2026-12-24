using AkilliKlinik.Entities;
using AkilliKlinik.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliKlinik.Forms;

public class FrmIlaclar : XtraForm
{
    private readonly IlacService _ilacService = new();

    private GridControl gridIlaclar = null!;
    private GridView viewIlaclar = null!;
    private TextEdit txtBarkod = null!;
    private TextEdit txtAd = null!;
    private TextEdit txtEtkenMadde = null!;

    private List<Ilac> _tumIlaclar = new();
    private int? _seciliIlacId;

    public FrmIlaclar()
    {
        InitializeLayout();
        IlaclariYukle();
    }

    private void InitializeLayout()
    {
        Text = "İlaç & Etken Madde Tanımları";

        var split = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            Horizontal = true,
            SplitterPosition = 620
        };

        var pnlSolUst = new PanelControl
        {
            Dock = DockStyle.Top,
            Height = 44,
            Padding = new Padding(8, 6, 8, 6)
        };

        var lblListe = new LabelControl
        {
            Text = "Kayıtlı İlaç Kataloğu",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        lblListe.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblListe.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblListe.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;

        var btnDisaAktar = new SimpleButton { Text = "Excel / PDF Aktar", Dock = DockStyle.Right, Width = 145 };
        btnDisaAktar.Click += (_, _) => GridUiHelper.TabloDisaAktar(gridIlaclar, "Ilac_Listesi", this);

        pnlSolUst.Controls.Add(lblListe);
        pnlSolUst.Controls.Add(btnDisaAktar);

        gridIlaclar = new GridControl { Dock = DockStyle.Fill };
        viewIlaclar = new GridView(gridIlaclar);
        gridIlaclar.MainView = viewIlaclar;
        viewIlaclar.OptionsBehavior.Editable = false;
        viewIlaclar.OptionsFind.AlwaysVisible = true;
        viewIlaclar.OptionsView.ShowAutoFilterRow = true;
        viewIlaclar.OptionsView.ShowGroupPanel = true;
        viewIlaclar.OptionsView.ColumnAutoWidth = true;
        viewIlaclar.FocusedRowChanged += ViewIlaclar_FocusedRowChanged;

        split.Panel1.Controls.Add(gridIlaclar);
        split.Panel1.Controls.Add(pnlSolUst);

        var pnlSag = new XtraScrollableControl
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14)
        };

        var lblBaslik = new LabelControl { Text = "İlaç Kartı Bilgileri", Location = new Point(12, 12) };
        lblBaslik.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblBaslik.Appearance.ForeColor = Color.FromArgb(26, 82, 118);
        pnlSag.Controls.Add(lblBaslik);

        int y = 50;
        txtBarkod = FormAlaniEkle(pnlSag, "Barkod No:", ref y);
        txtBarkod.Properties.MaxLength = 20;

        txtAd = FormAlaniEkle(pnlSag, "İlaç Adı:", ref y);
        txtEtkenMadde = FormAlaniEkle(pnlSag, "Etken Madde:", ref y);

        var lblIpucu = new LabelControl
        {
            Text = "İpucu: Etken madde alanına alerjen grubunu da\nyazabilirsiniz (ör: Amoksisilin (Penisilin)).",
            Location = new Point(142, y - 4),
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Size = new Size(245, 36)
        };
        lblIpucu.Appearance.Font = new Font("Segoe UI", 8F);
        lblIpucu.Appearance.ForeColor = Color.DimGray;
        pnlSag.Controls.Add(lblIpucu);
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

        split.Panel2.Controls.Add(pnlSag);
        Controls.Add(split);
    }

    private TextEdit FormAlaniEkle(Control panel, string etiket, ref int y)
    {
        var lbl = new LabelControl { Text = etiket, Location = new Point(12, y + 4), Size = new Size(125, 22) };
        var txt = new TextEdit { Location = new Point(142, y), Size = new Size(245, 26) };
        panel.Controls.Add(lbl);
        panel.Controls.Add(txt);
        y += 38;
        return txt;
    }

    private void IlaclariYukle()
    {
        try
        {
            _tumIlaclar = _ilacService.TumIlaclariGetir();
            gridIlaclar.DataSource = _tumIlaclar.Select(i => new
            {
                i.Id,
                i.Barkod,
                Ilac = i.Ad,
                i.EtkenMadde
            }).ToList();
            GridUiHelper.GorunumuDuzenle(viewIlaclar);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ViewIlaclar_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
    {
        var idObj = viewIlaclar.GetFocusedRowCellValue("Id");
        if (idObj == null)
        {
            return;
        }

        int id = Convert.ToInt32(idObj);
        var ilac = _tumIlaclar.FirstOrDefault(i => i.Id == id);
        if (ilac == null)
        {
            return;
        }

        _seciliIlacId = ilac.Id;
        txtBarkod.Text = ilac.Barkod;
        txtAd.Text = ilac.Ad;
        txtEtkenMadde.Text = ilac.EtkenMadde;
    }

    private void BtnEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            var ilac = new Ilac
            {
                Barkod = txtBarkod.Text.Trim(),
                Ad = txtAd.Text.Trim(),
                EtkenMadde = txtEtkenMadde.Text.Trim()
            };

            var sonuc = _ilacService.Ekle(ilac);
            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                IlaclariYukle();
                FormuTemizle();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"İlaç eklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnGuncelle_Click(object? sender, EventArgs e)
    {
        if (!_seciliIlacId.HasValue)
        {
            XtraMessageBox.Show("Lütfen güncellemek için listeden bir ilaç seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var ilac = new Ilac
            {
                Id = _seciliIlacId.Value,
                Barkod = txtBarkod.Text.Trim(),
                Ad = txtAd.Text.Trim(),
                EtkenMadde = txtEtkenMadde.Text.Trim()
            };

            var sonuc = _ilacService.Guncelle(ilac);
            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                IlaclariYukle();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"İlaç güncellenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnSil_Click(object? sender, EventArgs e)
    {
        if (!_seciliIlacId.HasValue)
        {
            XtraMessageBox.Show("Lütfen silmek için listeden bir ilaç seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (XtraMessageBox.Show("Seçili ilaç kaydını silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            var sonuc = _ilacService.Sil(_seciliIlacId.Value);
            XtraMessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
            {
                IlaclariYukle();
                FormuTemizle();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"İlaç silinirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FormuTemizle()
    {
        _seciliIlacId = null;
        txtBarkod.Text = string.Empty;
        txtAd.Text = string.Empty;
        txtEtkenMadde.Text = string.Empty;
    }
}

