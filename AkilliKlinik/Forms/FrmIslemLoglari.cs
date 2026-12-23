using AkilliKlinik.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliKlinik.Forms;

public class FrmIslemLoglari : XtraForm
{
    private readonly AuditLogService _auditLogService = new();
    private GridControl gridLoglar = null!;
    private GridView viewLoglar = null!;

    public FrmIslemLoglari()
    {
        InitializeLayout();
        LoglariYukle();
    }

    private void InitializeLayout()
    {
        Text = "İşlem Denetim İzleri (Audit Log)";

        var pnlUst = new PanelControl
        {
            Dock = DockStyle.Top,
            Height = 46,
            Padding = new Padding(8)
        };

        var lblBaslik = new LabelControl
        {
            Text = "Sistem İşlem Kayıtları",
            Location = new Point(10, 12)
        };
        lblBaslik.Appearance.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);

        var btnYenile = new SimpleButton
        {
            Text = "Yenile",
            Dock = DockStyle.Right,
            Width = 100
        };
        btnYenile.Click += (_, _) => LoglariYukle();

        var btnDisaAktar = new SimpleButton
        {
            Text = "Excel / PDF Aktar",
            Dock = DockStyle.Right,
            Width = 140
        };
        btnDisaAktar.Click += (_, _) => GridUiHelper.TabloDisaAktar(gridLoglar, "Islem_Loglari", this);

        pnlUst.Controls.Add(btnYenile);
        pnlUst.Controls.Add(btnDisaAktar);
        pnlUst.Controls.Add(lblBaslik);

        gridLoglar = new GridControl { Dock = DockStyle.Fill };
        viewLoglar = new GridView(gridLoglar);
        gridLoglar.MainView = viewLoglar;
        viewLoglar.OptionsBehavior.Editable = false;
        viewLoglar.OptionsFind.AlwaysVisible = true;
        viewLoglar.OptionsView.ShowAutoFilterRow = true;
        viewLoglar.OptionsView.ShowGroupPanel = true;
        viewLoglar.OptionsView.ColumnAutoWidth = true;

        Controls.Add(gridLoglar);
        Controls.Add(pnlUst);
    }

    private void LoglariYukle()
    {
        try
        {
            var loglar = _auditLogService.TumLoglariGetir(null, 500);
            gridLoglar.DataSource = loglar.Select(l => new
            {
                l.Id,
                Tarih = l.Tarih.ToString("dd.MM.yyyy HH:mm:ss"),
                l.KullaniciAdi,
                l.Rol,
                l.IslemTuru,
                l.Detay
            }).ToList();
            GridUiHelper.GorunumuDuzenle(viewLoglar);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

