using System.Drawing;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliKlinik;

public static class GridUiHelper
{
    private static readonly Dictionary<string, string> BaslikHaritasi = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Id"] = "No",
        ["TCKimlik"] = "TC Kimlik No",
        ["Unvan"] = "Ünvan",
        ["Brans"] = "Branş",
        ["OdaNo"] = "Oda No",
        ["MuayeneUcreti"] = "Muayene Ücreti",
        ["KanGrubu"] = "Kan Grubu",
        ["Alerjiler"] = "Alerjiler",
        ["KronikHastaliklar"] = "Kronik Hastalıklar",
        ["SigortaTuru"] = "Sigorta Türü",
        ["KullaniciAdi"] = "Kullanıcı Adı",
        ["BagliDoktor"] = "Bağlı Doktor",
        ["IslemTuru"] = "İşlem Türü",
        ["Sikayet"] = "Şikayet",
        ["Ilac"] = "İlaç Adı",
        ["Ad"] = "Ad",
        ["Soyad"] = "Soyad",
        ["EtkenMadde"] = "Etken Madde",
        ["KullanimSekli"] = "Kullanım Şekli",
        ["SureGun"] = "Süre (Gün)",
        ["ReceteKodu"] = "Reçete Kodu",
        ["TaniKodu"] = "Tanı Kodu",
        ["Teshis"] = "Teşhis",
        ["IlacSayisi"] = "İlaç Sayısı",
        ["IslemTarihi"] = "İşlem Tarihi"
    };

    public static void GorunumuDuzenle(GridView view)
    {
        if (view == null)
        {
            return;
        }

        if (view.Columns.Count == 0)
        {
            view.PopulateColumns();
        }

        foreach (GridColumn col in view.Columns)
        {
            if (BaslikHaritasi.TryGetValue(col.FieldName, out string? baslik))
            {
                col.Caption = baslik;
            }

            if (string.Equals(col.FieldName, "Id", StringComparison.OrdinalIgnoreCase))
            {
                col.MinWidth = 48;
                col.MaxWidth = 70;
                col.Width = 56;
            }
            else if (string.Equals(col.FieldName, "MuayeneUcreti", StringComparison.OrdinalIgnoreCase))
            {
                col.DisplayFormat.FormatType = FormatType.Numeric;
                col.DisplayFormat.FormatString = "c2";
            }
            else if (col.ColumnType == typeof(DateTime) || col.ColumnType == typeof(DateTime?))
            {
                col.DisplayFormat.FormatType = FormatType.DateTime;
                col.DisplayFormat.FormatString = col.FieldName switch
                {
                    "Saat" => "HH:mm",
                    "IslemTarihi" => "dd.MM.yyyy HH:mm:ss",
                    _ => "dd.MM.yyyy HH:mm"
                };
            }
        }

        if (view.Tag is not string tag || tag != "Styled")
        {
            view.RowCellStyle += View_RowCellStyle;
            view.Tag = "Styled";
        }
    }

    private static void View_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (!string.Equals(e.Column.FieldName, "Durum", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        string durum = Convert.ToString(e.CellValue) ?? string.Empty;
        switch (durum)
        {
            case "Tamamlandı":
            case "Tamamlandi":
                e.Appearance.BackColor = Color.FromArgb(212, 239, 223);
                e.Appearance.ForeColor = Color.FromArgb(20, 90, 50);
                e.Appearance.FontStyleDelta = FontStyle.Bold;
                break;

            case "Muayenede":
                e.Appearance.BackColor = Color.FromArgb(214, 234, 248);
                e.Appearance.ForeColor = Color.FromArgb(27, 79, 114);
                e.Appearance.FontStyleDelta = FontStyle.Bold;
                break;

            case "Bekliyor":
                e.Appearance.BackColor = Color.FromArgb(252, 243, 207);
                e.Appearance.ForeColor = Color.FromArgb(125, 102, 8);
                e.Appearance.FontStyleDelta = FontStyle.Bold;
                break;

            case "İptal Edildi":
            case "IptalEdildi":
                e.Appearance.BackColor = Color.FromArgb(250, 219, 216);
                e.Appearance.ForeColor = Color.FromArgb(146, 43, 33);
                break;
        }
    }

    public static void TabloDisaAktar(GridControl grid, string varsayilanDosyaAdi, IWin32Window? owner = null)
    {
        try
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx|PDF Dosyası (*.pdf)|*.pdf",
                FileName = $"{varsayilanDosyaAdi}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (dialog.ShowDialog(owner) != DialogResult.OK)
            {
                return;
            }

            if (dialog.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                grid.ExportToPdf(dialog.FileName);
            }
            else
            {
                grid.ExportToXlsx(dialog.FileName);
            }

            XtraMessageBox.Show($"Tablo başarıyla dışa aktarıldı:\n{dialog.FileName}", "Dışa Aktarım", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Dışa aktarım sırasında hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

