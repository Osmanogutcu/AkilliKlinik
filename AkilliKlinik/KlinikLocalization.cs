using System.Globalization;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;

namespace AkilliKlinik;

public static class KlinikLocalization
{
    public static void Uygula()
    {
        var tr = new CultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = tr;
        CultureInfo.DefaultThreadCurrentUICulture = tr;
        Thread.CurrentThread.CurrentCulture = tr;
        Thread.CurrentThread.CurrentUICulture = tr;

        GridLocalizer.Active = new TurkceGridLocalizer();
        Localizer.Active = new TurkceEditorsLocalizer();
    }
}

public class TurkceGridLocalizer : GridLocalizer
{
    public override string GetLocalizedString(GridStringId id)
    {
        return id switch
        {
            GridStringId.FindControlFindButton => "Ara",
            GridStringId.FindControlClearButton => "Temizle",
            GridStringId.FindNullPrompt => "Aramak için metin giriniz...",
            GridStringId.GridGroupPanelText => "Gruplamak istediğiniz sütun başlığını buraya sürükleyiniz",
            GridStringId.MenuColumnSortAscending => "Artan Sırala",
            GridStringId.MenuColumnSortDescending => "Azalan Sırala",
            GridStringId.MenuColumnClearSorting => "Sıralamayı Temizle",
            GridStringId.MenuColumnGroup => "Bu Sütuna Göre Grupla",
            GridStringId.MenuColumnUnGroup => "Gruplamayı Kaldır",
            GridStringId.MenuColumnColumnCustomization => "Sütun Seçici",
            GridStringId.MenuColumnBestFit => "En Uygun Genişlik",
            GridStringId.MenuColumnBestFitAllColumns => "Tüm Sütunları Sığdır",
            GridStringId.MenuColumnFilter => "Filtrele",
            GridStringId.MenuColumnFilterEditor => "Filtre Düzenleyici...",
            GridStringId.MenuColumnClearFilter => "Filtreyi Temizle",
            GridStringId.MenuColumnClearAllSorting => "Tüm Sıralamaları Temizle",
            GridStringId.MenuColumnAutoFilterRowShow => "Otomatik Filtre Satırını Göster",
            GridStringId.MenuColumnAutoFilterRowHide => "Otomatik Filtre Satırını Gizle",
            GridStringId.MenuColumnFindFilterShow => "Arama Panelini Göster",
            GridStringId.MenuColumnFindFilterHide => "Arama Panelini Gizle",
            GridStringId.MenuColumnRemoveColumn => "Bu Sütunu Gizle",
            GridStringId.MenuGroupPanelFullExpand => "Tümünü Genişlet",
            GridStringId.MenuGroupPanelFullCollapse => "Tümünü Daralt",
            GridStringId.MenuGroupPanelClearGrouping => "Gruplamayı Temizle",
            GridStringId.MenuGroupPanelShow => "Grup Panelini Göster",
            GridStringId.MenuGroupPanelHide => "Grup Panelini Gizle",
            GridStringId.PopupFilterAll => "(Tümü)",
            GridStringId.PopupFilterCustom => "(Özel)",
            GridStringId.PopupFilterBlanks => "(Boş Olanlar)",
            GridStringId.PopupFilterNonBlanks => "(Boş Olmayanlar)",
            GridStringId.CustomFilterDialogFormCaption => "Özel Otomatik Filtre",
            GridStringId.CustomFilterDialogCaption => "Şu koşula uyan satırları göster:",
            GridStringId.CustomFilterDialogRadioAnd => "Ve",
            GridStringId.CustomFilterDialogRadioOr => "Veya",
            GridStringId.CustomFilterDialogOkButton => "Tamam",
            GridStringId.CustomFilterDialogCancelButton => "İptal",
            GridStringId.CustomFilterDialogClearFilter => "Filtreyi Temizle",
            GridStringId.FilterPanelCustomizeButton => "Filtreyi Düzenle",
            GridStringId.WindowErrorCaption => "Hata",
            GridStringId.WindowWarningCaption => "Uyarı",
            _ => base.GetLocalizedString(id)
        };
    }
}

public class TurkceEditorsLocalizer : Localizer
{
    public override string GetLocalizedString(StringId id)
    {
        return id switch
        {
            StringId.FilterClauseEquals => "Eşittir",
            StringId.FilterClauseDoesNotEqual => "Eşit değildir",
            StringId.FilterClauseContains => "İçerir",
            StringId.FilterClauseDoesNotContain => "İçermez",
            StringId.FilterClauseLike => "Benzer",
            StringId.FilterClauseNotLike => "Benzer değil",
            StringId.FilterClauseBeginsWith => "İle başlar",
            StringId.FilterClauseEndsWith => "İle biter",
            StringId.FilterClauseGreater => "Büyüktür",
            StringId.FilterClauseGreaterOrEqual => "Büyük veya eşittir",
            StringId.FilterClauseLess => "Küçüktür",
            StringId.FilterClauseLessOrEqual => "Küçük veya eşittir",
            StringId.FilterClauseBetween => "Arasında",
            StringId.FilterClauseNotBetween => "Arasında değil",
            StringId.FilterClauseIsNull => "Boş (Null)",
            StringId.FilterClauseIsNotNull => "Boş değil (Not Null)",
            StringId.FilterClauseIsNullOrEmpty => "Boş",
            StringId.FilterClauseIsNotNullOrEmpty => "Boş değil",
            StringId.FilterClauseAnyOf => "Herhangi biri",
            StringId.FilterClauseNoneOf => "Hiçbiri",
            StringId.FilterGroupAnd => "Ve",
            StringId.FilterGroupOr => "Veya",
            StringId.FilterGroupNotAnd => "Ve Değil",
            StringId.FilterGroupNotOr => "Veya Değil",
            StringId.FilterEmptyValue => "<değer giriniz>",
            StringId.FilterEmptyParameter => "<parametre giriniz>",
            StringId.FilterMenuConditionAdd => "Koşul Ekle",
            StringId.FilterMenuGroupAdd => "Grup Ekle",
            StringId.FilterMenuClearAll => "Tümünü Temizle",
            StringId.FilterMenuRowRemove => "Satırı Kaldır",
            StringId.XtraMessageBoxOkButtonText => "Tamam",
            StringId.XtraMessageBoxCancelButtonText => "İptal",
            StringId.XtraMessageBoxYesButtonText => "Evet",
            StringId.XtraMessageBoxNoButtonText => "Hayır",
            StringId.DateEditToday => "Bugün",
            StringId.DateEditClear => "Temizle",
            StringId.OK => "Tamam",
            StringId.Cancel => "İptal",
            _ => base.GetLocalizedString(id)
        };
    }
}

