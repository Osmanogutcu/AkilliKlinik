using AkilliKlinik.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace AkilliKlinik;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        KlinikLocalization.Uygula();
        WindowsFormsSettings.LoadApplicationSettings();
        UserLookAndFeel.Default.SetSkinStyle("WXI");

        while (true)
        {
            using var loginForm = new FrmLogin();
            if (loginForm.ShowDialog() != DialogResult.OK)
            {
                break;
            }

            using var anaEkran = new DXWinRibbonForm1();
            Application.Run(anaEkran);

            if (!anaEkran.OturumKapatildi)
            {
                break;
            }
        }
    }
}